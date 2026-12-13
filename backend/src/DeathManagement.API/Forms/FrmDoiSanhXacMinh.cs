using System.Data;
using System.Drawing.Drawing2D;
using System.Text.Json;
using System.Text.RegularExpressions;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình chạy đối sánh, hiển thị kết quả matching (Progress Bar, Huy hiệu mức độ,
/// Chi tiết điểm từng tiêu chí CoBan/DiaDiem/ThoiGian/HinhAnh, Side-by-Side &amp; AI Face Compare)
/// (Task 9.4 &amp; Task 10.11).
/// </summary>
public sealed class FrmDoiSanhXacMinh : Form
{
    private readonly ComboBox cboThiThe = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 330 };
    private readonly ComboBox cboMatTich = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    private readonly NumericUpDown nudNguong = new() { Minimum = 0, Maximum = 100, DecimalPlaces = 2, Increment = 5m, Value = 0m, Width = 80 };
    private readonly Button btnChay = new() { Text = "CHẠY ĐỐI SÁNH", AutoSize = true, Padding = new Padding(12, 6, 12, 6), BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Button btnCompareAi = new() { Text = "🤖 SO SÁNH ẢNH AI", AutoSize = true, Padding = new Padding(12, 6, 12, 6), BackColor = ColorTranslator.FromHtml("#0f766e"), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Enabled = false, Cursor = Cursors.Hand };
    private readonly Button btnThamTra = new() { Text = "CHUYỂN SANG THẨM TRA", AutoSize = true, Padding = new Padding(12, 6, 12, 6), BackColor = UITheme.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Enabled = false, Cursor = Cursors.Hand };
    private readonly Label lblStatus = new() { AutoSize = true, ForeColor = UITheme.Muted, Padding = new Padding(8, 7, 0, 0) };

    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None
    };

    // Panel tóm tắt điểm & chuỗi tiêu chí (Task 9.4)
    private readonly Panel pnlBreakdown = new() { Dock = DockStyle.Top, Height = 108, BackColor = Color.White, Padding = new Padding(14, 10, 14, 10) };
    private readonly Label lblTotalBadge = new() { AutoSize = true, Font = UITheme.FontBold(10), Padding = new Padding(8, 3, 8, 3) };
    private readonly Label lblLevelBadge = new() { AutoSize = true, Font = UITheme.FontBold(9), Padding = new Padding(8, 3, 8, 3) };
    private readonly Panel pnlTotalBar = new() { Height = 12, Dock = DockStyle.Top, BackColor = ColorTranslator.FromHtml("#e2e8f0") };
    private readonly Label lblCriteriaRaw = new() { AutoSize = true, ForeColor = UITheme.Muted, Font = UITheme.FontRegular(8.5f) };
    private readonly Label lblAiFaceResult = new() { AutoSize = true, ForeColor = ColorTranslator.FromHtml("#0f766e"), Font = UITheme.FontBold(8.5f) };

    private decimal _currentScore = 0;
    private readonly (string Key, string Title, Label LblVal, Panel Bar)[] _criteriaBars =
    [
        ("CoBan", "Cơ bản", new Label { AutoSize = true, Font = UITheme.FontBold(8.5f) }, new Panel { Height = 6, BackColor = ColorTranslator.FromHtml("#e2e8f0") }),
        ("DiaDiem", "Địa điểm", new Label { AutoSize = true, Font = UITheme.FontBold(8.5f) }, new Panel { Height = 6, BackColor = ColorTranslator.FromHtml("#e2e8f0") }),
        ("ThoiGian", "Thời gian", new Label { AutoSize = true, Font = UITheme.FontBold(8.5f) }, new Panel { Height = 6, BackColor = ColorTranslator.FromHtml("#e2e8f0") }),
        ("HinhAnh", "Hình ảnh AI", new Label { AutoSize = true, Font = UITheme.FontBold(8.5f) }, new Panel { Height = 6, BackColor = ColorTranslator.FromHtml("#e2e8f0") }),
    ];
    private readonly Dictionary<string, decimal?> _criteriaValues = new(StringComparer.OrdinalIgnoreCase);

    private readonly PictureBox picBody = CreatePicture();
    private readonly PictureBox picMissing = CreatePicture();
    private readonly Label lblBody = CreateDetailsLabel();
    private readonly Label lblMissing = CreateDetailsLabel();
    private readonly List<MatchOption> matches = [];
    private byte[]? _lastBodyBytes;
    private byte[]? _lastMissingBytes;

    private sealed record BodyOption(long Id, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record MissingOption(long Id, string Label)
    {
        public override string ToString() => Label;
    }

    private bool _suppressSelectionEvents;

    private sealed record MatchOption(long Id, long BodyId, long MissingId, string Name, decimal? Score, string? Level, string Status, string? Criteria);

    public FrmDoiSanhXacMinh()
    {
        Text = "Đối sánh hồ sơ thi thể & người mất tích (Task 9.4 & 10.11)";
        Size = new Size(1340, 860);
        MinimumSize = new Size(1040, 700);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUi();
        Shown += async (_, _) => await LoadBodiesAndMissingAsync();
        cboThiThe.SelectedIndexChanged += async (_, _) => { if (!_suppressSelectionEvents) await OnBodySelectedAsync(); };
        cboMatTich.SelectedIndexChanged += async (_, _) => { if (!_suppressSelectionEvents) await OnManualMissingSelectedAsync(); };
        btnChay.Click += async (_, _) => await RunMatchAsync();
        btnCompareAi.Click += async (_, _) => await CompareSelectedImagesWithAiAsync();
        btnThamTra.Click += async (_, _) => await CreateVerificationAsync();
        grid.SelectionChanged += async (_, _) => { if (!_suppressSelectionEvents) await LoadComparisonAsync(); };
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = UITheme.Navy, Padding = new Padding(18, 10, 18, 8) };
        header.Controls.Add(new Label { Text = "ĐỐI SÁNH HỒ SƠ THI THỂ & HIỂN THỊ KẾT QUẢ MATCHING", Font = UITheme.FontHeading(12.5f), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 10) });
        header.Controls.Add(new Label { Text = "Điểm số là gợi ý từ dữ liệu & AI CLIP/Embedding; cán bộ đối chiếu song song và quyết định thẩm tra.", Font = UITheme.FontRegular(9), ForeColor = UITheme.Gold, AutoSize = true, Location = new Point(20, 40) });

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, MinimumSize = new Size(0, 58), Padding = new Padding(14, 10, 14, 8), BackColor = Color.White, WrapContents = true };
        toolbar.Controls.Add(new Label { Text = "Hồ sơ thi thể", AutoSize = true, Margin = new Padding(2, 8, 6, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(cboThiThe);
        toolbar.Controls.Add(new Label { Text = "Người mất tích", AutoSize = true, Margin = new Padding(10, 8, 6, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(cboMatTich);
        toolbar.Controls.Add(new Label { Text = "Điểm tối thiểu", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(nudNguong);
        btnChay.FlatAppearance.BorderSize = 0;
        btnCompareAi.FlatAppearance.BorderSize = 0;
        btnThamTra.FlatAppearance.BorderSize = 0;
        toolbar.Controls.Add(btnChay);
        toolbar.Controls.Add(btnCompareAi);
        toolbar.Controls.Add(btnThamTra);
        toolbar.Controls.Add(lblStatus);

        var split = new SplitContainer { Dock = DockStyle.Fill, BackColor = UITheme.Bg, Padding = new Padding(10) };
        Shown += (_, _) =>
        {
            if (split.Width > 100)
                split.SplitterDistance = Math.Clamp(420, split.Panel1MinSize, split.Width - split.Panel2MinSize);
        };

        // Left: Candidate list with custom progress bar rendering
        var candidateCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
        var title = new Label { Text = "ỨNG VIÊN TIỀM NĂNG (XẾP HẠNG)", Dock = DockStyle.Top, Height = 30, Font = UITheme.FontBold(10), ForeColor = UITheme.Navy };
        grid.RowTemplate.Height = 34;
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Rank", HeaderText = "#", FillWeight = 22 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Người mất tích", FillWeight = 95 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Score", HeaderText = "Điểm %", FillWeight = 62 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Level", HeaderText = "Mức độ", FillWeight = 78 });

        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag is not MatchOption item) return;
            var color = ColorForScore(item.Score);
            e.CellStyle!.ForeColor = color;
            if (grid.Columns[e.ColumnIndex].Name is "Score" or "Level")
                e.CellStyle.Font = UITheme.FontBold(8.8f);
        };

        // Vẽ thanh progress bar trực quan ở cột Score
        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].Name != "Score") return;
            if (grid.Rows[e.RowIndex].Tag is not MatchOption item) return;

            e.PaintBackground(e.CellBounds, true);
            var pct = Math.Clamp((double)(item.Score ?? 0), 0, 100);
            var barColor = ColorForScore(item.Score);
            var barRect = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Bottom - 9, Math.Max(4, e.CellBounds.Width - 12), 5);
            using (var bgBrush = new SolidBrush(ColorTranslator.FromHtml("#e2e8f0")))
                e.Graphics!.FillRectangle(bgBrush, barRect);

            var fillW = (int)(barRect.Width * (pct / 100.0));
            if (fillW > 0)
            {
                using var fgBrush = new SolidBrush(barColor);
                e.Graphics!.FillRectangle(fgBrush, barRect.X, barRect.Y, fillW, barRect.Height);
            }

            var textRect = new Rectangle(e.CellBounds.X + 4, e.CellBounds.Y + 2, e.CellBounds.Width - 8, e.CellBounds.Height - 11);
            TextRenderer.DrawText(e.Graphics!, e.FormattedValue?.ToString() ?? "—", UITheme.FontBold(8.8f), textRect, barColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            e.Handled = true;
        };

        candidateCard.Controls.Add(grid);
        candidateCard.Controls.Add(title);
        split.Panel1.Controls.Add(candidateCard);

        // Right: Breakdown bar + Side-by-Side Comparison
        BuildBreakdownPanel();

        var compare = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(4), BackColor = UITheme.Bg };
        compare.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        compare.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        compare.Controls.Add(CreateProfileCard("THI THỂ (HỒ SƠ GỐC)", picBody, lblBody), 0, 0);
        compare.Controls.Add(CreateProfileCard("NGƯỜI MẤT TÍCH (ỨNG VIÊN)", picMissing, lblMissing), 1, 0);

        split.Panel2.Controls.Add(compare);
        split.Panel2.Controls.Add(pnlBreakdown);

        Controls.Add(split);
        Controls.Add(toolbar);
        Controls.Add(header);
    }

    private void BuildBreakdownPanel()
    {
        pnlBreakdown.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlBreakdown.Width - 1, pnlBreakdown.Height - 1);
        };

        var topRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 30, WrapContents = false };
        topRow.Controls.Add(new Label { Text = "KẾT QUẢ ĐỐI SÁNH:", AutoSize = true, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy, Margin = new Padding(0, 4, 8, 0) });
        topRow.Controls.Add(lblTotalBadge);
        topRow.Controls.Add(lblLevelBadge);
        topRow.Controls.Add(lblAiFaceResult);

        pnlTotalBar.Paint += (_, e) =>
        {
            var pct = Math.Clamp((double)_currentScore, 0, 100);
            var w = (int)(pnlTotalBar.Width * (pct / 100.0));
            if (w > 0)
            {
                using var br = new SolidBrush(ColorForScore(_currentScore));
                e.Graphics.FillRectangle(br, 0, 0, w, pnlTotalBar.Height);
            }
        };

        var criteriaTable = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Padding = new Padding(0, 6, 0, 0) };
        for (int i = 0; i < 4; i++)
        {
            criteriaTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var (key, title, lblVal, bar) = _criteriaBars[i];
            var box = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };
            var hdr = new Panel { Dock = DockStyle.Top, Height = 20 };
            var lblTitle = new Label { Text = title, Dock = DockStyle.Left, AutoSize = true, ForeColor = UITheme.Muted, Font = UITheme.FontRegular(8.5f) };
            lblVal.Dock = DockStyle.Right;
            lblVal.Text = "—";
            hdr.Controls.Add(lblVal);
            hdr.Controls.Add(lblTitle);

            bar.Dock = DockStyle.Top;
            var capturedKey = key;
            bar.Paint += (_, e) =>
            {
                if (_criteriaValues.TryGetValue(capturedKey, out var v) && v.HasValue)
                {
                    var w = (int)(bar.Width * Math.Clamp((double)v.Value, 0, 100) / 100.0);
                    if (w > 0)
                    {
                        using var br = new SolidBrush(ColorForScore(v));
                        e.Graphics.FillRectangle(br, 0, 0, w, bar.Height);
                    }
                }
            };

            box.Controls.Add(bar);
            box.Controls.Add(hdr);
            criteriaTable.Controls.Add(box, i, 0);
        }

        lblCriteriaRaw.Dock = DockStyle.Bottom;
        lblCriteriaRaw.Height = 18;
        pnlBreakdown.Controls.Add(criteriaTable);
        pnlBreakdown.Controls.Add(lblCriteriaRaw);
        pnlBreakdown.Controls.Add(pnlTotalBar);
        pnlBreakdown.Controls.Add(topRow);
    }

    private static Panel CreateProfileCard(string title, PictureBox picture, Label details)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12), Margin = new Padding(5) };
        var heading = new Label { Text = title, Dock = DockStyle.Top, Height = 30, Font = UITheme.FontBold(10), ForeColor = UITheme.Navy };
        picture.Dock = DockStyle.Top;
        picture.Height = 210;
        details.Dock = DockStyle.Fill;
        card.Controls.Add(details);
        card.Controls.Add(picture);
        card.Controls.Add(heading);
        return card;
    }

    private static PictureBox CreatePicture() => new()
    {
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = ColorTranslator.FromHtml("#f1f5f9"),
        BorderStyle = BorderStyle.FixedSingle
    };

    private static Label CreateDetailsLabel() => new()
    {
        AutoSize = false,
        Font = UITheme.FontRegular(9),
        ForeColor = UITheme.DarkText,
        Padding = new Padding(3, 10, 3, 3),
        UseMnemonic = false
    };

    private async Task LoadBodiesAndMissingAsync()
    {
        if (!AccessControl.Can(ResourceBody, ActionView))
        {
            btnChay.Enabled = false;
            lblStatus.Text = "Không có quyền xem hồ sơ thi thể.";
            return;
        }
        _suppressSelectionEvents = true;
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            await conn.OpenAsync();

            var bodyItems = new List<BodyOption>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT MaHoSoThiThe, TrangThai, ISNULL(DiaDiem, N'Chưa rõ') FROM dbo.HoSoThiThe WHERE TrangThai NOT IN (N'DaXacDinh', N'DaBanGiao', N'DongHoSo') ORDER BY MaHoSoThiThe DESC";
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    bodyItems.Add(new BodyOption(reader.GetInt64(0), $"#{reader.GetInt64(0)} · {reader.GetString(2)} · {reader.GetString(1)}"));
            }
            cboThiThe.DataSource = bodyItems;

            var missingItems = new List<MissingOption> { new(0, "-- Chọn để so sánh trực tiếp --") };
            if (AccessControl.Can(ResourceMissingPerson, ActionView))
            {
                using var cmdM = conn.CreateCommand();
                cmdM.CommandText = "SELECT MaHoSoMatTich, HoTen, TrangThai FROM dbo.HoSoNguoiMatTich WHERE TrangThai IN (N'DangTimKiem', N'CoHoSoNghiVan') ORDER BY MaHoSoMatTich DESC";
                using var readerM = await cmdM.ExecuteReaderAsync();
                while (await readerM.ReadAsync())
                    missingItems.Add(new MissingOption(readerM.GetInt64(0), $"#{readerM.GetInt64(0)} · {readerM.GetString(1)} ({readerM.GetString(2)})"));
            }
            cboMatTich.DataSource = missingItems;

            if (bodyItems.Count == 0) lblStatus.Text = "Chưa có hồ sơ thi thể đang hoạt động.";
        }
        catch (Exception ex) { lblStatus.Text = "Không tải được hồ sơ: " + ex.Message; }
        finally { _suppressSelectionEvents = false; }

        await OnBodySelectedAsync();
    }

    private async Task OnBodySelectedAsync()
    {
        if (cboThiThe.SelectedItem is not BodyOption body) return;
        await LoadBodySideAsync(body.Id);
        await LoadExistingMatchesForBodyAsync(body.Id);
    }

    private async Task LoadBodySideAsync(long bodyId)
    {
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open) await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT DiaDiem, ThoiGianPhatHien, GioiTinh, TuoiUocLuong, ChieuCao, DacDiemCoThe FROM dbo.HoSoThiThe WHERE MaHoSoThiThe = @id";
            AddParam(cmd, "@id", bodyId);
            using var r = await cmd.ExecuteReaderAsync();
            if (await r.ReadAsync())
            {
                lblBody.Text = $"Mã hồ sơ: #{bodyId}\r\nThời gian phát hiện: {Val(r, 1)}\r\nĐịa điểm: {Val(r, 0)}\r\nGiới tính: {Val(r, 2)}\r\nTuổi ước lượng: {Val(r, 3)}\r\nChiều cao: {Val(r, 4)} cm\r\n\r\nĐặc điểm cơ thể:\r\n{Val(r, 5)}";
            }
            r.Close();
            _lastBodyBytes = await LoadFirstImageAsync(bodyId, "MaHoSoThiThe", picBody);
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
            if (_lastBodyBytes == null)
                lblStatus.Text = $"Hồ sơ thi thể #{bodyId} chưa có ảnh.";
        }
        catch (Exception ex) { lblStatus.Text = "Lỗi tải hồ sơ thi thể: " + ex.Message; }
    }

    private async Task OnManualMissingSelectedAsync()
    {
        if (cboMatTich.SelectedItem is not MissingOption missing || missing.Id <= 0) return;
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open) await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT HoTen, NgaySinh, GioiTinh, ThoiGianMatTich, NoiMatTich, ChieuCao, DacDiemNhanDang FROM dbo.HoSoNguoiMatTich WHERE MaHoSoMatTich = @id";
            AddParam(cmd, "@id", missing.Id);
            using var r = await cmd.ExecuteReaderAsync();
            if (await r.ReadAsync())
            {
                lblMissing.Text = $"{r.GetString(0)} · Hồ sơ #{missing.Id}\r\nNgày sinh: {Val(r, 1)}\r\nGiới tính: {Val(r, 2)}\r\nThời gian mất tích: {Val(r, 3)}\r\nNơi mất tích: {Val(r, 4)}\r\nChiều cao: {Val(r, 5)} cm\r\n\r\nĐặc điểm nhận dạng:\r\n{Val(r, 6)}";
            }
            r.Close();
            _lastMissingBytes = await LoadFirstImageAsync(missing.Id, "MaHoSoMatTich", picMissing);
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
            lblAiFaceResult.Text = "";
            if (_lastMissingBytes == null)
                lblStatus.Text = $"Hồ sơ người mất tích #{missing.Id} chưa có ảnh.";
            else if (_lastBodyBytes == null)
                lblStatus.Text = "Hồ sơ thi thể chưa có ảnh để so sánh AI.";
            else
                lblStatus.Text = $"Sẵn sàng so sánh ảnh AI: Thi thể #{(cboThiThe.SelectedItem as BodyOption)?.Id} ↔ Người mất tích #{missing.Id}";
        }
        catch (Exception ex) { lblStatus.Text = "Lỗi tải người mất tích: " + ex.Message; }
    }

    private async Task LoadExistingMatchesForBodyAsync(long bodyId)
    {
        matches.Clear();
        grid.Rows.Clear();
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open) await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                SELECT ds.MaDoiSanh, ds.MaHoSoMatTich, m.HoTen, ds.DiemDoiSanh, ds.MucDoPhuHop, ds.TrangThai, ds.TieuChi
                FROM dbo.DoiSanh ds
                JOIN dbo.HoSoNguoiMatTich m ON m.MaHoSoMatTich = ds.MaHoSoMatTich
                WHERE ds.MaHoSoThiThe = @bodyId AND ds.TrangThai <> N'LoaiBo'
                ORDER BY ds.DiemDoiSanh DESC
                """;
            AddParam(cmd, "@bodyId", bodyId);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                matches.Add(new MatchOption(
                    reader.GetInt64(0), bodyId, reader.GetInt64(1), reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetDecimal(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4), reader.GetString(5),
                    reader.IsDBNull(6) ? null : reader.GetString(6)));
            }
            for (var i = 0; i < matches.Count; i++)
            {
                var match = matches[i];
                grid.Rows.Add(i + 1, match.Name, match.Score.HasValue ? $"{match.Score:0.##}%" : "—", LabelFor(match.Score));
                grid.Rows[grid.Rows.Count - 1].Tag = match;
            }
            if (grid.Rows.Count > 0)
            {
                grid.Rows[0].Selected = true;
                await LoadComparisonAsync();
            }
            else
            {
                lblStatus.Text = "Chưa có kết quả đối sánh. Chọn người mất tích để so sánh ảnh AI hoặc bấm [CHẠY ĐỐI SÁNH].";
            }
        }
        catch { }
    }

    private async Task RunMatchAsync()
    {
        if (cboThiThe.SelectedItem is not BodyOption body) return;
        if (!PermissionUi.Check(this, ResourceMatching, ActionCreate) ||
            !PermissionUi.Check(this, ResourceBody, ActionView) ||
            !PermissionUi.Check(this, ResourceMissingPerson, ActionView)) return;

        btnChay.Enabled = false;
        btnThamTra.Enabled = false;
        btnCompareAi.Enabled = false;
        lblStatus.Text = "Đang tính điểm và xếp hạng…";
        matches.Clear();
        grid.Rows.Clear();
        ClearComparison();
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "EXEC dbo.sp_ChayDoiSanh @MaHoSoThiThe, @MaTaiKhoan, @DiemToiThieu";
            AddParam(cmd, "@MaHoSoThiThe", body.Id);
            AddParam(cmd, "@MaTaiKhoan", AccessControl.UserId ?? 0);
            AddParam(cmd, "@DiemToiThieu", nudNguong.Value);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                matches.Add(new MatchOption(
                    reader.GetInt64(0), body.Id, reader.GetInt64(1), reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetDecimal(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4), reader.GetString(5),
                    reader.IsDBNull(6) ? null : reader.GetString(6)));
            }
            matches.Sort((a, b) => (b.Score ?? -1).CompareTo(a.Score ?? -1));
            for (var i = 0; i < matches.Count; i++)
            {
                var match = matches[i];
                grid.Rows.Add(i + 1, match.Name, match.Score.HasValue ? $"{match.Score:0.##}%" : "—", LabelFor(match.Score));
                grid.Rows[grid.Rows.Count - 1].Tag = match;
            }
            lblStatus.Text = matches.Count == 0 ? "Không có ứng viên đạt ngưỡng." : $"Đã xếp hạng {matches.Count} ứng viên.";
            if (grid.Rows.Count > 0) grid.Rows[0].Selected = true;
        }
        catch (Exception ex) { lblStatus.Text = "Lỗi đối sánh: " + ex.Message; }
        finally { btnChay.Enabled = true; }
    }

    private async Task LoadComparisonAsync()
    {
        if (grid.CurrentRow?.Tag is not MatchOption match) return;
        btnThamTra.Enabled = AccessControl.Can(ResourceVerification, ActionCreate) && match.Status == "ChoXuLy";
        UpdateBreakdownUi(match);

        try
        {
            using var db = Program.NewDb();
            var connection = db.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open) await connection.OpenAsync();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT h.DiaDiem, h.ThoiGianPhatHien, h.GioiTinh, h.TuoiUocLuong, h.ChieuCao, h.DacDiemCoThe,
                       m.HoTen, m.NgaySinh, m.GioiTinh, m.ThoiGianMatTich, m.NoiMatTich, m.ChieuCao, m.DacDiemNhanDang
                FROM dbo.HoSoThiThe h CROSS JOIN dbo.HoSoNguoiMatTich m
                WHERE h.MaHoSoThiThe = @body AND m.MaHoSoMatTich = @missing
                """;
            AddParam(command, "@body", match.BodyId);
            AddParam(command, "@missing", match.MissingId);
            using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) { ClearComparison(); return; }

            lblBody.Text = $"Mã hồ sơ: #{match.BodyId}\r\nThời gian phát hiện: {Val(reader, 1)}\r\nĐịa điểm: {Val(reader, 0)}\r\nGiới tính: {Val(reader, 2)}\r\nTuổi ước lượng: {Val(reader, 3)}\r\nChiều cao: {Val(reader, 4)} cm\r\n\r\nĐặc điểm cơ thể:\r\n{Val(reader, 5)}";
            lblMissing.Text = $"{reader.GetString(6)} · Hồ sơ #{match.MissingId}\r\nNgày sinh: {Val(reader, 7)}\r\nGiới tính: {Val(reader, 8)}\r\nThời gian mất tích: {Val(reader, 9)}\r\nNơi mất tích: {Val(reader, 10)}\r\nChiều cao: {Val(reader, 11)} cm\r\n\r\nĐặc điểm nhận dạng:\r\n{Val(reader, 12)}";
            reader.Close();

            _lastBodyBytes = await LoadFirstImageAsync(match.BodyId, "MaHoSoThiThe", picBody);
            _lastMissingBytes = await LoadFirstImageAsync(match.MissingId, "MaHoSoMatTich", picMissing);
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
            lblStatus.Text = $"Đang xem #{match.BodyId} ↔ #{match.MissingId} · {match.Score:0.##}% · {LabelFor(match.Score)}";
        }
        catch (Exception ex) { lblStatus.Text = "Không tải được thông tin so sánh: " + ex.Message; }
    }

    private void UpdateBreakdownUi(MatchOption match)
    {
        _currentScore = match.Score ?? 0;
        var color = ColorForScore(match.Score);
        lblTotalBadge.Text = match.Score.HasValue ? $"{match.Score:0.0}%" : "—";
        lblTotalBadge.BackColor = Color.FromArgb(24, color);
        lblTotalBadge.ForeColor = color;

        lblLevelBadge.Text = LabelFor(match.Score);
        lblLevelBadge.BackColor = color;
        lblLevelBadge.ForeColor = Color.White;

        lblAiFaceResult.Text = "";
        lblCriteriaRaw.Text = string.IsNullOrWhiteSpace(match.Criteria)
            ? "Chi tiết tiêu chí: chưa có dữ liệu phân rã."
            : $"Chuỗi tiêu chí: {match.Criteria}";

        _criteriaValues.Clear();
        ParseCriteriaScores(match.Criteria, _criteriaValues);

        foreach (var (key, _, lblVal, bar) in _criteriaBars)
        {
            if (_criteriaValues.TryGetValue(key, out var val) && val.HasValue)
            {
                lblVal.Text = $"{val.Value:0.#}%";
                lblVal.ForeColor = ColorForScore(val);
            }
            else
            {
                lblVal.Text = "—";
                lblVal.ForeColor = UITheme.Muted;
            }
            bar.Invalidate();
        }
        pnlTotalBar.Invalidate();
    }

    public static void ParseCriteriaScores(string? criteria, Dictionary<string, decimal?> target)
    {
        if (string.IsNullOrWhiteSpace(criteria)) return;
        // 1. Thử parse JSON nếu chuỗi TieuChi ở dạng JSON
        if (criteria.TrimStart().StartsWith("{"))
        {
            try
            {
                using var doc = JsonDocument.Parse(criteria);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetDecimal(out var num))
                        target[prop.Name] = num;
                }
                return;
            }
            catch { /* fallback sang regex */ }
        }

        // 2. Parse dạng "CoBan=85.5, DiaDiem=70, ThoiGian=90, HinhAnh=82.3" hoặc "CoBan: 85.5% | ..."
        var matches = Regex.Matches(criteria, @"(CoBan|DiaDiem|ThoiGian|HinhAnh)\s*[:=]\s*(\d+(?:[.,]\d+)?)", RegexOptions.IgnoreCase);
        foreach (Match m in matches)
        {
            var rawNum = m.Groups[2].Value.Replace(',', '.');
            if (decimal.TryParse(rawNum, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var num))
                target[m.Groups[1].Value] = num;
        }
    }

    private async Task CompareSelectedImagesWithAiAsync()
    {
        if (_lastBodyBytes == null || _lastMissingBytes == null)
        {
            MessageBox.Show(this, "Cần có đủ ảnh ở cả hai hồ sơ để chạy so sánh AI.", "Thiếu ảnh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        btnCompareAi.Enabled = false;
        lblAiFaceResult.Text = "⏳ Đang gọi AI CLIP/Embedding…";
        try
        {
            var res = await AiResultClient.CompareFacesAsync(_lastBodyBytes, "body.jpg", _lastMissingBytes, "missing.jpg");
            _criteriaValues["HinhAnh"] = (decimal)res.SimilarityScore;
            var (_, _, lblVal, bar) = _criteriaBars[3];
            lblVal.Text = $"{res.SimilarityScore:0.#}%";
            lblVal.ForeColor = ColorForScore((decimal)res.SimilarityScore);
            bar.Invalidate();

            var faceTag = (res.FaceDetectedA || res.FaceDetectedB) ? "Có nhận diện khuôn mặt" : "So khớp toàn ảnh (Embedding)";
            lblAiFaceResult.Text = $"| 🤖 AI Ảnh: {res.SimilarityScore:0.##}% (Cosine={res.CosineSimilarity:0.###}, {faceTag})";
        }
        catch (Exception ex)
        {
            lblAiFaceResult.Text = $"| ⚠ AI: {ex.Message}";
        }
        finally
        {
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
        }
    }

    private async Task<byte[]?> LoadFirstImageAsync(long profileId, string foreignKey, PictureBox target)
    {
        if (!AccessControl.Can(ResourceFile, ActionView)) { target.Image = null; return null; }
        using var db = Program.NewDb();
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT TOP (1) MaHinhAnh FROM dbo.HinhAnh WHERE {foreignKey} = @id AND TrangThai = N'HoatDong' ORDER BY ThoiGianTaiLen DESC";
        AddParam(cmd, "@id", profileId);
        var value = await cmd.ExecuteScalarAsync();
        if (value is not long imageId) { target.Image = null; return null; }

        var imageBytes = await RemoteImageClient.ReadImageBytesAsync(imageId, true);
        if (imageBytes == null) { target.Image = null; return null; }
        try
        {
            using var stream = new MemoryStream(imageBytes);
            using var loaded = Image.FromStream(stream);
            target.Image?.Dispose();
            target.Image = new Bitmap(loaded);
        }
        catch
        {
            var bmp = new Bitmap(320, 200);
            using var g = Graphics.FromImage(bmp);
            g.Clear(UITheme.Soft);
            using var f = UITheme.FontBold(9f);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString($"Ảnh #{imageId} đã tải ({imageBytes.Length / 1024} KB)\nSẵn sàng gửi AI so sánh", f, Brushes.Black, new RectangleF(10, 10, 300, 180), sf);
            target.Image?.Dispose();
            target.Image = bmp;
        }
        return imageBytes;
    }

    private async Task CreateVerificationAsync()
    {
        if (grid.CurrentRow?.Tag is not MatchOption match) return;
        if (!PermissionUi.Check(this, ResourceVerification, ActionCreate)) return;
        btnThamTra.Enabled = false;
        try
        {
            using var db = Program.NewDb();
            var output = new SqlParameter("@MaXacMinh", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
            var method = "Đối chiếu hồ sơ và hình ảnh";
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_TaoXacMinh {match.Id}, {AccessControl.UserId ?? 0}, {method}, {output} OUT
                """);
            MessageBox.Show(this, $"Đã tạo phiên thẩm tra #{output.Value} cho hồ sơ thi thể #{match.BodyId} và người mất tích #{match.MissingId}.\r\n\r\nAI chỉ gợi ý mức độ tương đồng; cán bộ có thẩm quyền quyết định kết quả.", "Đã chuyển sang thẩm tra", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RunMatchAsync();
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không thể chuyển thẩm tra", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private void ClearComparison()
    {
        _currentScore = 0;
        _criteriaValues.Clear();
        lblTotalBadge.Text = "—";
        lblLevelBadge.Text = "Chưa chọn";
        lblLevelBadge.BackColor = UITheme.Muted;
        lblCriteriaRaw.Text = "";
        lblAiFaceResult.Text = "";
        foreach (var (_, _, lblVal, bar) in _criteriaBars)
        {
            lblVal.Text = "—";
            bar.Invalidate();
        }
        pnlTotalBar.Invalidate();

        lblBody.Text = "Chọn một ứng viên để so sánh.";
        lblMissing.Text = "Chưa chọn hồ sơ người mất tích.";
        _lastBodyBytes = _lastMissingBytes = null;
        picBody.Image?.Dispose();
        picMissing.Image?.Dispose();
        picBody.Image = picMissing.Image = null;
    }

    private static Color ColorForScore(decimal? score) => score switch
    {
        > 90 => ColorTranslator.FromHtml("#dc2626"), // Đỏ - Ưu tiên
        > 75 => ColorTranslator.FromHtml("#d97706"), // Cam - Cần xác minh
        > 50 => ColorTranslator.FromHtml("#16a34a"), // Xanh - Có khả năng
        _ => ColorTranslator.FromHtml("#64748b")     // Xám - Thấp
    };

    private static string LabelFor(decimal? score) => score switch
    {
        > 90 => "Ưu tiên (>90%)",
        > 75 => "Cần xác minh (>75%)",
        > 50 => "Có khả năng (>50%)",
        null => "Chưa có điểm",
        _ => "Thấp"
    };

    private static string Val(IDataRecord row, int index) => row.IsDBNull(index) ? "Chưa có dữ liệu" : Convert.ToString(row.GetValue(index)) ?? "Chưa có dữ liệu";

    private static void AddParam(System.Data.Common.DbCommand cmd, string name, object? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value ?? DBNull.Value;
        cmd.Parameters.Add(p);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            picBody.Image?.Dispose();
            picMissing.Image?.Dispose();
        }
        base.Dispose(disposing);
    }
}
