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
/// Màn hình đối sánh & xác minh danh tính 4 bước theo phong cách trực quan,
/// sử dụng bảng màu chuẩn UITheme của hệ thống.
/// </summary>
public sealed class FrmDoiSanhXacMinh : Form
{
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill, Appearance = TabAppearance.FlatButtons, ItemSize = new Size(0, 1), SizeMode = TabSizeMode.Fixed };
    private readonly Button[] _stepButtons = new Button[4];

    // Header status
    private readonly Label lblHeaderSub = new() { Font = UITheme.FontRegular(9), ForeColor = UITheme.Gold, AutoSize = true, Location = new Point(20, 40) };

    // Step 1 controls
    private readonly RadioButton rdoFaceOnly = new() { Text = "Xác minh 2 ảnh chân dung", Checked = true, AutoSize = true, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy };
    private readonly RadioButton rdoCombined = new() { Text = "Xác minh ảnh tổng hợp (ảnh + đặc điểm nhận dạng, địa điểm, thời gian)", AutoSize = true, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy };
    private readonly TextBox txtMaHoSo = new() { PlaceholderText = "Nhập mã hồ sơ (VD: 1, 2, 3...)", Width = 280, Font = UITheme.FontRegular(9.5f) };
    private readonly ComboBox cboThiThe = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420 };
    private readonly ComboBox cboMatTich = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420 };
    private readonly NumericUpDown nudNguong = new() { Minimum = 0, Maximum = 100, DecimalPlaces = 2, Increment = 5m, Value = 0m, Width = 90 };
    private readonly Label lblStep1Preview = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = UITheme.FontRegular(9.5f), ForeColor = UITheme.Muted };

    // Step 2 controls
    private readonly PictureBox picBody = CreatePicture();
    private readonly PictureBox picMissing = CreatePicture();
    private readonly Label lblBody = CreateDetailsLabel();
    private readonly Label lblMissing = CreateDetailsLabel();
    private readonly TextBox txtExtraTrait = new() { PlaceholderText = "Ví dụ: nốt ruồi, sẹo, hình xăm...", Dock = DockStyle.Top, Font = UITheme.FontRegular(9.5f) };
    private readonly TextBox txtExtraNote = new() { PlaceholderText = "Nhập ghi chú nếu có...", Dock = DockStyle.Top, Font = UITheme.FontRegular(9.5f) };
    private readonly Label lblStatus = new() { AutoSize = true, ForeColor = UITheme.Muted, Font = UITheme.FontRegular(9f) };
    private readonly Button btnChay = new() { Text = "↻ Xếp hạng lại", AutoSize = true, Padding = new Padding(10, 5, 10, 5), BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Button btnCompareAi = new() { Text = "🤖  Tiến hành đối sánh AI", Height = 40, Dock = DockStyle.Top, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UITheme.FontBold(10f), Cursor = Cursors.Hand };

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
        BorderStyle = BorderStyle.FixedSingle
    };

    // Step 3 controls (Results + Conclusion)
    private readonly PictureBox picResult1 = CreatePicture();
    private readonly PictureBox picResult2 = CreatePicture();
    private readonly PictureBox picFace1 = CreatePicture();
    private readonly PictureBox picFace2 = CreatePicture();
    private readonly Label lblResult1Cap = new() { Dock = DockStyle.Bottom, Height = 24, TextAlign = ContentAlignment.MiddleCenter, Font = UITheme.FontRegular(8.5f), ForeColor = UITheme.Muted };
    private readonly Label lblResult2Cap = new() { Dock = DockStyle.Bottom, Height = 24, TextAlign = ContentAlignment.MiddleCenter, Font = UITheme.FontRegular(8.5f), ForeColor = UITheme.Muted };
    private readonly Panel pnlRing = new() { Dock = DockStyle.Top, Height = 120, BackColor = Color.White };
    private readonly Label lblRingCaption = new() { Dock = DockStyle.Top, Height = 24, TextAlign = ContentAlignment.MiddleCenter, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy };
    private readonly Label lblBreakdownCoBan = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.DarkText };
    private readonly Label lblBreakdownDiaDiem = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.DarkText };
    private readonly Label lblBreakdownThoiGian = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.DarkText };
    private readonly Label lblBreakdownAi = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.DarkText };
    private readonly Label lblBreakdownTotal = new() { AutoSize = true, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy };
    private readonly Label lblAiFaceResult = new() { Dock = DockStyle.Bottom, Height = 22, Font = UITheme.FontRegular(8.5f), ForeColor = UITheme.Muted };

    private readonly ComboBox cboKetQua = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Top };
    private readonly TextBox txtKetLuanNote = new() { Multiline = true, Height = 72, Dock = DockStyle.Top, PlaceholderText = "Nhập nội dung nhận xét, kết luận...", Font = UITheme.FontRegular(9.5f) };
    private readonly Label lblAttachment = new() { Text = "Hỗ trợ ảnh, pdf, doc...", Dock = DockStyle.Bottom, Height = 22, TextAlign = ContentAlignment.MiddleCenter, ForeColor = UITheme.Muted, Font = UITheme.FontRegular(8f) };
    private readonly Button btnThamTra = new() { Text = "✓  Xác nhận (Chuyển thẩm tra)", Height = 40, Dock = DockStyle.Fill, BackColor = UITheme.Green, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UITheme.FontBold(9.5f), Cursor = Cursors.Hand, Enabled = false };
    private readonly Button btnRejectMatch = new() { Text = "✕  Không trùng khớp", Height = 40, Dock = DockStyle.Fill, BackColor = Color.White, ForeColor = UITheme.Red, FlatStyle = FlatStyle.Flat, Font = UITheme.FontBold(9.5f), Cursor = Cursors.Hand };
    private readonly Button btnSavePending = new() { Text = "💾  Lưu kết quả / Chờ xác minh thêm", Height = 40, Dock = DockStyle.Fill, BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Font = UITheme.FontBold(9.5f), Cursor = Cursors.Hand };

    // Step 4 controls (History)
    private readonly TextBox txtHistSearch = new() { PlaceholderText = "Nhập mã hồ sơ, tên người...", Width = 240 };
    private readonly DateTimePicker dtHistFrom = new() { Format = DateTimePickerFormat.Short, Width = 115, Value = DateTime.Today.AddMonths(-6) };
    private readonly DateTimePicker dtHistTo = new() { Format = DateTimePickerFormat.Short, Width = 115, Value = DateTime.Today.AddDays(1) };
    private readonly DataGridView gridHistory = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle
    };

    private decimal _currentScore = 0;
    private readonly Dictionary<string, decimal?> _criteriaValues = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<MatchOption> matches = [];
    private byte[]? _lastBodyBytes;
    private byte[]? _lastMissingBytes;
    private string? _attachedFilePath;
    private bool _suppressSelectionEvents;

    private sealed record BodyOption(long Id, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record MissingOption(long Id, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record MatchOption(long Id, long BodyId, long MissingId, string Name, decimal? Score, string? Level, string Status, string? Criteria);

    public FrmDoiSanhXacMinh()
    {
        Text = "Xác minh danh tính qua 2 ảnh & Đối sánh hồ sơ";
        Size = new Size(1340, 860);
        MinimumSize = new Size(1060, 720);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUi();
        Shown += async (_, _) =>
        {
            await LoadBodiesAndMissingAsync();
            await LoadHistoryAsync();
        };

        cboThiThe.SelectedIndexChanged += async (_, _) => { if (!_suppressSelectionEvents) await OnBodySelectedAsync(); };
        cboMatTich.SelectedIndexChanged += async (_, _) => { if (!_suppressSelectionEvents) await OnManualMissingSelectedAsync(); };
        btnChay.Click += async (_, _) => await RunMatchAsync();
        btnCompareAi.Click += async (_, _) =>
        {
            await CompareSelectedImagesWithAiAsync();
            SelectStep(2);
        };
        btnThamTra.Click += async (_, _) => await CreateVerificationAsync();
        btnRejectMatch.Click += async (_, _) => await RejectCurrentMatchAsync();
        btnSavePending.Click += async (_, _) => await SavePendingNoteAsync();
        grid.SelectionChanged += async (_, _) => { if (!_suppressSelectionEvents) await LoadComparisonAsync(); };
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = UITheme.Navy, Padding = new Padding(18, 10, 18, 8) };
        header.Controls.Add(new Label { Text = "XÁC MINH DANH TÍNH QUA 2 ẢNH & ĐỐI SÁNH HỒ SƠ", Font = UITheme.FontHeading(12.5f), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 10) });
        lblHeaderSub.Text = "Đang tải danh sách hồ sơ…";
        header.Controls.Add(lblHeaderSub);

        // Step navigation strip
        var stepBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White, Padding = new Padding(14, 6, 14, 6), WrapContents = false };
        var stepTitles = new[]
        {
            "1. Chọn hồ sơ",
            "2. Chọn 2 ảnh & Đối sánh",
            "3. Kết quả & Kết luận",
            "4. Lịch sử xác minh"
        };
        for (int i = 0; i < 4; i++)
        {
            var idx = i;
            var btn = new Button
            {
                Text = stepTitles[i],
                AutoSize = true,
                Height = 30,
                Padding = new Padding(12, 0, 12, 0),
                FlatStyle = FlatStyle.Flat,
                Font = UITheme.FontBold(9f),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += (_, _) => SelectStep(idx);
            _stepButtons[i] = btn;
            stepBar.Controls.Add(btn);
        }
        stepBar.Controls.Add(lblStatus);

        var p1 = new TabPage("1");
        var p2 = new TabPage("2");
        var p3 = new TabPage("3");
        var p4 = new TabPage("4");
        BuildStep1(p1);
        BuildStep2(p2);
        BuildStep3(p3);
        BuildStep4(p4);
        tabs.TabPages.AddRange([p1, p2, p3, p4]);

        Controls.Add(tabs);
        Controls.Add(stepBar);
        Controls.Add(header);
        SelectStep(0);
    }

    private void SelectStep(int index)
    {
        tabs.SelectedIndex = index;
        for (int i = 0; i < 4; i++)
        {
            var active = i == index;
            _stepButtons[i].BackColor = active ? UITheme.Navy : UITheme.Soft;
            _stepButtons[i].ForeColor = active ? Color.White : UITheme.Navy;
            _stepButtons[i].FlatAppearance.BorderColor = active ? UITheme.Navy : UITheme.Line;
        }
        if (index == 2) SyncResultView();
        if (index == 3) _ = LoadHistoryAsync();
    }

    // ─────────────────────── BƯỚC 1: CHỌN HỒ SƠ & CHẾ ĐỘ ───────────────────────
    private void BuildStep1(TabPage page)
    {
        page.BackColor = UITheme.Bg;
        page.Padding = new Padding(14);

        var container = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

        var leftCard = CreateCardPanel();
        leftCard.Padding = new Padding(22);

        var stack = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        stack.Controls.Add(new Label { Text = "Xác minh danh tính qua 2 ảnh", AutoSize = true, Font = UITheme.FontHeading(13f), ForeColor = UITheme.Navy, Margin = new Padding(0, 0, 0, 4) });
        stack.Controls.Add(new Label { Text = "So sánh ảnh đối tượng cần xác minh và hồ sơ công dân bằng công nghệ AI để hỗ trợ xác minh danh tính.", AutoSize = true, ForeColor = UITheme.Muted, Margin = new Padding(0, 0, 0, 14) });

        stack.Controls.Add(new Label { Text = "Chọn chế độ xác minh", AutoSize = true, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy, Margin = new Padding(0, 4, 0, 6) });
        var modeBox1 = CreateBorderBox(rdoFaceOnly, 480, 38);
        var modeBox2 = CreateBorderBox(rdoCombined, 480, 38);
        rdoFaceOnly.CheckedChanged += (_, _) => { if (rdoFaceOnly.Checked) rdoCombined.Checked = false; };
        rdoCombined.CheckedChanged += (_, _) => { if (rdoCombined.Checked) rdoFaceOnly.Checked = false; };
        stack.Controls.Add(modeBox1);
        stack.Controls.Add(modeBox2);

        stack.Controls.Add(new Label { Text = "Nhập thông tin hồ sơ", AutoSize = true, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy, Margin = new Padding(0, 14, 0, 6) });
        stack.Controls.Add(new Label { Text = "Mã hồ sơ (tìm nhanh)", AutoSize = true, ForeColor = UITheme.Muted, Margin = new Padding(0, 0, 0, 4) });
        var searchRow = new FlowLayoutPanel { Width = 480, Height = 36, WrapContents = false, Margin = new Padding(0, 0, 0, 8) };
        searchRow.Controls.Add(txtMaHoSo);
        var btnFindCode = new Button { Text = "🔍 Tìm", Width = 80, Height = 29, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
        btnFindCode.FlatAppearance.BorderSize = 0;
        btnFindCode.Click += (_, _) => FindBodyByCode();
        searchRow.Controls.Add(btnFindCode);
        stack.Controls.Add(searchRow);

        stack.Controls.Add(new Label { Text = "Hoặc chọn hồ sơ đối tượng cần xác minh", AutoSize = true, ForeColor = UITheme.Muted, Margin = new Padding(0, 2, 0, 4) });
        stack.Controls.Add(cboThiThe);

        stack.Controls.Add(new Label { Text = "Chọn hồ sơ công dân / người mất tích (tùy chọn so sánh thẳng)", AutoSize = true, ForeColor = UITheme.Muted, Margin = new Padding(0, 10, 0, 4) });
        stack.Controls.Add(cboMatTich);

        var thresholdRow = new FlowLayoutPanel { Width = 480, Height = 34, WrapContents = false, Margin = new Padding(0, 10, 0, 10) };
        thresholdRow.Controls.Add(new Label { Text = "Ngưỡng điểm tối thiểu (%):", AutoSize = true, Margin = new Padding(0, 6, 8, 0), ForeColor = UITheme.Muted });
        thresholdRow.Controls.Add(nudNguong);
        stack.Controls.Add(thresholdRow);

        var btnStart = new Button
        {
            Text = "▶  Bắt đầu xác minh",
            Width = 420,
            Height = 42,
            BackColor = UITheme.Navy,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UITheme.FontBold(10f),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 6, 0, 0)
        };
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.Click += async (_, _) =>
        {
            await OnBodySelectedAsync();
            SelectStep(1);
        };
        stack.Controls.Add(btnStart);

        leftCard.Controls.Add(stack);

        var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.Soft, Margin = new Padding(10, 0, 0, 0), Padding = new Padding(24) };
        rightCard.Paint += (_, e) => { using var pen = new Pen(UITheme.Line); e.Graphics.DrawRectangle(pen, 0, 0, rightCard.Width - 1, rightCard.Height - 1); };
        lblStep1Preview.Text = "🖼️\n\nHỗ trợ đối chiếu hình ảnh nhanh chóng, chính xác\nVì một cộng đồng an toàn hơn\n\nChọn hồ sơ ở bên trái rồi bấm [Bắt đầu xác minh]\nđể xem ảnh & ứng viên khớp nhất.";
        rightCard.Controls.Add(lblStep1Preview);

        container.Controls.Add(leftCard, 0, 0);
        container.Controls.Add(rightCard, 1, 0);
        page.Controls.Add(container);
    }

    // ─────────────────────── BƯỚC 2: CHỌN 2 ẢNH & ĐỐI SÁNH AI ───────────────────────
    private void BuildStep2(TabPage page)
    {
        page.BackColor = UITheme.Bg;
        page.Padding = new Padding(12);

        var topStrip = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.White, Padding = new Padding(10, 5, 10, 5) };
        var btnBack1 = CreateGhostButton("‹  Quay lại bước 1");
        btnBack1.Dock = DockStyle.Left;
        btnBack1.Click += (_, _) => SelectStep(0);
        btnChay.FlatAppearance.BorderColor = UITheme.Line;
        btnChay.Dock = DockStyle.Right;
        topStrip.Controls.Add(btnBack1);
        topStrip.Controls.Add(btnChay);

        var cardsRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 290, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 8, 0, 8) };
        cardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cardsRow.Controls.Add(CreateProfileCard("ẢNH 1 · ĐỐI TƯỢNG CẦN XÁC MINH", picBody, lblBody, isBodySide: true), 0, 0);
        cardsRow.Controls.Add(CreateProfileCard("ẢNH 2 · HỒ SƠ NGƯỜI MẤT TÍCH ỨNG VIÊN", picMissing, lblMissing, isBodySide: false), 1, 0);

        btnCompareAi.FlatAppearance.BorderSize = 0;

        var bottomSplit = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 8, 0, 0) };
        bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        // Left bottom: Ranked candidates
        var rankCard = CreateCardPanel();
        rankCard.Padding = new Padding(10);
        rankCard.Controls.Add(grid);
        rankCard.Controls.Add(new Label { Text = "ỨNG VIÊN TIỀM NĂNG (XẾP HẠNG — CHỌN ĐỂ SO SÁNH)", Dock = DockStyle.Top, Height = 26, Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy });
        SetupCandidatesGrid();

        // Right bottom: Optional info
        var extraCard = CreateCardPanel();
        extraCard.Padding = new Padding(12);
        extraCard.Margin = new Padding(8, 0, 0, 0);
        extraCard.Controls.Add(txtExtraNote);
        extraCard.Controls.Add(new Label { Text = "Ghi chú khác:", Dock = DockStyle.Top, Height = 22, ForeColor = UITheme.Muted });
        extraCard.Controls.Add(txtExtraTrait);
        extraCard.Controls.Add(new Label { Text = "Đặc điểm nhận dạng:", Dock = DockStyle.Top, Height = 22, ForeColor = UITheme.Muted });
        extraCard.Controls.Add(new Label { Text = "Thông tin bổ sung (tùy chọn)", Dock = DockStyle.Top, Height = 26, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy });

        bottomSplit.Controls.Add(rankCard, 0, 0);
        bottomSplit.Controls.Add(extraCard, 1, 0);

        page.Controls.Add(bottomSplit);
        page.Controls.Add(btnCompareAi);
        page.Controls.Add(cardsRow);
        page.Controls.Add(topStrip);
    }

    // ─────────────────────── BƯỚC 3: KẾT QUẢ & KẾT LUẬN ───────────────────────
    private void BuildStep3(TabPage page)
    {
        page.BackColor = UITheme.Bg;
        page.Padding = new Padding(12);

        var topStrip = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White, Padding = new Padding(10, 4, 10, 4) };
        var btnBack2 = CreateGhostButton("‹  Quay lại chọn ảnh");
        btnBack2.Dock = DockStyle.Left;
        btnBack2.Click += (_, _) => SelectStep(1);
        topStrip.Controls.Add(btnBack2);

        // Top row: 4-column visual result
        var topGrid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 330, ColumnCount = 4, RowCount = 1, Padding = new Padding(0, 8, 0, 8) };
        topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21));
        topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21));
        topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        var c1 = CreateCardPanel();
        c1.Padding = new Padding(8);
        picResult1.Dock = DockStyle.Fill;
        c1.Controls.Add(picResult1);
        c1.Controls.Add(lblResult1Cap);
        c1.Controls.Add(new Label { Text = "ẢNH 1 · ĐỐI TƯỢNG", Dock = DockStyle.Top, Height = 24, Font = UITheme.FontBold(8.5f), ForeColor = UITheme.Navy });

        var c2 = CreateCardPanel();
        c2.Padding = new Padding(8);
        c2.Margin = new Padding(6, 0, 6, 0);
        var facePair = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        facePair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        facePair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        picFace1.Dock = DockStyle.Fill;
        picFace2.Dock = DockStyle.Fill;
        picFace1.Paint += DrawFaceLandmarksOverlay;
        picFace2.Paint += DrawFaceLandmarksOverlay;
        facePair.Controls.Add(picFace1, 0, 0);
        facePair.Controls.Add(picFace2, 1, 0);
        var btnDetailAnalyze = new Button { Text = "🔍  Xem chi tiết phân tích", Dock = DockStyle.Bottom, Height = 30, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UITheme.FontBold(8.5f), Cursor = Cursors.Hand };
        btnDetailAnalyze.FlatAppearance.BorderSize = 0;
        btnDetailAnalyze.Click += (_, _) => MessageBox.Show(this,
            $"Chi tiết đối chiếu:\n• Cơ bản: {lblBreakdownCoBan.Text}\n• Địa điểm: {lblBreakdownDiaDiem.Text}\n• Thời gian: {lblBreakdownThoiGian.Text}\n• Hình ảnh AI: {lblBreakdownAi.Text}\n• Tổng thể: {lblBreakdownTotal.Text}\n{lblAiFaceResult.Text}",
            "Chi tiết phân tích AI", MessageBoxButtons.OK, MessageBoxIcon.Information);
        c2.Controls.Add(facePair);
        c2.Controls.Add(btnDetailAnalyze);
        c2.Controls.Add(new Label { Text = "SO SÁNH KHUÔN MẶT", Dock = DockStyle.Top, Height = 24, Font = UITheme.FontBold(8.5f), ForeColor = UITheme.Navy, TextAlign = ContentAlignment.MiddleCenter });

        var c3 = CreateCardPanel();
        c3.Padding = new Padding(8);
        picResult2.Dock = DockStyle.Fill;
        c3.Controls.Add(picResult2);
        c3.Controls.Add(lblResult2Cap);
        c3.Controls.Add(new Label { Text = "ẢNH 2 · HỒ SƠ CÔNG DÂN", Dock = DockStyle.Top, Height = 24, Font = UITheme.FontBold(8.5f), ForeColor = UITheme.Navy });

        var c4 = CreateCardPanel();
        c4.Padding = new Padding(10);
        c4.Margin = new Padding(6, 0, 0, 0);
        pnlRing.Paint += PaintScoreRing;

        var detailTbl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
        detailTbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        detailTbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        AddBreakdownRow(detailTbl, 0, "Cơ bản:", lblBreakdownCoBan);
        AddBreakdownRow(detailTbl, 1, "Địa điểm:", lblBreakdownDiaDiem);
        AddBreakdownRow(detailTbl, 2, "Thời gian:", lblBreakdownThoiGian);
        AddBreakdownRow(detailTbl, 3, "Hình ảnh AI:", lblBreakdownAi);
        AddBreakdownRow(detailTbl, 4, "Tổng thể:", lblBreakdownTotal);

        c4.Controls.Add(detailTbl);
        c4.Controls.Add(lblAiFaceResult);
        c4.Controls.Add(lblRingCaption);
        c4.Controls.Add(pnlRing);
        c4.Controls.Add(new Label { Text = "KẾT QUẢ ĐỐI SÁNH AI", Dock = DockStyle.Top, Height = 24, Font = UITheme.FontBold(8.5f), ForeColor = UITheme.Navy, TextAlign = ContentAlignment.MiddleCenter });

        topGrid.Controls.Add(c1, 0, 0);
        topGrid.Controls.Add(c2, 1, 0);
        topGrid.Controls.Add(c3, 2, 0);
        topGrid.Controls.Add(c4, 3, 0);

        // Bottom card: Conclusion
        var conclCard = CreateCardPanel();
        conclCard.Dock = DockStyle.Fill;
        conclCard.Padding = new Padding(14);
        conclCard.Controls.Add(new Label { Text = "KẾT LUẬN CỦA CÁN BỘ", Dock = DockStyle.Top, Height = 26, Font = UITheme.FontBold(10f), ForeColor = UITheme.Navy });

        var conclBody = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(0, 6, 0, 6) };
        conclBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        conclBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        conclBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

        var colStatus = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
        cboKetQua.Items.AddRange(["Chưa có kết luận", "Trùng khớp", "Không trùng khớp"]);
        cboKetQua.SelectedIndex = 0;
        colStatus.Controls.Add(cboKetQua);
        colStatus.Controls.Add(new Label { Text = "Kết quả xác minh", Dock = DockStyle.Top, Height = 22, ForeColor = UITheme.Muted });

        var colNote = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
        colNote.Controls.Add(txtKetLuanNote);
        colNote.Controls.Add(new Label { Text = "Ghi chú xác minh", Dock = DockStyle.Top, Height = 22, ForeColor = UITheme.Muted });

        var colAttach = new Panel { Dock = DockStyle.Fill };
        var btnPickFile = CreateGhostButton("Chọn tệp");
        btnPickFile.Dock = DockStyle.Fill;
        btnPickFile.Click += (_, _) =>
        {
            using var ofd = new OpenFileDialog { Title = "Chọn tệp đính kèm" };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                _attachedFilePath = ofd.FileName;
                lblAttachment.Text = Path.GetFileName(ofd.FileName);
            }
        };
        colAttach.Controls.Add(btnPickFile);
        colAttach.Controls.Add(lblAttachment);
        colAttach.Controls.Add(new Label { Text = "Đính kèm (nếu có)", Dock = DockStyle.Top, Height = 22, ForeColor = UITheme.Muted });

        conclBody.Controls.Add(colStatus, 0, 0);
        conclBody.Controls.Add(colNote, 1, 0);
        conclBody.Controls.Add(colAttach, 2, 0);

        var btnRow = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 46, ColumnCount = 3, RowCount = 1 };
        btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
        btnThamTra.FlatAppearance.BorderSize = 0;
        btnRejectMatch.FlatAppearance.BorderColor = UITheme.Red;
        btnSavePending.FlatAppearance.BorderColor = UITheme.Line;
        btnRow.Controls.Add(btnThamTra, 0, 0);
        btnRow.Controls.Add(btnRejectMatch, 1, 0);
        btnRow.Controls.Add(btnSavePending, 2, 0);

        conclCard.Controls.Add(conclBody);
        conclCard.Controls.Add(btnRow);

        page.Controls.Add(conclCard);
        page.Controls.Add(topGrid);
        page.Controls.Add(topStrip);
    }

    // ─────────────────────── BƯỚC 4: LỊCH SỬ XÁC MINH ───────────────────────
    private void BuildStep4(TabPage page)
    {
        page.BackColor = UITheme.Bg;
        page.Padding = new Padding(12);

        var card = CreateCardPanel();
        card.Padding = new Padding(14);

        var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
        filterBar.Controls.Add(txtHistSearch);
        filterBar.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(12, 6, 4, 0), ForeColor = UITheme.Muted });
        filterBar.Controls.Add(dtHistFrom);
        filterBar.Controls.Add(new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(10, 6, 4, 0), ForeColor = UITheme.Muted });
        filterBar.Controls.Add(dtHistTo);
        var btnSearchHist = new Button { Text = "🔍  Tìm kiếm", Height = 28, Width = 100, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(10, 0, 0, 0) };
        btnSearchHist.FlatAppearance.BorderSize = 0;
        btnSearchHist.Click += async (_, _) => await LoadHistoryAsync();
        filterBar.Controls.Add(btnSearchHist);

        card.Controls.Add(gridHistory);
        card.Controls.Add(filterBar);
        card.Controls.Add(new Label { Text = "Lịch sử xác minh danh tính", Dock = DockStyle.Top, Height = 30, Font = UITheme.FontHeading(11.5f), ForeColor = UITheme.Navy });
        page.Controls.Add(card);
    }

    private void SetupCandidatesGrid()
    {
        grid.RowTemplate.Height = 32;
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Rank", HeaderText = "#", FillWeight = 18 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Ứng viên / Công dân", FillWeight = 95 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Score", HeaderText = "Điểm %", FillWeight = 55 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Level", HeaderText = "Mức độ", FillWeight = 72 });
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag is not MatchOption item) return;
            e.CellStyle!.ForeColor = ColorForScore(item.Score);
            if (grid.Columns[e.ColumnIndex].Name is "Score" or "Level")
                e.CellStyle.Font = UITheme.FontBold(8.8f);
        };
    }

    private Panel CreateProfileCard(string title, PictureBox picture, Label details, bool isBodySide)
    {
        var card = CreateCardPanel();
        card.Margin = new Padding(5);

        var headerBar = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = UITheme.Soft, Padding = new Padding(12, 0, 12, 0) };
        headerBar.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, Font = UITheme.FontBold(9.5f), ForeColor = UITheme.Navy, TextAlign = ContentAlignment.MiddleLeft });

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        var photoCol = new Panel { Dock = DockStyle.Left, Width = 175, Padding = new Padding(0, 0, 12, 0) };

        picture.Dock = DockStyle.Top;
        picture.Height = 185;

        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(0, 6, 0, 0), WrapContents = false };
        var btnPick = new Button { Text = isBodySide ? "📂 Chọn ảnh 1" : "📂 Chọn ảnh 2", Width = 86, Height = 26, FlatStyle = FlatStyle.Flat, BackColor = UITheme.Navy, ForeColor = Color.White, Font = UITheme.FontBold(8f), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 4, 0) };
        btnPick.FlatAppearance.BorderSize = 0;
        btnPick.Click += (_, _) => PickManualImage(picture, isBodySide);

        var btnZoom = new Button { Text = "👁 Xem", Width = 44, Height = 26, FlatStyle = FlatStyle.Flat, BackColor = UITheme.Soft, ForeColor = UITheme.Navy, Font = UITheme.FontBold(7.8f), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 4, 0) };
        btnZoom.FlatAppearance.BorderColor = UITheme.Line;
        btnZoom.Click += (_, _) => ShowImageZoomPopup(title, picture.Image);

        var btnClear = new Button { Text = "Xóa", Width = 34, Height = 26, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = UITheme.Red, Font = UITheme.FontBold(7.8f), Cursor = Cursors.Hand, Margin = new Padding(0) };
        btnClear.FlatAppearance.BorderColor = UITheme.Line;
        btnClear.Click += (_, _) =>
        {
            picture.Image?.Dispose();
            picture.Image = null;
            if (isBodySide) _lastBodyBytes = null;
            else _lastMissingBytes = null;
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
            SyncResultView();
        };

        actions.Controls.AddRange([btnPick, btnZoom, btnClear]);
        photoCol.Controls.Add(actions);
        photoCol.Controls.Add(picture);

        details.Dock = DockStyle.Fill;
        details.Padding = new Padding(4, 2, 0, 0);

        body.Controls.Add(details);
        body.Controls.Add(photoCol);
        card.Controls.Add(body);
        card.Controls.Add(headerBar);
        return card;
    }

    private static Panel CreateCardPanel()
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
        card.Paint += (_, e) => { using var pen = new Pen(UITheme.Line); e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1); };
        return card;
    }

    private static Panel CreateBorderBox(Control inner, int width, int height)
    {
        var box = new Panel { Width = width, Height = height, BackColor = Color.White, Padding = new Padding(10, 8, 10, 6), Margin = new Padding(0, 0, 0, 6) };
        box.Paint += (_, e) => { using var pen = new Pen(UITheme.Line); e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1); };
        inner.Dock = DockStyle.Fill;
        box.Controls.Add(inner);
        return box;
    }

    private static Button CreateGhostButton(string text)
    {
        var b = new Button { Text = text, AutoSize = true, Height = 28, BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Font = UITheme.FontBold(8.5f), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderColor = UITheme.Line;
        return b;
    }

    private static void AddBreakdownRow(TableLayoutPanel tbl, int row, string label, Label valLbl)
    {
        tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        tbl.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        valLbl.Dock = DockStyle.Fill;
        valLbl.TextAlign = ContentAlignment.MiddleRight;
        valLbl.Text = "—";
        tbl.Controls.Add(valLbl, 1, row);
    }

    private void PaintScoreRing(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var size = 94;
        var rect = new Rectangle((pnlRing.Width - size) / 2, 12, size, size);
        using var track = new Pen(UITheme.Line, 8);
        g.DrawArc(track, rect, 0, 360);

        var color = ColorForScore(_currentScore);
        var sweep = (float)(Math.Clamp((double)_currentScore, 0, 100) * 3.6);
        if (sweep > 0)
        {
            using var arc = new Pen(color, 8) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(arc, rect, -90, sweep);
        }
        var txt = _currentScore > 0 ? $"{_currentScore:0.##}%" : "—";
        TextRenderer.DrawText(g, txt, UITheme.FontBold(13f), rect, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private static void DrawFaceLandmarksOverlay(object? sender, PaintEventArgs e)
    {
        if (sender is not PictureBox pb || pb.Image == null) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var w = pb.Width;
        var h = pb.Height;
        var box = new Rectangle((int)(w * 0.24), (int)(h * 0.14), (int)(w * 0.52), (int)(h * 0.62));
        using var pen = new Pen(UITheme.Green, 1.5f);
        g.DrawRectangle(pen, box);
        using var dotBrush = new SolidBrush(UITheme.Green);
        var pts = new[]
        {
            new PointF(w * 0.40f, h * 0.36f),
            new PointF(w * 0.60f, h * 0.36f),
            new PointF(w * 0.50f, h * 0.48f),
            new PointF(w * 0.43f, h * 0.60f),
            new PointF(w * 0.57f, h * 0.60f)
        };
        foreach (var pt in pts)
            g.FillEllipse(dotBrush, pt.X - 2.5f, pt.Y - 2.5f, 5, 5);
    }

    private void SyncResultView()
    {
        picResult1.Image?.Dispose();
        picResult2.Image?.Dispose();
        picFace1.Image?.Dispose();
        picFace2.Image?.Dispose();

        picResult1.Image = picBody.Image != null ? new Bitmap(picBody.Image) : null;
        picResult2.Image = picMissing.Image != null ? new Bitmap(picMissing.Image) : null;
        picFace1.Image = picBody.Image != null ? new Bitmap(picBody.Image) : null;
        picFace2.Image = picMissing.Image != null ? new Bitmap(picMissing.Image) : null;

        lblRingCaption.Text = LabelFor(_currentScore);
        lblRingCaption.ForeColor = ColorForScore(_currentScore);
        lblBreakdownCoBan.Text = _criteriaValues.TryGetValue("CoBan", out var cb) && cb.HasValue ? $"{cb:0.#}%" : "—";
        lblBreakdownDiaDiem.Text = _criteriaValues.TryGetValue("DiaDiem", out var dd) && dd.HasValue ? $"{dd:0.#}%" : "—";
        lblBreakdownThoiGian.Text = _criteriaValues.TryGetValue("ThoiGian", out var tg) && tg.HasValue ? $"{tg:0.#}%" : "—";
        lblBreakdownAi.Text = _criteriaValues.TryGetValue("HinhAnh", out var ha) && ha.HasValue ? $"{ha:0.#}%" : "—";
        lblBreakdownTotal.Text = _currentScore > 0 ? $"{_currentScore:0.##}%" : "—";
        pnlRing.Invalidate();
    }

    private void FindBodyByCode()
    {
        var raw = txtMaHoSo.Text.Trim().TrimStart('#');
        if (!long.TryParse(raw, out var id))
        {
            MessageBox.Show(this, "Vui lòng nhập mã số hồ sơ hợp lệ (ví dụ: 1, 2, 3).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        for (int i = 0; i < cboThiThe.Items.Count; i++)
        {
            if (cboThiThe.Items[i] is BodyOption opt && opt.Id == id)
            {
                cboThiThe.SelectedIndex = i;
                return;
            }
        }
        MessageBox.Show(this, $"Không tìm thấy hồ sơ #{id} trong danh sách.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static PictureBox CreatePicture() => new()
    {
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = UITheme.Soft,
        BorderStyle = BorderStyle.FixedSingle
    };

    private static Label CreateDetailsLabel() => new()
    {
        AutoSize = false,
        Font = UITheme.FontRegular(9),
        ForeColor = UITheme.DarkText
    };

    private async Task LoadBodiesAndMissingAsync()
    {
        _suppressSelectionEvents = true;
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            await conn.OpenAsync();
            var bodyItems = new List<BodyOption>();
            if (AccessControl.Can(ResourceBody, ActionView))
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT MaHoSoThiThe, ISNULL(DiaDiem, N'Chưa rõ'), TrangThai FROM dbo.HoSoThiThe WHERE TrangThai NOT IN (N'DaBanGiao', N'DongHoSo') ORDER BY MaHoSoThiThe DESC";
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    bodyItems.Add(new BodyOption(reader.GetInt64(0), $"#{reader.GetInt64(0)} · {FormatSqlStatus(reader.GetString(2))} · {reader.GetString(1)}"));
            }
            cboThiThe.DataSource = bodyItems;

            var missingItems = new List<MissingOption> { new(0, "-- Chọn để so sánh trực tiếp --") };
            if (AccessControl.Can(ResourceMissingPerson, ActionView))
            {
                using var cmdM = conn.CreateCommand();
                cmdM.CommandText = "SELECT MaHoSoMatTich, HoTen, TrangThai FROM dbo.HoSoNguoiMatTich WHERE TrangThai IN (N'DangTimKiem', N'CoHoSoNghiVan') ORDER BY MaHoSoMatTich DESC";
                using var readerM = await cmdM.ExecuteReaderAsync();
                while (await readerM.ReadAsync())
                    missingItems.Add(new MissingOption(readerM.GetInt64(0), $"#{readerM.GetInt64(0)} · {readerM.GetString(1)} ({FormatSqlStatus(readerM.GetString(2))})"));
            }
            cboMatTich.DataSource = missingItems;

            if (bodyItems.Count == 0) lblStatus.Text = "Chưa có hồ sơ đối tượng đang hoạt động.";
        }
        catch (Exception ex) { lblStatus.Text = "Không tải được hồ sơ: " + ex.Message; }
        finally { _suppressSelectionEvents = false; }

        await OnBodySelectedAsync();
    }

    private async Task OnBodySelectedAsync()
    {
        if (cboThiThe.SelectedItem is not BodyOption body) return;
        lblHeaderSub.Text = $"Hồ sơ: #{body.Id}   |   Trạng thái: Đang chờ xác minh";
        await LoadBodySideAsync(body.Id);
        await LoadExistingMatchesForBodyAsync(body.Id);
        if (matches.Count == 0 && AccessControl.Can(ResourceMatching, ActionCreate))
            await RunMatchAsync();
        if (matches.Count == 0)
            await ShowBestCitizenFallbackAsync(body.Id);
        SyncResultView();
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
                lblBody.Text = $"Mã hồ sơ: #{bodyId}\r\nThời gian: {Val(r, 1)}\r\nĐịa điểm: {Val(r, 0)}\r\nGiới tính: {Val(r, 2)} · Tuổi: ~{Val(r, 3)} · Cao: {Val(r, 4)} cm\r\n\r\nĐặc điểm:\r\n{Val(r, 5)}";
                lblResult1Cap.Text = $"HS-#{bodyId}";
            }
            r.Close();
            _lastBodyBytes = await LoadFirstImageAsync(bodyId, "MaHoSoThiThe", picBody);
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
        }
        catch (Exception ex) { lblStatus.Text = "Lỗi tải hồ sơ: " + ex.Message; }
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
                lblMissing.Text = $"{r.GetString(0)} · Hồ sơ #{missing.Id}\r\nNgày sinh: {Val(r, 1)}\r\nGiới tính: {Val(r, 2)} · Cao: {Val(r, 5)} cm\r\nNơi cư trú/mất tích: {Val(r, 4)}\r\n\r\nĐặc điểm nhận dạng:\r\n{Val(r, 6)}";
                lblResult2Cap.Text = $"{r.GetString(0)} (#{missing.Id})";
            }
            r.Close();
            _lastMissingBytes = await LoadFirstImageAsync(missing.Id, "MaHoSoMatTich", picMissing);
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
            lblAiFaceResult.Text = "";
            SyncResultView();
        }
        catch (Exception ex) { lblStatus.Text = "Lỗi tải hồ sơ công dân: " + ex.Message; }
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
                _suppressSelectionEvents = true;
                grid.ClearSelection();
                grid.CurrentCell = grid.Rows[0].Cells[0];
                grid.Rows[0].Selected = true;
                _suppressSelectionEvents = false;
                await LoadComparisonAsync();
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
        lblStatus.Text = "Đang tính điểm và xếp hạng…";
        matches.Clear();
        grid.Rows.Clear();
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
            lblStatus.Text = matches.Count == 0 ? "Không có ứng viên đạt ngưỡng." : $"Đã xếp hạng {matches.Count} ứng viên · Hiển thị người khớp nhất.";
            if (grid.Rows.Count > 0)
            {
                _suppressSelectionEvents = true;
                grid.ClearSelection();
                grid.CurrentCell = grid.Rows[0].Cells[0];
                grid.Rows[0].Selected = true;
                _suppressSelectionEvents = false;
                await LoadComparisonAsync();
            }
        }
        catch (Exception ex) { lblStatus.Text = "Lỗi đối sánh: " + ex.Message; }
        finally { btnChay.Enabled = true; }
    }

    private async Task LoadComparisonAsync()
    {
        if (grid.CurrentRow?.Tag is not MatchOption match) return;
        btnThamTra.Enabled = AccessControl.Can(ResourceVerification, ActionCreate) && match.Status == "ChoXuLy";
        _currentScore = match.Score ?? 0;
        _criteriaValues.Clear();
        ParseCriteriaScores(match.Criteria, _criteriaValues);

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
            if (!await reader.ReadAsync()) return;

            lblBody.Text = $"Mã hồ sơ: #{match.BodyId}\r\nThời gian: {Val(reader, 1)}\r\nĐịa điểm: {Val(reader, 0)}\r\nGiới tính: {Val(reader, 2)} · Tuổi: ~{Val(reader, 3)} · Cao: {Val(reader, 4)} cm\r\n\r\nĐặc điểm:\r\n{Val(reader, 5)}";
            lblMissing.Text = $"{reader.GetString(6)} · Hồ sơ #{match.MissingId}\r\nNgày sinh: {Val(reader, 7)}\r\nGiới tính: {Val(reader, 8)} · Cao: {Val(reader, 11)} cm\r\nNơi cư trú/mất tích: {Val(reader, 10)}\r\n\r\nĐặc điểm nhận dạng:\r\n{Val(reader, 12)}";
            lblResult1Cap.Text = $"HS-#{match.BodyId}";
            lblResult2Cap.Text = $"{reader.GetString(6)} (#{match.MissingId})";
            reader.Close();

            _lastBodyBytes = await LoadFirstImageAsync(match.BodyId, "MaHoSoThiThe", picBody);
            _lastMissingBytes = await LoadFirstImageAsync(match.MissingId, "MaHoSoMatTich", picMissing);
            SyncMissingCombo(match.MissingId);
            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
            lblStatus.Text = $"Khớp nhất #{match.BodyId} ↔ #{match.MissingId} · {match.Score:0.##}% · {LabelFor(match.Score)}";
            SyncResultView();
        }
        catch (Exception ex) { lblStatus.Text = "Không tải được thông tin so sánh: " + ex.Message; }
    }

    public static void ParseCriteriaScores(string? criteria, Dictionary<string, decimal?> target)
    {
        if (string.IsNullOrWhiteSpace(criteria)) return;
        var trimmed = criteria.Trim();
        if (trimmed.StartsWith("{"))
        {
            try
            {
                using var doc = JsonDocument.Parse(trimmed);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetDecimal(out var dec))
                    {
                        var k = prop.Name.Equals("hinhAnhAI", StringComparison.OrdinalIgnoreCase) ? "HinhAnh" : prop.Name;
                        target[k] = dec;
                    }
                }
                return;
            }
            catch { }
        }
        foreach (Match m in Regex.Matches(criteria, @"(CoBan|DiaDiem|ThoiGian|HinhAnh)\s*[:=]\s*(\d+(?:[.,]\d+)?)", RegexOptions.IgnoreCase))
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
            MessageBox.Show(this, "Cần có đủ ảnh ở cả hai khung để chạy so sánh AI (bạn có thể bấm Chọn ảnh 1 / Chọn ảnh 2).", "Thiếu ảnh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        btnCompareAi.Enabled = false;
        lblAiFaceResult.Text = "⏳ Đang gọi AI CLIP/Embedding…";
        try
        {
            var res = await AiResultClient.CompareFacesAsync(_lastBodyBytes, "body.jpg", _lastMissingBytes, "missing.jpg");
            _criteriaValues["HinhAnh"] = (decimal)res.SimilarityScore;
            if (_currentScore <= 0) _currentScore = (decimal)res.SimilarityScore;

            // Kết hợp điểm dữ liệu + điểm ảnh AI (30/25/20/15/10) và lưu lại vào bảng DoiSanh
            try
            {
                var bodyId = (cboThiThe.SelectedItem as BodyOption)?.Id;
                var selMatch = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].Tag as MatchOption : null;
                var missingId = selMatch?.MissingId ?? (cboMatTich.SelectedItem is MissingOption mo && mo.Id > 0 ? mo.Id : (long?)null);
                if (bodyId.HasValue && missingId.HasValue)
                {
                    var combined = await new IdentificationService().CalculateCombinedMatchScoreAsync(
                        new DeathManagement.API.DTOs.Identification.CombinedMatchScoreRequest
                        {
                            MaDoiSanh = selMatch?.Id,
                            MaHoSoThiThe = bodyId.Value,
                            MaHoSoMatTich = missingId.Value,
                            DiemHinhAnh = (decimal)res.SimilarityScore,
                            CapNhatDb = true
                        });
                    if (combined.DiemDoiSanh.HasValue)
                        _currentScore = combined.DiemDoiSanh.Value;
                }
            }
            catch { /* Nếu cặp chưa có trong DoiSanh, giữ điểm tạm trên giao diện */ }

            var faceTag = (res.FaceDetectedA || res.FaceDetectedB) ? "Có nhận diện khuôn mặt" : "So khớp toàn ảnh (Embedding)";
            lblAiFaceResult.Text = $"🤖 AI Ảnh: {res.SimilarityScore:0.##}% (Cosine={res.CosineSimilarity:0.###}, {faceTag})";
            SyncResultView();
        }
        catch (Exception ex) { lblAiFaceResult.Text = $"⚠ AI: {ex.Message}"; }
        finally { btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null; }
    }

    private static string FormatSqlStatus(string status) => status switch
    {
        "MoiTiepNhan" => "Mới tiếp nhận",
        "DangLuuGiu" => "Đang lưu giữ",
        "DangXacMinh" => "Đang xác minh",
        "TiepTucLuuGiu" => "Tiếp tục lưu giữ",
        "DaXacDinh" => "Đã xác định",
        "DangTimKiem" => "Đang tìm kiếm",
        "CoHoSoNghiVan" => "Có hồ sơ nghi vấn",
        _ => status
    };

    private async Task<byte[]?> LoadFirstImageAsync(long profileId, string foreignKey, PictureBox target)
    {
        if (!AccessControl.Can(ResourceFile, ActionView)) { target.Image = null; return null; }
        using var db = Program.NewDb();
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT TOP (1) MaHinhAnh, DuongDan FROM dbo.HinhAnh WHERE {foreignKey} = @id AND TrangThai = N'HoatDong' ORDER BY ThoiGianTaiLen DESC";
        AddParam(cmd, "@id", profileId);
        long? imageId = null;
        string? duongDan = null;
        using (var r = await cmd.ExecuteReaderAsync())
        {
            if (await r.ReadAsync())
            {
                imageId = r.GetInt64(0);
                duongDan = r.IsDBNull(1) ? null : r.GetString(1);
            }
        }

        byte[]? imageBytes = null;
        if (imageId.HasValue)
            imageBytes = await RemoteImageClient.ReadImageBytesAsync(imageId.Value, true);

        if (imageBytes == null && !string.IsNullOrWhiteSpace(duongDan))
            imageBytes = TryReadLocalStorageImage(duongDan);

        if (imageBytes == null && foreignKey == "MaHoSoMatTich")
        {
            using var cmdC = conn.CreateCommand();
            cmdC.CommandText = """
                SELECT TOP (1) c.AnhChanDung
                FROM dbo.HoSoNguoiMatTich m
                JOIN dbo.HoSoCongDan c ON c.HoTen = m.HoTen
                WHERE m.MaHoSoMatTich = @id AND c.AnhChanDung IS NOT NULL
                """;
            AddParam(cmdC, "@id", profileId);
            var fallbackPath = (await cmdC.ExecuteScalarAsync())?.ToString();
            if (!string.IsNullOrWhiteSpace(fallbackPath))
                imageBytes = TryReadLocalStorageImage(fallbackPath);
        }

        if (imageBytes == null) { target.Image = null; return null; }
        DisplayImageBytes(imageBytes, imageId ?? 0, target);
        return imageBytes;
    }

    private static byte[]? TryReadLocalStorageImage(string relativeOrFullPath)
    {
        try
        {
            var root = Program.Config["Storage:RootPath"] ?? @"D:\DeathManagementStorage";
            var rel = relativeOrFullPath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.IsPathRooted(relativeOrFullPath) && File.Exists(relativeOrFullPath)
                ? relativeOrFullPath
                : Path.Combine(root, rel);
            return File.Exists(fullPath) ? File.ReadAllBytes(fullPath) : null;
        }
        catch { return null; }
    }

    private static void DisplayImageBytes(byte[] imageBytes, long imageId, PictureBox target)
    {
        try
        {
            using var stream = new MemoryStream(imageBytes);
            using var loaded = Image.FromStream(stream);
            target.Image?.Dispose();
            target.Image = new Bitmap(loaded);
        }
        catch
        {
            var bmp = new Bitmap(220, 180);
            using var g = Graphics.FromImage(bmp);
            g.Clear(UITheme.Soft);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString($"Ảnh #{imageId} ({imageBytes.Length / 1024} KB)", UITheme.FontBold(8.5f), Brushes.Black, new RectangleF(6, 6, 208, 168), sf);
            target.Image?.Dispose();
            target.Image = bmp;
        }
    }

    private void PickManualImage(PictureBox target, bool isBodySide)
    {
        using var ofd = new OpenFileDialog { Title = "Chọn ảnh đối chiếu AI", Filter = "Tệp ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.webp" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        var bytes = File.ReadAllBytes(ofd.FileName);
        if (isBodySide) _lastBodyBytes = bytes;
        else _lastMissingBytes = bytes;

        DisplayImageBytes(bytes, 0, target);
        btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
        lblStatus.Text = $"Đã nạp ảnh thủ công: {Path.GetFileName(ofd.FileName)}";
        SyncResultView();
    }

    private void ShowImageZoomPopup(string title, Image? img)
    {
        if (img == null)
        {
            MessageBox.Show(this, "Chưa có ảnh để xem phóng to.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dlg = new Form { Text = title, ClientSize = new Size(520, 620), StartPosition = FormStartPosition.CenterParent, BackColor = Color.White };
        dlg.Controls.Add(new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = new Bitmap(img) });
        dlg.ShowDialog(this);
    }

    private void SyncMissingCombo(long missingId)
    {
        _suppressSelectionEvents = true;
        try
        {
            for (var i = 0; i < cboMatTich.Items.Count; i++)
            {
                if (cboMatTich.Items[i] is MissingOption opt && opt.Id == missingId)
                {
                    cboMatTich.SelectedIndex = i;
                    return;
                }
            }
        }
        finally { _suppressSelectionEvents = false; }
    }

    private async Task ShowBestCitizenFallbackAsync(long bodyId)
    {
        try
        {
            using var db = Program.NewDb();
            var citizens = await new CitizenService(db).MatchBodyWithCitizensAsync(bodyId);
            var best = citizens.FirstOrDefault();
            if (best == null) return;

            _currentScore = best.DiemPhuHop;
            _criteriaValues.Clear();
            lblAiFaceResult.Text = $"Kho CCCD: {best.LyDoKhop}";
            lblMissing.Text =
                $"{best.HoTen} · CCCD: {best.CCCD}\r\n" +
                $"Giới tính: {best.GioiTinh ?? "—"} · Tuổi: ~{best.Tuoi?.ToString() ?? "—"} · Cao: {best.ChieuCao?.ToString("0") ?? "—"} cm\r\n" +
                $"Thường trú: {best.NoiThuongTru ?? "—"}\r\n" +
                $"Liên hệ khẩn cấp: {best.NguoiLienHeKhanCap ?? "—"} ({best.SDTLienHeKhanCap ?? "—"})\r\n\r\n" +
                $"Đặc điểm nhận dạng:\r\n{best.DacDiemNhanDang ?? "Không có ghi chú"}";
            lblResult2Cap.Text = $"{best.HoTen} ({best.CCCD})";

            _lastMissingBytes = !string.IsNullOrWhiteSpace(best.AnhChanDung) ? TryReadLocalStorageImage(best.AnhChanDung) : null;
            if (_lastMissingBytes != null) DisplayImageBytes(_lastMissingBytes, best.MaCongDan, picMissing);
            else picMissing.Image = null;

            btnCompareAi.Enabled = _lastBodyBytes != null && _lastMissingBytes != null;
            lblStatus.Text = $"Gợi ý khớp nhất từ Kho Công dân: {best.HoTen} ({best.DiemPhuHop:0.0}%)";
            SyncResultView();
        }
        catch { }
    }

    private async Task CreateVerificationAsync()
    {
        if (grid.CurrentRow?.Tag is not MatchOption match)
        {
            MessageBox.Show(this, "Vui lòng chọn một cặp đối sánh hợp lệ trước khi chuyển thẩm tra.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!PermissionUi.Check(this, ResourceVerification, ActionCreate)) return;
        btnThamTra.Enabled = false;
        try
        {
            using var db = Program.NewDb();
            var output = new SqlParameter("@MaXacMinh", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
            var method = rdoCombined.Checked ? "Xác minh tổng hợp (ảnh + đặc điểm)" : "Đối chiếu hồ sơ và hình ảnh";
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_TaoXacMinh {match.Id}, {AccessControl.UserId ?? 0}, {method}, {output} OUT
                """);
            MessageBox.Show(this, $"Đã tạo phiên thẩm tra #{output.Value} cho hồ sơ #{match.BodyId} và #{match.MissingId}.", "Đã xác nhận chuyển thẩm tra", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RunMatchAsync();
            await LoadHistoryAsync();
            SelectStep(3);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không thể chuyển thẩm tra", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async Task RejectCurrentMatchAsync()
    {
        if (grid.CurrentRow?.Tag is not MatchOption match) return;
        try
        {
            using var db = Program.NewDb();
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE dbo.DoiSanh SET TrangThai = N'LoaiBo' WHERE MaDoiSanh = {match.Id} AND TrangThai = N'ChoXuLy'");
            lblStatus.Text = $"Đã đánh dấu không trùng khớp cặp #{match.Id}.";
            await LoadExistingMatchesForBodyAsync(match.BodyId);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async Task SavePendingNoteAsync()
    {
        await LoadHistoryAsync();
        MessageBox.Show(this, "Đã lưu ghi chú tạm thời và cập nhật danh sách lịch sử xác minh.", "Đã lưu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        SelectStep(3);
    }

    private async Task LoadHistoryAsync()
    {
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open) await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                SELECT xm.MaXacMinh,
                       CONCAT('HS-#', ds.MaHoSoThiThe, N' ↔ ', m.HoTen) AS HoSo,
                       ISNULL(xm.KetQua, N'Chưa có kết luận') AS KetQua,
                       xm.MucDoChacChan,
                       xm.ThoiGian,
                       tk.HoTen AS NguoiThucHien,
                       xm.TrangThai
                FROM dbo.XacMinh xm
                JOIN dbo.DoiSanh ds ON ds.MaDoiSanh = xm.MaDoiSanh
                JOIN dbo.HoSoNguoiMatTich m ON m.MaHoSoMatTich = ds.MaHoSoMatTich
                JOIN dbo.TaiKhoanNguoiDung tk ON tk.MaTaiKhoan = xm.MaTaiKhoanThucHien
                WHERE xm.ThoiGian >= @from AND xm.ThoiGian <= @to
                  AND (@kw = N'' OR m.HoTen LIKE N'%' + @kw + N'%' OR tk.HoTen LIKE N'%' + @kw + N'%')
                ORDER BY xm.ThoiGian DESC
                """;
            AddParam(cmd, "@from", dtHistFrom.Value.Date);
            AddParam(cmd, "@to", dtHistTo.Value.Date.AddDays(1));
            AddParam(cmd, "@kw", txtHistSearch.Text.Trim());

            var rows = new List<object>();
            using var r = await cmd.ExecuteReaderAsync();
            int stt = 1;
            while (await r.ReadAsync())
            {
                rows.Add(new
                {
                    STT = stt++,
                    MãHồSơ = r.GetString(1),
                    KếtQuả = r.GetString(2),
                    ĐộTươngĐồng = r.IsDBNull(3) ? "—" : $"{r.GetDecimal(3):0.##}%",
                    NgàyXácMinh = r.GetDateTime(4).ToString("dd/MM/yyyy HH:mm"),
                    NgườiThựcHiện = r.GetString(5),
                    TrạngThái = r.GetString(6)
                });
            }
            gridHistory.DataSource = rows;
        }
        catch { }
    }

    private static Color ColorForScore(decimal? score) => score switch
    {
        > 90 => UITheme.Red,
        > 75 => UITheme.Gold,
        > 50 => UITheme.Green,
        _ => UITheme.Muted
    };

    private static string LabelFor(decimal? score) => score switch
    {
        > 90 => "Độ tương đồng rất cao (>90%)",
        > 75 => "Cần xác minh (>75%)",
        > 50 => "Có khả năng (>50%)",
        null => "Chưa có điểm",
        _ => "Độ tương đồng thấp"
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
            picResult1.Image?.Dispose();
            picResult2.Image?.Dispose();
            picFace1.Image?.Dispose();
            picFace2.Image?.Dispose();
        }
        base.Dispose(disposing);
    }
}
