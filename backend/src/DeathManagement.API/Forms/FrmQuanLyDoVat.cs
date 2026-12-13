using DeathManagement.API.DTOs.Object;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Quản lý đồ vật cá nhân / di vật kèm theo hồ sơ thi thể (Task 6.7).
/// </summary>
public class FrmQuanLyDoVat : Form
{
    private readonly IObjectService _service;
    private readonly long? _fixedBodyId;
    private readonly System.Windows.Forms.Timer _searchTimer = new() { Interval = 300 };
    private bool _loading;

    private readonly ImeSearchTextBox txtKeyword = new()
    {
        Width = 240,
        PlaceholderText = "Tìm tên đồ vật, mô tả, mã hồ sơ...",
        Font = UITheme.FontRegular(9.5f)
    };
    private readonly ComboBox cboLoai = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 190,
        Font = UITheme.FontRegular(9.5f)
    };
    private readonly NumericUpDown nudMaHoSo = new()
    {
        Minimum = 0,
        Maximum = 999999999,
        Width = 110,
        Font = UITheme.FontRegular(9.5f)
    };
    private readonly DataGridView dgv = new()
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
    private readonly Label lblStatus = new()
    {
        AutoSize = true,
        Font = UITheme.FontBold(9f),
        ForeColor = UITheme.Navy,
        Padding = new Padding(14, 10, 0, 0)
    };
    private readonly Button btnThem = MakeButton("+ Thêm đồ vật", UITheme.Blue, Color.White, 140);
    private readonly Button btnSua = MakeButton("Chỉnh sửa", UITheme.Navy, Color.White, 115);
    private readonly Button btnXoa = MakeButton("Xóa", UITheme.Red, Color.White, 85);
    private readonly Button btnMoHoSo = MakeButton("Xem hồ sơ thi thể", UITheme.Soft, UITheme.Navy, 155);

    private sealed record CategoryOption(int Id, string Name)
    {
        public override string ToString() => Name;
    }

    public FrmQuanLyDoVat(long? maHoSoThiThe = null, IObjectService? service = null)
    {
        AccessControl.Require(ResourceObject, ActionView);
        _fixedBodyId = maHoSoThiThe;
        _service = service ?? new ObjectService();

        Text = _fixedBodyId.HasValue
            ? $"Đồ vật cá nhân — Hồ sơ thi thể #{_fixedBodyId}"
            : "Quản lý Đồ vật cá nhân & Di vật";
        Size = new Size(1120, 660);
        MinimumSize = new Size(880, 500);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUI();
        Load += async (_, _) => await InitializeAsync();
    }

    private void BuildUI()
    {
        var pnlTop = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 56,
            Padding = new Padding(12, 11, 12, 8),
            BackColor = UITheme.PaperCard,
            WrapContents = false
        };
        pnlTop.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawLine(pen, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
        };

        var lblKw = new Label { Text = "Từ khóa:", AutoSize = true, Font = UITheme.FontBold(9f), Margin = new Padding(0, 6, 4, 0) };
        txtKeyword.Margin = new Padding(0, 2, 12, 0);
        var lblLoai = new Label { Text = "Loại:", AutoSize = true, Font = UITheme.FontBold(9f), Margin = new Padding(0, 6, 4, 0) };
        cboLoai.Margin = new Padding(0, 2, 12, 0);
        var lblHs = new Label { Text = "Mã HS (0=Tất cả):", AutoSize = true, Font = UITheme.FontBold(9f), Margin = new Padding(0, 6, 4, 0) };
        nudMaHoSo.Margin = new Padding(0, 2, 12, 0);
        if (_fixedBodyId.HasValue)
        {
            nudMaHoSo.Value = _fixedBodyId.Value;
            nudMaHoSo.Enabled = false;
        }

        var btnTim = MakeButton("Tìm kiếm", UITheme.Navy, Color.White, 95);
        btnTim.Margin = new Padding(0, 0, 8, 0);
        btnTim.Click += async (_, _) => await LoadDataAsync();

        btnThem.Visible = AccessControl.Can(ResourceObject, ActionCreate);
        btnThem.Click += async (_, _) =>
        {
            if (!PermissionUi.Check(this, ResourceObject, ActionCreate)) return;
            if (await ShowAddEditDialogAsync(this, _service, _fixedBodyId, null))
                await LoadDataAsync();
        };

        pnlTop.Controls.AddRange(new Control[] { lblKw, txtKeyword, lblLoai, cboLoai, lblHs, nudMaHoSo, btnTim, btnThem });

        var pnlGridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12), BackColor = UITheme.Bg };
        var pnlBorder = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        pnlBorder.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlBorder.Width - 1, pnlBorder.Height - 1);
        };

        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        dgv.ColumnHeadersHeight = 36;
        dgv.RowTemplate.Height = 32;
        dgv.Columns.AddRange(
        [
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ObjectItemDto.MaDoVat), HeaderText = "Mã ĐV", FillWeight = 10 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ObjectItemDto.MaHoSoThiThe), HeaderText = "Mã HS Thi thể", FillWeight = 14 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ObjectItemDto.Ten), HeaderText = "Tên đồ vật", FillWeight = 24 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ObjectItemDto.TenLoaiDoVat), HeaderText = "Loại đồ vật", FillWeight = 18 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ObjectItemDto.TinhTrang), HeaderText = "Tình trạng", FillWeight = 14 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ObjectItemDto.MoTa), HeaderText = "Mô tả chi tiết", FillWeight = 30 }
        ]);
        dgv.DoubleClick += async (_, _) => await EditSelectedAsync();
        pnlBorder.Controls.Add(dgv);
        pnlGridHost.Controls.Add(pnlBorder);

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 52, BackColor = UITheme.PaperCard };
        pnlBottom.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawLine(pen, 0, 0, pnlBottom.Width, 0);
        };
        lblStatus.Dock = DockStyle.Left;

        var flpActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 9, 12, 0),
            BackColor = Color.Transparent
        };

        btnMoHoSo.Visible = !_fixedBodyId.HasValue && AccessControl.Can(ResourceBody, ActionView);
        btnMoHoSo.Margin = new Padding(0, 0, 8, 0);
        btnMoHoSo.FlatAppearance.BorderColor = UITheme.Line;
        btnMoHoSo.Click += (_, _) =>
        {
            if (GetSelected() is not { } item) return;
            using var f = new FrmChiTietThiThe(item.MaHoSoThiThe);
            f.ShowDialog(this);
        };

        btnSua.Visible = AccessControl.Can(ResourceObject, ActionUpdate);
        btnSua.Margin = new Padding(0, 0, 8, 0);
        btnSua.Click += async (_, _) => await EditSelectedAsync();

        btnXoa.Visible = AccessControl.Can(ResourceObject, ActionDelete) || AccessControl.Can(ResourceObject, ActionUpdate);
        btnXoa.Click += async (_, _) => await DeleteSelectedAsync();

        flpActions.Controls.AddRange(new Control[] { btnMoHoSo, btnSua, btnXoa });
        pnlBottom.Controls.AddRange(new Control[] { lblStatus, flpActions });

        Controls.Add(pnlGridHost);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);

        _searchTimer.Tick += async (_, _) =>
        {
            _searchTimer.Stop();
            await LoadDataAsync();
        };
        txtKeyword.TextChanged += (_, _) => { _searchTimer.Stop(); _searchTimer.Start(); };
        cboLoai.SelectedIndexChanged += async (_, _) => { if (!_loading) await LoadDataAsync(); };
        nudMaHoSo.ValueChanged += async (_, _) => { if (!_loading) await LoadDataAsync(); };
    }

    private async Task InitializeAsync()
    {
        _loading = true;
        try
        {
            var cats = await _service.GetCategoriesAsync();
            var list = new List<CategoryOption> { new(0, "-- Tất cả loại --") };
            list.AddRange(cats.Select(c => new CategoryOption(c.MaLoaiDoVat, c.TenLoai)));
            cboLoai.DataSource = list;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không tải được danh mục loại đồ vật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _loading = false;
        }
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (_loading) return;
        _loading = true;
        try
        {
            var filter = new ObjectFilterRequest
            {
                Keyword = txtKeyword.Text.Trim(),
                MaLoaiDoVat = cboLoai.SelectedItem is CategoryOption opt && opt.Id > 0 ? opt.Id : null,
                MaHoSoThiThe = nudMaHoSo.Value > 0 ? (long)nudMaHoSo.Value : null
            };
            var items = await _service.GetListAsync(filter);
            dgv.DataSource = items;
            lblStatus.Text = $"Tổng số: {items.Count} đồ vật cá nhân";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Lỗi tải dữ liệu: " + ex.Message;
        }
        finally
        {
            _loading = false;
        }
    }

    private ObjectItemDto? GetSelected()
    {
        if (dgv.CurrentRow?.DataBoundItem is ObjectItemDto dto) return dto;
        MessageBox.Show(this, "Vui lòng chọn một đồ vật trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    private async Task EditSelectedAsync()
    {
        if (!AccessControl.Can(ResourceObject, ActionUpdate)) return;
        if (GetSelected() is not { } item) return;
        if (await ShowAddEditDialogAsync(this, _service, item.MaHoSoThiThe, item))
            await LoadDataAsync();
    }

    private async Task DeleteSelectedAsync()
    {
        if (GetSelected() is not { } item) return;
        if (MessageBox.Show(this, $"Xóa đồ vật \"{item.Ten}\" (#{item.MaDoVat})?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            await _service.DeleteAsync(item.MaDoVat);
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static async Task<bool> ShowAddEditDialogAsync(
        IWin32Window owner, IObjectService service, long? fixedBodyId, ObjectItemDto? existing)
    {
        var cats = await service.GetCategoriesAsync();
        if (cats.Count == 0)
        {
            MessageBox.Show(owner, "Chưa có danh mục loại đồ vật trong CSDL.", "Thiếu danh mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        var isEdit = existing != null;
        using var dlg = new Form
        {
            Text = isEdit ? $"Chỉnh sửa đồ vật #{existing!.MaDoVat}" : "Thêm đồ vật cá nhân",
            ClientSize = new Size(460, 340),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = UITheme.PaperCard,
            Font = UITheme.FontRegular(9.5f)
        };

        var nudBody = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 999999999,
            Value = existing?.MaHoSoThiThe ?? fixedBodyId ?? 1,
            Enabled = !isEdit && !fixedBodyId.HasValue,
            Location = new Point(145, 20),
            Width = 280
        };
        var txtTen = new TextBox { Text = existing?.Ten ?? "", MaxLength = 150, Location = new Point(145, 58), Width = 280 };
        var cboCat = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(145, 96),
            Width = 280,
            DataSource = cats.Select(c => new CategoryOption(c.MaLoaiDoVat, c.TenLoai)).ToList()
        };
        if (existing != null)
        {
            for (int i = 0; i < cboCat.Items.Count; i++)
                if (cboCat.Items[i] is CategoryOption o && o.Id == existing.MaLoaiDoVat) { cboCat.SelectedIndex = i; break; }
        }
        var txtTinhTrang = new TextBox
        {
            Text = existing?.TinhTrang ?? "",
            MaxLength = 100,
            PlaceholderText = "Vd: Nguyên vẹn, Hư hỏng nhẹ, Bị cháy...",
            Location = new Point(145, 134),
            Width = 280
        };
        var txtMoTa = new TextBox
        {
            Text = existing?.MoTa ?? "",
            Multiline = true,
            MaxLength = 500,
            ScrollBars = ScrollBars.Vertical,
            Location = new Point(145, 172),
            Size = new Size(280, 90)
        };

        var btnLuu = MakeButton(isEdit ? "Lưu thay đổi" : "Thêm mới", UITheme.Blue, Color.White, 130);
        btnLuu.Location = new Point(145, 282);
        var btnHuy = MakeButton("Hủy", UITheme.Soft, UITheme.Navy, 85);
        btnHuy.FlatAppearance.BorderColor = UITheme.Line;
        btnHuy.Location = new Point(285, 282);

        var saved = false;
        btnHuy.Click += (_, _) => dlg.Close();
        btnLuu.Click += async (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show(dlg, "Vui lòng nhập tên đồ vật.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus();
                return;
            }
            var catId = (cboCat.SelectedItem as CategoryOption)?.Id ?? 0;
            try
            {
                btnLuu.Enabled = false;
                if (isEdit)
                {
                    await service.UpdateAsync(existing!.MaDoVat, new UpdateObjectItemRequest
                    {
                        Ten = txtTen.Text.Trim(),
                        MaLoaiDoVat = catId,
                        TinhTrang = txtTinhTrang.Text.Trim(),
                        MoTa = txtMoTa.Text.Trim()
                    });
                }
                else
                {
                    await service.CreateAsync(new CreateObjectItemRequest
                    {
                        MaHoSoThiThe = (long)nudBody.Value,
                        Ten = txtTen.Text.Trim(),
                        MaLoaiDoVat = catId,
                        TinhTrang = txtTinhTrang.Text.Trim(),
                        MoTa = txtMoTa.Text.Trim()
                    });
                }
                saved = true;
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!btnLuu.IsDisposed) btnLuu.Enabled = true;
            }
        };

        dlg.Controls.AddRange(new Control[]
        {
            new Label { Text = "Mã HS thi thể *:", Location = new Point(20, 23), AutoSize = true, Font = UITheme.FontBold(9f) }, nudBody,
            new Label { Text = "Tên đồ vật *:", Location = new Point(20, 61), AutoSize = true, Font = UITheme.FontBold(9f) }, txtTen,
            new Label { Text = "Loại đồ vật *:", Location = new Point(20, 99), AutoSize = true, Font = UITheme.FontBold(9f) }, cboCat,
            new Label { Text = "Tình trạng:", Location = new Point(20, 137), AutoSize = true, Font = UITheme.FontBold(9f) }, txtTinhTrang,
            new Label { Text = "Mô tả chi tiết:", Location = new Point(20, 175), AutoSize = true, Font = UITheme.FontBold(9f) }, txtMoTa,
            btnLuu, btnHuy
        });
        dlg.ShowDialog(owner);
        return saved;
    }

    private static Button MakeButton(string text, Color back, Color fore, int width)
    {
        var b = new Button
        {
            Text = text,
            Size = new Size(width, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = fore,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = back == UITheme.Soft ? 1 : 0;
        return b;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _searchTimer.Dispose();
        base.Dispose(disposing);
    }
}

