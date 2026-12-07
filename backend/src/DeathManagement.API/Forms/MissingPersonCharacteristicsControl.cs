using DeathManagement.API.DTOs.MissingPerson;

namespace DeathManagement.API.Forms;

/// <summary>
/// Component WinForms chọn nhanh &amp; chuẩn hóa đặc điểm nhận dạng người mất tích (Task 8.6):
/// Chiều cao ước tính, màu da, màu tóc, tags dấu vết đặc biệt, trang phục/vật dụng và preview chuỗi chuẩn hóa.
/// </summary>
public sealed class MissingPersonCharacteristicsControl : UserControl
{
    private readonly CheckBox chkChieuCao = new() { Text = "Có số đo", AutoSize = true, Margin = new Padding(0, 5, 6, 0) };
    private readonly NumericUpDown numChieuCao = new()
    {
        Minimum = 30,
        Maximum = 300,
        DecimalPlaces = 1,
        Increment = 1,
        Value = 165,
        Width = 85,
        Enabled = false
    };
    private readonly ComboBox cboMauDa = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly ComboBox cboMauToc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };

    private readonly List<CheckBox> _markCheckboxes = new();
    private readonly TextBox txtMoTaDauVet = new() { Dock = DockStyle.Fill, MaxLength = 500, PlaceholderText = "VD: Sẹo dài 3cm ở cẳng tay phải, hình xăm hoa văn ở vai trái..." };
    private readonly TextBox txtTrangPhuc = new() { Dock = DockStyle.Fill, MaxLength = 500, PlaceholderText = "VD: Áo sơ mi trắng, quần jeans xanh, mang balo đen..." };
    private readonly TextBox txtGhiChu = new() { Dock = DockStyle.Fill, MaxLength = 1000, PlaceholderText = "Thông tin nhận dạng bổ sung khác..." };
    private readonly TextBox txtPreview = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = ColorTranslator.FromHtml("#f8fafc"),
        ForeColor = UITheme.Navy,
        Font = UITheme.FontRegular(8.5f)
    };

    private bool _suppressEvents;

    public MissingPersonCharacteristicsControl()
    {
        BackColor = Color.White;
        Font = UITheme.FontRegular(9f);
        MinimumSize = new Size(540, 310);

        InitializeOptions();
        BuildLayout();
        WireEvents();
        UpdatePreview();
    }

    private void InitializeOptions()
    {
        cboMauDa.Items.Add("-- Chưa rõ --");
        foreach (var opt in MissingPersonCharacteristicsHelper.MauDaOptions)
            cboMauDa.Items.Add(opt);
        cboMauDa.SelectedIndex = 0;

        cboMauToc.Items.Add("-- Chưa rõ --");
        foreach (var opt in MissingPersonCharacteristicsHelper.MauTocOptions)
            cboMauToc.Items.Add(opt);
        cboMauToc.SelectedIndex = 0;
    }

    private void BuildLayout()
    {
        var grp = new GroupBox
        {
            Text = "Đặc điểm nhận dạng chuẩn hóa",
            Dock = DockStyle.Fill,
            Font = UITheme.FontBold(9f),
            ForeColor = UITheme.Navy,
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Font = UITheme.FontRegular(9f)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44)); // Chiều cao + Màu da + Màu tóc
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // Tags dấu vết
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Mô tả dấu vết
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Trang phục
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Ghi chú
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Preview

        // Hàng 1: Chiều cao + Màu da + Màu tóc
        var pnlTopFields = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, Margin = new Padding(0, 2, 0, 0) };
        cboMauDa.Width = 160;
        cboMauToc.Width = 160;
        pnlTopFields.Controls.Add(chkChieuCao);
        pnlTopFields.Controls.Add(numChieuCao);
        pnlTopFields.Controls.Add(new Label { Text = "cm", AutoSize = true, Margin = new Padding(2, 6, 12, 0) });
        pnlTopFields.Controls.Add(new Label { Text = "Màu da:", AutoSize = true, Margin = new Padding(4, 6, 4, 0), Font = UITheme.FontBold(8.5f) });
        pnlTopFields.Controls.Add(cboMauDa);
        pnlTopFields.Controls.Add(new Label { Text = "Màu tóc:", AutoSize = true, Margin = new Padding(10, 6, 4, 0), Font = UITheme.FontBold(8.5f) });
        pnlTopFields.Controls.Add(cboMauToc);

        root.Controls.Add(MakeRowLabel("Chiều cao / Da / Tóc:"), 0, 0);
        root.Controls.Add(pnlTopFields, 1, 0);

        // Hàng 2: Checkbox chọn nhanh dấu vết đặc biệt
        var flpMarks = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            BackColor = ColorTranslator.FromHtml("#f8fafc"),
            Padding = new Padding(6, 6, 6, 4)
        };
        foreach (var tag in MissingPersonCharacteristicsHelper.DauVetDacBietOptions)
        {
            var tagFont = UITheme.FontRegular(8.5f);
            var measured = TextRenderer.MeasureText(tag, UITheme.FontBold(8.5f));
            var chk = new CheckBox
            {
                Text = tag,
                Tag = tag,
                Appearance = Appearance.Button,
                AutoSize = false,
                Size = new Size(Math.Max(92, measured.Width + 24), 30),
                TextAlign = ContentAlignment.MiddleCenter,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = UITheme.Navy,
                Font = tagFont,
                Margin = new Padding(3),
                Cursor = Cursors.Hand
            };
            chk.FlatAppearance.BorderColor = UITheme.Line;
            chk.FlatAppearance.CheckedBackColor = ColorTranslator.FromHtml("#dbeafe");
            _markCheckboxes.Add(chk);
            flpMarks.Controls.Add(chk);
        }

        root.Controls.Add(MakeRowLabel("Dấu vết đặc biệt:"), 0, 1);
        root.Controls.Add(flpMarks, 1, 1);

        // Hàng 3..5
        root.Controls.Add(MakeRowLabel("Chi tiết dấu vết:"), 0, 2);
        root.Controls.Add(txtMoTaDauVet, 1, 2);

        root.Controls.Add(MakeRowLabel("Trang phục / Vật dụng:"), 0, 3);
        root.Controls.Add(txtTrangPhuc, 1, 3);

        root.Controls.Add(MakeRowLabel("Ghi chú bổ sung:"), 0, 4);
        root.Controls.Add(txtGhiChu, 1, 4);

        // Hàng 6: Preview
        root.Controls.Add(MakeRowLabel("Chuỗi chuẩn hóa:"), 0, 5);
        root.Controls.Add(txtPreview, 1, 5);

        grp.Controls.Add(root);
        Controls.Add(grp);
    }

    private static Label MakeRowLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleRight,
        Font = UITheme.FontBold(8.5f),
        ForeColor = UITheme.Muted,
        Padding = new Padding(0, 0, 8, 0)
    };

    private void WireEvents()
    {
        chkChieuCao.CheckedChanged += (_, _) =>
        {
            numChieuCao.Enabled = chkChieuCao.Checked;
            UpdatePreview();
        };
        numChieuCao.ValueChanged += (_, _) => UpdatePreview();
        cboMauDa.SelectedIndexChanged += (_, _) => UpdatePreview();
        cboMauToc.SelectedIndexChanged += (_, _) => UpdatePreview();

        foreach (var chk in _markCheckboxes)
        {
            chk.CheckedChanged += (_, _) =>
            {
                chk.Font = chk.Checked ? UITheme.FontBold(8.5f) : UITheme.FontRegular(8.5f);
                UpdatePreview();
            };
        }

        txtMoTaDauVet.TextChanged += (_, _) => UpdatePreview();
        txtTrangPhuc.TextChanged += (_, _) => UpdatePreview();
        txtGhiChu.TextChanged += (_, _) => UpdatePreview();
    }

    public void LoadCharacteristics(decimal? chieuCao, string? rawText, MissingPersonCharacteristicsDto? structured = null)
    {
        _suppressEvents = true;
        try
        {
            var data = structured != null
                ? MissingPersonCharacteristicsHelper.Normalize(structured, chieuCao ?? structured.ChieuCao)
                : MissingPersonCharacteristicsHelper.Parse(chieuCao, rawText);

            if (data.ChieuCao.HasValue && data.ChieuCao.Value >= numChieuCao.Minimum && data.ChieuCao.Value <= numChieuCao.Maximum)
            {
                chkChieuCao.Checked = true;
                numChieuCao.Enabled = true;
                numChieuCao.Value = data.ChieuCao.Value;
            }
            else
            {
                chkChieuCao.Checked = false;
                numChieuCao.Enabled = false;
            }

            SelectComboValue(cboMauDa, data.MauDa);
            SelectComboValue(cboMauToc, data.MauToc);

            var markSet = new HashSet<string>(data.DauVetDacBiet ?? [], StringComparer.OrdinalIgnoreCase);
            foreach (var chk in _markCheckboxes)
            {
                var tag = chk.Tag?.ToString() ?? string.Empty;
                chk.Checked = markSet.Contains(tag);
                chk.Font = chk.Checked ? UITheme.FontBold(8.5f) : UITheme.FontRegular(8.5f);
            }

            txtMoTaDauVet.Text = data.MoTaDauVet ?? string.Empty;
            txtTrangPhuc.Text = data.TrangPhucVatDung ?? string.Empty;
            txtGhiChu.Text = data.GhiChuThem ?? string.Empty;
        }
        finally
        {
            _suppressEvents = false;
            UpdatePreview();
        }
    }

    public MissingPersonCharacteristicsDto GetCharacteristics()
    {
        return MissingPersonCharacteristicsHelper.Normalize(new MissingPersonCharacteristicsDto
        {
            ChieuCao = chkChieuCao.Checked ? numChieuCao.Value : null,
            MauDa = cboMauDa.SelectedIndex > 0 ? cboMauDa.SelectedItem?.ToString() : null,
            MauToc = cboMauToc.SelectedIndex > 0 ? cboMauToc.SelectedItem?.ToString() : null,
            DauVetDacBiet = _markCheckboxes
                .Where(c => c.Checked && c.Tag != null)
                .Select(c => c.Tag!.ToString()!)
                .ToList(),
            MoTaDauVet = txtMoTaDauVet.Text,
            TrangPhucVatDung = txtTrangPhuc.Text,
            GhiChuThem = txtGhiChu.Text
        });
    }

    private static void SelectComboValue(ComboBox combo, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            combo.SelectedIndex = 0;
            return;
        }

        for (int i = 1; i < combo.Items.Count; i++)
        {
            if (string.Equals(combo.Items[i]?.ToString(), value.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                combo.SelectedIndex = i;
                return;
            }
        }

        combo.Items.Add(value.Trim());
        combo.SelectedIndex = combo.Items.Count - 1;
    }

    private void UpdatePreview()
    {
        if (_suppressEvents) return;
        var dto = GetCharacteristics();
        txtPreview.Text = MissingPersonCharacteristicsHelper.FormatText(dto)
            ?? "(Chưa có đặc điểm nhận dạng được chọn/nhập)";
    }
}
