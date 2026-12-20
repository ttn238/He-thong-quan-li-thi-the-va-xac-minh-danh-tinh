using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Xml.Linq;
using DeathManagement.API.DTOs.Report;

namespace DeathManagement.API.Services;

/// <summary>
/// Bộ định dạng tệp xuất báo cáo Task 11.4:
/// - CSV chuẩn UTF-8 with BOM (mở bằng Microsoft Excel không lỗi font tiếng Việt)
/// - Excel .xlsx (OpenXML chuẩn, không cần thư viện ngoài)
/// - Mẫu báo cáo tổng hợp chuẩn in ấn / PDF (Quốc hiệu, Tiêu ngữ, ngày tháng xuất, bảng dữ liệu, chữ ký)
/// </summary>
internal static class ReportExportFormatter
{
    private static readonly UTF8Encoding Utf8WithBom = new(encoderShouldEmitUTF8Identifier: true);

    private static byte[] ToUtf8WithBomBytes(string text)
    {
        var preamble = Utf8WithBom.GetPreamble();
        var body = Utf8WithBom.GetBytes(text);
        var result = new byte[preamble.Length + body.Length];
        Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
        Buffer.BlockCopy(body, 0, result, preamble.Length, body.Length);
        return result;
    }

    public static byte[] BuildCsvUtf8Bom(
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", headers.Select(EscapeCsvCell)));
        foreach (var row in rows)
        {
            var cells = headers.Select((_, i) => i < row.Count ? row[i] : string.Empty);
            sb.AppendLine(string.Join(",", cells.Select(EscapeCsvCell)));
        }
        return ToUtf8WithBomBytes(sb.ToString());
    }

    public static byte[] BuildCsvUtf8Bom(IReadOnlyList<ReportSectionData> sections)
    {
        if (sections.Count == 1)
            return BuildCsvUtf8Bom(sections[0].Headers, sections[0].Rows);

        var sb = new StringBuilder();
        foreach (var sec in sections)
        {
            if (!string.IsNullOrWhiteSpace(sec.Heading))
                sb.AppendLine(EscapeCsvCell(sec.Heading));
            sb.AppendLine(string.Join(",", sec.Headers.Select(EscapeCsvCell)));
            foreach (var row in sec.Rows)
            {
                var cells = sec.Headers.Select((_, i) => i < row.Count ? row[i] : string.Empty);
                sb.AppendLine(string.Join(",", cells.Select(EscapeCsvCell)));
            }
            sb.AppendLine();
        }
        return ToUtf8WithBomBytes(sb.ToString());
    }

