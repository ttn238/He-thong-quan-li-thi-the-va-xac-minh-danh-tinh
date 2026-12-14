using System.IO.Compression;
using System.Security.Claims;
using System.Text;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[CollectionDefinition("Report export", DisableParallelization = true)]
public class ReportExportCollection { }

[Collection("Report export")]
public class ReportExportTests
{
    private static void SetUser(string role, string perm, string userName = "CanBoA")
    {
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("sub", "1"),
                new Claim("name", userName),
                new Claim("role", role),
                new Claim("perm", perm)
            ],
            "test"));
    }

    private static ReportService CreateMockExportService() => new(
        (dataset, _, _, _) => Task.FromResult<IReadOnlyList<ReportSectionData>>(
        [
            new ReportSectionData
            {
                Heading = $"Dữ liệu {dataset}",
                Headers = ["Mã", "Tên tiếng Việt", "Ghi chú"],
                Rows =
                [
                    ["101", "Nguyễn Văn Ánh", "=SUM(A1:A2)"],
                    ["102", "Trần Thị Bích", "Hồ sơ \"khẩn\""]
                ]
            }
        ]));

    [Fact]
    public async Task ExportToExcelCsv_CitizenRole_ThrowsForbidden()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("NGUOI_DAN", "INCIDENT:VIEW:OWN");
        try
        {
            var svc = CreateMockExportService();
            await Assert.ThrowsAsync<ForbiddenException>(() =>
                svc.ExportToExcelCsvAsync(ReportDatasets.ThongKe, "csv"));
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task ExportToExcelCsv_Csv_HasUtf8BomAndNeutralizesFormula()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("CONG_AN", "REPORT:EXPORT:ALL");
        try
        {
            var svc = CreateMockExportService();
            var res = await svc.ExportToExcelCsvAsync(ReportDatasets.HoSoThiThe, "csv", 2026);

            Assert.Equal("text/csv; charset=utf-8", res.ContentType);
            Assert.EndsWith(".csv", res.FileName);
            Assert.Equal(2, res.RowCount);

            // Kiểm tra UTF-8 BOM (EF BB BF)
            Assert.True(res.Content.Length >= 3);
            Assert.Equal(0xEF, res.Content[0]);
            Assert.Equal(0xBB, res.Content[1]);
            Assert.Equal(0xBF, res.Content[2]);

            var text = Encoding.UTF8.GetString(res.Content[3..]);
            Assert.Contains("Nguyễn Văn Ánh", text);
            Assert.Contains("'=SUM(A1:A2)", text);
            Assert.Contains("\"Hồ sơ \"\"khẩn\"\"\"", text);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task ExportToExcelCsv_Xlsx_ProducesValidOpenXmlArchive()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("ADMIN", "REPORT:EXPORT:ALL");
        try
        {
            var svc = CreateMockExportService();
            var res = await svc.ExportToExcelCsvAsync(ReportDatasets.HoSoNguoiMatTich, "xlsx", 2026);

            Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", res.ContentType);
            Assert.EndsWith(".xlsx", res.FileName);

            using var ms = new MemoryStream(res.Content);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);
            Assert.NotNull(zip.GetEntry("xl/workbook.xml"));
            var sheetEntry = zip.GetEntry("xl/worksheets/sheet1.xml");
            Assert.NotNull(sheetEntry);

            using var reader = new StreamReader(sheetEntry!.Open(), Encoding.UTF8);
            var xml = await reader.ReadToEndAsync();
            Assert.Contains("Nguyễn Văn Ánh", xml);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task ExportSummaryReport_ContainsVietnameseOfficialHeaderAndSignature()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("CONG_AN", "REPORT:EXPORT:ALL");
        try
        {
            var svc = CreateMockExportService();
            var res = await svc.ExportSummaryReportAsync(
                ReportDatasets.XacMinh,
                year: 2026,
                preparedBy: "Thiếu tá Nguyễn Văn Nam");

            Assert.Equal("text/html; charset=utf-8", res.ContentType);
            var html = Encoding.UTF8.GetString(res.Content);
            Assert.Contains("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", html);
            Assert.Contains("Độc lập - Tự do - Hạnh phúc", html);
            Assert.Contains("Người lập báo cáo", html);
            Assert.Contains("Thiếu tá Nguyễn Văn Nam", html);
            Assert.Contains("Nguyễn Văn Ánh", html);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task ReportController_ExportEndpoints_ReturnFilesAndValidateInputs()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("CONG_AN", "REPORT:EXPORT:ALL");
        try
        {
            var ctrl = new ReportController(CreateMockExportService())
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
            };

            var csvResult = await ctrl.ExportExcelCsv("ThongKe", "csv", 2026);
            var fileResult = Assert.IsType<FileContentResult>(csvResult);
            Assert.Equal("text/csv; charset=utf-8", fileResult.ContentType);

            var summaryResult = await ctrl.ExportSummaryReport("ThongKe", 2026);
            var summaryFile = Assert.IsType<FileContentResult>(summaryResult);
            Assert.Equal("text/html; charset=utf-8", summaryFile.ContentType);

            var badDataset = await ctrl.ExportExcelCsv("KhongTonTai", "csv", 2026);
            Assert.IsType<BadRequestObjectResult>(badDataset);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }
}
