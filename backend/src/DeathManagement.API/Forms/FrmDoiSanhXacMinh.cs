using System.Data;
using System.Drawing.Drawing2D;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>Màn hình chạy đối sánh, xem ứng viên và mở phiên thẩm tra xác minh.</summary>
public sealed class FrmDoiSanhXacMinh : Form
{
    private readonly ComboBox cboThiThe = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 430 };
    private readonly NumericUpDown nudNguong = new() { Minimum = 0, Maximum = 100, DecimalPlaces = 2, Increment = 0.01m, Value = 50.01m, Width = 95 };
    private readonly Button btnChay = new() { Text = "CHẠY ĐỐI SÁNH", AutoSize = true, Padding = new Padding(14, 6, 14, 6), BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    private readonly Button btnThamTra = new() { Text = "CHUYỂN SANG THẨM TRA", AutoSize = true, Padding = new Padding(14, 6, 14, 6), BackColor = UITheme.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Enabled = false };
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
    private readonly PictureBox picBody = CreatePicture();
    private readonly PictureBox picMissing = CreatePicture();
    private readonly Label lblBody = CreateDetailsLabel();
    private readonly Label lblMissing = CreateDetailsLabel();
    private readonly List<MatchOption> matches = [];

    private sealed record BodyOption(long Id, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record MatchOption(long Id, long BodyId, long MissingId, string Name, decimal? Score, string? Level, string Status, string? Criteria);
    private sealed record BodyProfile(string? Location, DateTime FoundAt, string? Gender, short? Age, decimal? Height, string? Characteristics);
    private sealed record MissingProfile(string Name, DateTime? BirthDate, string? Gender, DateTime? MissingAt, string? Location, decimal? Height, string? Characteristics);

    public FrmDoiSanhXacMinh()
    {
        Text = "Đối sánh hồ sơ thi thể & người mất tích";
        Size = new Size(1280, 820);
        MinimumSize = new Size(1024, 680);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUi();
        Shown += async (_, _) => await LoadBodiesAsync();
        btnChay.Click += async (_, _) => await RunMatchAsync();
        btnThamTra.Click += async (_, _) => await CreateVerificationAsync();
        grid.SelectionChanged += async (_, _) => await LoadComparisonAsync();
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = UITheme.Navy, Padding = new Padding(18, 10, 18, 8) };
        header.Controls.Add(new Label { Text = "ĐỐI SÁNH HỒ SƠ THI THỂ", Font = UITheme.FontHeading(13), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 10) });
        header.Controls.Add(new Label { Text = "Điểm số là gợi ý; cán bộ đối chiếu hồ sơ và quyết định việc thẩm tra.", Font = UITheme.FontRegular(9), ForeColor = UITheme.Gold, AutoSize = true, Location = new Point(20, 42) });

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, MinimumSize = new Size(0, 58), Padding = new Padding(14, 10, 14, 8), BackColor = Color.White, WrapContents = true };
        toolbar.Controls.Add(new Label { Text = "Hồ sơ thi thể", AutoSize = true, Margin = new Padding(2, 8, 6, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(cboThiThe);
        toolbar.Controls.Add(new Label { Text = "Điểm tối thiểu", AutoSize = true, Margin = new Padding(12, 8, 5, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(nudNguong);
        btnChay.FlatAppearance.BorderSize = 0;
        toolbar.Controls.Add(btnChay);
        btnThamTra.FlatAppearance.BorderSize = 0;
        toolbar.Controls.Add(btnThamTra);
        toolbar.Controls.Add(lblStatus);

        var split = new SplitContainer { Dock = DockStyle.Fill, BackColor = UITheme.Bg, Padding = new Padding(10) };
        Shown += (_, _) =>
        {
            if (split.Width > 100)
                split.SplitterDistance = Math.Clamp(370, split.Panel1MinSize, split.Width - split.Panel2MinSize);
        };
        var candidateCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
        var title = new Label { Text = "ỨNG VIÊN TIỀM NĂNG", Dock = DockStyle.Top, Height = 32, Font = UITheme.FontBold(10), ForeColor = UITheme.Navy };
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Rank", HeaderText = "#", FillWeight = 30 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Người mất tích", FillWeight = 115 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Score", HeaderText = "Điểm", FillWeight = 48 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Level", HeaderText = "Mức độ", FillWeight = 82 });
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag is not MatchOption item) return;
            var score = item.Score ?? 0;
            var color = score > 90 ? ColorTranslator.FromHtml("#b91c1c") : score > 75 ? ColorTranslator.FromHtml("#b45309") : score > 50 ? ColorTranslator.FromHtml("#047857") : UITheme.Muted;
            e.CellStyle!.ForeColor = color;
            if (grid.Columns[e.ColumnIndex].Name == "Score") e.CellStyle.Font = UITheme.FontBold(9);
        };
        candidateCard.Controls.Add(grid);
        candidateCard.Controls.Add(title);
        split.Panel1.Controls.Add(candidateCard);

        var compare = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(4), BackColor = UITheme.Bg };
        compare.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        compare.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        compare.Controls.Add(CreateProfileCard("THI THỂ", picBody, lblBody), 0, 0);
        compare.Controls.Add(CreateProfileCard("NGƯỜI MẤT TÍCH", picMissing, lblMissing), 1, 0);
        split.Panel2.Controls.Add(compare);

        Controls.Add(split);
        Controls.Add(toolbar);
        Controls.Add(header);
    }

    private static Panel CreateProfileCard(string title, PictureBox picture, Label details)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12), Margin = new Padding(5) };
        var heading = new Label { Text = title, Dock = DockStyle.Top, Height = 30, Font = UITheme.FontBold(10), ForeColor = UITheme.Navy };
        picture.Dock = DockStyle.Top;
        picture.Height = 220;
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

    private async Task LoadBodiesAsync()
    {
        if (!AccessControl.Can(ResourceBody, ActionView))
        {
            btnChay.Enabled = false;
            lblStatus.Text = "Không có quyền xem hồ sơ thi thể.";
            return;
        }
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT MaHoSoThiThe, TrangThai, ISNULL(DiaDiem, N'Chưa rõ') FROM dbo.HoSoThiThe WHERE TrangThai NOT IN (N'DaXacDinh', N'DaBanGiao', N'DongHoSo') ORDER BY MaHoSoThiThe DESC";
            using var reader = await cmd.ExecuteReaderAsync();
            var items = new List<BodyOption>();
            while (await reader.ReadAsync())
                items.Add(new BodyOption(reader.GetInt64(0), $"#{reader.GetInt64(0)} · {reader.GetString(2)} · {reader.GetString(1)}"));
            cboThiThe.DataSource = items;
            if (items.Count == 0) lblStatus.Text = "Chưa có hồ sơ thi thể đang hoạt động.";
        }
        catch (Exception ex) { lblStatus.Text = "Không tải được hồ sơ: " + ex.Message; }
    }

    private async Task RunMatchAsync()
    {
        if (cboThiThe.SelectedItem is not BodyOption body) return;
        if (!PermissionUi.Check(this, ResourceMatching, ActionCreate) ||
            !PermissionUi.Check(this, ResourceBody, ActionView) ||
            !PermissionUi.Check(this, ResourceMissingPerson, ActionView)) return;

        btnChay.Enabled = false;
        btnThamTra.Enabled = false;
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

            var bodyText = $"Mã hồ sơ: #{match.BodyId}\r\nThời gian phát hiện: {Val(reader, 1)}\r\nĐịa điểm: {Val(reader, 0)}\r\nGiới tính: {Val(reader, 2)}\r\nTuổi ước lượng: {Val(reader, 3)}\r\nChiều cao: {Val(reader, 4)} cm\r\n\r\nĐặc điểm cơ thể:\r\n{Val(reader, 5)}";
            var missingText = $"{reader.GetString(6)} · Hồ sơ #{match.MissingId}\r\nNgày sinh: {Val(reader, 7)}\r\nGiới tính: {Val(reader, 8)}\r\nThời gian mất tích: {Val(reader, 9)}\r\nNơi mất tích: {Val(reader, 10)}\r\nChiều cao: {Val(reader, 11)} cm\r\n\r\nĐặc điểm nhận dạng:\r\n{Val(reader, 12)}";
            lblBody.Text = bodyText;
            lblMissing.Text = missingText;
            reader.Close();
            await LoadFirstImageAsync(match.BodyId, "MaHoSoThiThe", picBody);
            await LoadFirstImageAsync(match.MissingId, "MaHoSoMatTich", picMissing);
            lblStatus.Text = $"Đang xem #{match.BodyId} ↔ #{match.MissingId} · {match.Score:0.##}% · {LabelFor(match.Score)}";
        }
        catch (Exception ex) { lblStatus.Text = "Không tải được thông tin so sánh: " + ex.Message; }
    }

    private async Task LoadFirstImageAsync(long profileId, string foreignKey, PictureBox target)
    {
        if (!AccessControl.Can(ResourceFile, ActionView)) { target.Image = null; return; }
        using var db = Program.NewDb();
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT TOP (1) MaHinhAnh FROM dbo.HinhAnh WHERE {foreignKey} = @id AND TrangThai = N'HoatDong' ORDER BY ThoiGianTaiLen DESC";
        AddParam(cmd, "@id", profileId);
        var value = await cmd.ExecuteScalarAsync();
        if (value is not long imageId) { target.Image = null; return; }

        var service = new ImageService(db);
        var imageBytes = await service.DocDuLieuHinhAnhAsync(imageId, coQuyenXemNhayCam: true);
        if (imageBytes == null) { target.Image = null; return; }
        using var stream = new MemoryStream(imageBytes);
        using var loaded = Image.FromStream(stream);
        target.Image?.Dispose();
        target.Image = new Bitmap(loaded);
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
        lblBody.Text = "Chọn một ứng viên để so sánh.";
        lblMissing.Text = "Chưa chọn hồ sơ người mất tích.";
        picBody.Image?.Dispose();
        picMissing.Image?.Dispose();
        picBody.Image = picMissing.Image = null;
    }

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