    private static string EscapeCsvCell(string? value)
    {
        var s = value ?? string.Empty;
        // Chống CSV Formula Injection khi mở trong Excel
        if (s.Length > 0 && (s[0] == '=' || s[0] == '+' || s[0] == '-' || s[0] == '@' || s[0] == '\t' || s[0] == '\r'))
            s = "'" + s;

        if (s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
            return $"\"{s.Replace("\"", "\"\"")}\"";
        return s;
    }

    public static byte[] BuildXlsx(
        string sheetName,
        string reportTitle,
        IReadOnlyList<ReportSectionData> sections)
    {
        var safeSheet = SanitizeSheetName(sheetName);
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            WriteZipEntry(zip, "[Content_Types].xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
                </Types>
                """);

            WriteZipEntry(zip, "_rels/.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);

            WriteZipEntry(zip, "xl/_rels/workbook.xml.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                </Relationships>
                """);

            var wbDoc = new XDocument(
                new XDeclaration("1.0", "UTF-8", "yes"),
                new XElement(XName.Get("workbook", "http://schemas.openxmlformats.org/spreadsheetml/2006/main"),
                    new XElement(XName.Get("sheets", "http://schemas.openxmlformats.org/spreadsheetml/2006/main"),
                        new XElement(XName.Get("sheet", "http://schemas.openxmlformats.org/spreadsheetml/2006/main"),
                            new XAttribute("name", safeSheet),
                            new XAttribute("sheetId", "1"),
                            new XAttribute(XName.Get("id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"), "rId1")))));
            WriteZipEntry(zip, "xl/workbook.xml", wbDoc.ToString(SaveOptions.DisableFormatting));

            WriteZipEntry(zip, "xl/styles.xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                  <fonts count="3">
                    <font><sz val="11"/><name val="Calibri"/></font>
                    <font><b/><sz val="13"/><color rgb="FF0F2B4D"/><name val="Calibri"/></font>
                    <font><b/><sz val="11"/><color rgb="FFFFFFFF"/><name val="Calibri"/></font>
                  </fonts>
                  <fills count="3">
                    <fill><patternFill patternType="none"/></fill>
                    <fill><patternFill patternType="gray125"/></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FF0F2B4D"/><bgColor indexed="64"/></patternFill></fill>
                  </fills>
                  <borders count="2">
                    <border><left/><right/><top/><bottom/><diagonal/></border>
                    <border>
                      <left style="thin"><color rgb="FFD0D7DE"/></left>
                      <right style="thin"><color rgb="FFD0D7DE"/></right>
                      <top style="thin"><color rgb="FFD0D7DE"/></top>
                      <bottom style="thin"><color rgb="FFD0D7DE"/></bottom>
                      <diagonal/>
                    </border>
                  </borders>
                  <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
                  <cellXfs count="3">
                    <xf numFmtId="0" fontId="0" fillId="0" borderId="1" xfId="0" applyBorder="1"/>
                    <xf numFmtId="0" fontId="1" fillId="0" borderId="0" xfId="0" applyFont="1"/>
                    <xf numFmtId="0" fontId="2" fillId="2" borderId="1" xfId="0" applyFont="1" applyFill="1" applyBorder="1"/>
                  </cellXfs>
                </styleSheet>
                """);

            WriteZipEntry(zip, "xl/worksheets/sheet1.xml", BuildWorksheetXml(reportTitle, sections));
        }

        return ms.ToArray();
    }

    private static string BuildWorksheetXml(string reportTitle, IReadOnlyList<ReportSectionData> sections)
    {
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var sheetData = new XElement(ns + "sheetData");
        var maxCols = Math.Max(1, sections.Select(s => s.Headers.Count).DefaultIfEmpty(1).Max());
        var colWidths = new int[maxCols];

        int rowIdx = 1;
        // Tiêu đề báo cáo
        sheetData.Add(CreateTextRow(ns, rowIdx++, [reportTitle], styleIndex: 1, colWidths));
        sheetData.Add(CreateTextRow(ns, rowIdx++, [$"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}"], styleIndex: 0, colWidths));
        rowIdx++;

        foreach (var sec in sections)
        {
            if (!string.IsNullOrWhiteSpace(sec.Heading))
                sheetData.Add(CreateTextRow(ns, rowIdx++, [sec.Heading], styleIndex: 1, colWidths));

            sheetData.Add(CreateTextRow(ns, rowIdx++, sec.Headers, styleIndex: 2, colWidths));
            foreach (var row in sec.Rows)
                sheetData.Add(CreateTextRow(ns, rowIdx++, row, styleIndex: 0, colWidths));

            rowIdx++;
        }

        var colsEl = new XElement(ns + "cols",
            colWidths.Select((w, i) => new XElement(ns + "col",
                new XAttribute("min", i + 1),
                new XAttribute("max", i + 1),
                new XAttribute("width", Math.Clamp(w + 4, 12, 48).ToString(CultureInfo.InvariantCulture)),
                new XAttribute("customWidth", "1"))));

        var worksheet = new XDocument(
            new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(ns + "worksheet", colsEl, sheetData));

        return worksheet.ToString(SaveOptions.DisableFormatting);
    }

    private static XElement CreateTextRow(
        XNamespace ns,
        int rowIndex,
        IReadOnlyList<string> values,
        int styleIndex,
        int[] colWidths)
    {
        var rowEl = new XElement(ns + "row", new XAttribute("r", rowIndex));
        for (int c = 0; c < values.Count; c++)
        {
            var raw = SanitizeXmlText(values[c]);
            if (c < colWidths.Length)
                colWidths[c] = Math.Max(colWidths[c], Math.Min(raw.Length, 44));

            var cellRef = $"{GetColumnLetter(c + 1)}{rowIndex}";
            rowEl.Add(new XElement(ns + "c",
                new XAttribute("r", cellRef),
                new XAttribute("t", "inlineStr"),
                new XAttribute("s", styleIndex),
                new XElement(ns + "is",
                    new XElement(ns + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), raw))));
        }
        return rowEl;
    }

    private static string GetColumnLetter(int colIndex)
    {
        var sb = new StringBuilder();
        while (colIndex > 0)
        {
            int rem = (colIndex - 1) % 26;
            sb.Insert(0, (char)('A' + rem));
            colIndex = (colIndex - 1) / 26;
        }
        return sb.ToString();
    }

    private static string SanitizeXmlText(string? s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            if (ch == '\t' || ch == '\n' || ch == '\r' || ch >= 0x20)
                sb.Append(ch);
        }
        return sb.ToString();
    }

    private static string SanitizeSheetName(string name)
    {
        var invalid = new[] { '\\', '/', '?', '*', '[', ']', ':' };
        var cleaned = new string(name.Where(c => !invalid.Contains(c)).ToArray()).Trim();
        if (string.IsNullOrEmpty(cleaned)) cleaned = "BaoCao";
        return cleaned.Length > 31 ? cleaned[..31] : cleaned;
    }

    private static void WriteZipEntry(ZipArchive zip, string path, string content)
    {
        var entry = zip.CreateEntry(path, CompressionLevel.Fastest);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    public static byte[] BuildPrintableSummaryHtml(
        string title,
        string subtitle,
        string preparedBy,
        DateTime exportedAt,
        IReadOnlyList<ReportSectionData> sections)
    {
        static string enc(string? s) => string.IsNullOrEmpty(s)
            ? string.Empty
            : s.Replace("&", "&amp;")
               .Replace("<", "&lt;")
               .Replace(">", "&gt;")
               .Replace("\"", "&quot;")
               .Replace("'", "&#39;");
        var sb = new StringBuilder();
        sb.AppendLine("""
            <!DOCTYPE html>
            <html lang="vi">
            <head>
              <meta charset="UTF-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1.0" />
              <title>Báo cáo tổng hợp</title>
              <style>
                @page { size: A4; margin: 14mm; }
                * { box-sizing: border-box; }
                body { font-family: "Times New Roman", Times, serif; color: #111827; margin: 0; padding: 24px; background: #f3f4f6; font-size: 13px; line-height: 1.45; }
                .page { max-width: 900px; margin: 0 auto; background: #ffffff; padding: 28px 34px; box-shadow: 0 2px 12px rgba(0,0,0,0.08); }
                .toolbar { max-width: 900px; margin: 0 auto 12px; display: flex; justify-content: flex-end; gap: 8px; }
                .btn-print { background: #0f2b4d; color: #fff; border: none; padding: 8px 16px; border-radius: 6px; font-family: system-ui, sans-serif; font-size: 13px; font-weight: 600; cursor: pointer; }
                .header-grid { display: flex; justify-content: space-between; gap: 16px; margin-bottom: 18px; }
                .org-box { text-align: center; width: 42%; }
                .motto-box { text-align: center; width: 54%; }
                .upper { font-weight: 700; text-transform: uppercase; font-size: 13px; }
                .sub-line { display: inline-block; border-bottom: 1px solid #111827; padding-bottom: 2px; font-weight: 700; }
                .date-line { text-align: right; font-style: italic; margin-top: 6px; }
                .doc-title { text-align: center; font-size: 17px; font-weight: 700; text-transform: uppercase; margin: 16px 0 4px; color: #0f2b4d; }
                .doc-subtitle { text-align: center; font-style: italic; color: #4b5563; margin-bottom: 18px; }
                .section-title { font-size: 14px; font-weight: 700; margin: 18px 0 8px; color: #0f2b4d; }
                table { width: 100%; border-collapse: collapse; margin-bottom: 12px; font-size: 12px; }
                th, td { border: 1px solid #374151; padding: 6px 8px; text-align: left; vertical-align: top; }
                th { background: #e5edf7; font-weight: 700; color: #0f2b4d; }
                .signatures { display: flex; justify-content: space-between; margin-top: 32px; page-break-inside: avoid; }
                .sig-col { width: 42%; text-align: center; }
                .sig-title { font-weight: 700; text-transform: uppercase; font-size: 12.5px; }
                .sig-note { font-style: italic; font-size: 12px; color: #4b5563; }
                .sig-space { height: 68px; }
                .sig-name { font-weight: 700; }
                @media print {
                  body { background: #fff; padding: 0; }
                  .page { box-shadow: none; padding: 0; max-width: none; }
                  .no-print { display: none !important; }
                }
              </style>
            </head>
            <body>
              <div class="toolbar no-print">
                <button class="btn-print" onclick="window.print()">In báo cáo / Lưu PDF</button>
              </div>
              <div class="page">
                <div class="header-grid">
                  <div class="org-box">
                    <div class="upper">HỆ THỐNG QUẢN LÝ THI THỂ</div>
                    <div class="sub-line">VÀ XÁC MINH DANH TÍNH</div>
                  </div>
                  <div class="motto-box">
                    <div class="upper">CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</div>
                    <div class="sub-line">Độc lập - Tự do - Hạnh phúc</div>
                    <div class="date-line">
            """);
        sb.Append($"Ngày {exportedAt:dd} tháng {exportedAt:MM} năm {exportedAt:yyyy}");
        sb.AppendLine("""
                    </div>
                  </div>
                </div>
            """);
        sb.AppendLine($"    <div class=\"doc-title\">{enc(title)}</div>");
        sb.AppendLine($"    <div class=\"doc-subtitle\">{enc(subtitle)}</div>");

        foreach (var sec in sections)
        {
            if (!string.IsNullOrWhiteSpace(sec.Heading))
                sb.AppendLine($"    <div class=\"section-title\">{enc(sec.Heading)}</div>");

            sb.AppendLine("    <table><thead><tr>");
            sb.AppendLine("      <th style=\"width:44px;text-align:center;\">STT</th>");
            foreach (var h in sec.Headers)
                sb.AppendLine($"      <th>{enc(h)}</th>");
            sb.AppendLine("    </tr></thead><tbody>");

            if (sec.Rows.Count == 0)
            {
                sb.AppendLine($"      <tr><td colspan=\"{sec.Headers.Count + 1}\" style=\"text-align:center;font-style:italic;\">Không có dữ liệu trong kỳ báo cáo.</td></tr>");
            }
            else
            {
                for (int i = 0; i < sec.Rows.Count; i++)
                {
                    var row = sec.Rows[i];
                    sb.Append("      <tr>");
                    sb.Append($"<td style=\"text-align:center;\">{i + 1}</td>");
                    for (int c = 0; c < sec.Headers.Count; c++)
                    {
                        var val = c < row.Count ? row[c] : string.Empty;
                        sb.Append($"<td>{enc(val)}</td>");
                    }
                    sb.AppendLine("</tr>");
                }
            }
            sb.AppendLine("    </tbody></table>");
        }

        sb.AppendLine($$"""
                <div class="signatures">
                  <div class="sig-col">
                    <div class="sig-title">Thủ trưởng đơn vị</div>
                    <div class="sig-note">(Ký, ghi rõ họ tên, đóng dấu)</div>
                    <div class="sig-space"></div>
                  </div>
                  <div class="sig-col">
                    <div class="sig-title">Người lập báo cáo</div>
                    <div class="sig-note">(Ký, ghi rõ họ tên)</div>
                    <div class="sig-space"></div>
                    <div class="sig-name">{{enc(preparedBy)}}</div>
                  </div>
                </div>
              </div>
            </body>
            </html>
            """);

        return ToUtf8WithBomBytes(sb.ToString());
    }
}
