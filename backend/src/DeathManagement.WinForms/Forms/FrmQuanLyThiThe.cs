using DeathManagement.API.DTOs.Body;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Security;
using DeathManagement.API.Services;

namespace DeathManagement.API.Forms;

public partial class FrmQuanLyThiThe : Form
{
    private int page = 1;
    private int total;
    private bool loading;
    private BodyFilterRequest active = new();

    private sealed record FilterOption(string? Code, string Label)
    {
        public override string ToString() => Label;
    }

    public FrmQuanLyThiThe()
    {
        InitializeComponent();
        FormUi.Configure(this);
        detailBtn.AccessibleDescription = "Cần có hồ sơ trong danh sách.";
        assignStorageBtn.AccessibleDescription = "Cần hồ sơ và quyền cập nhật vị trí lưu trữ.";
        previous.AccessibleDescription = "Bạn đang ở trang đầu hoặc đang tải dữ liệu.";
        next.AccessibleDescription = "Không còn trang tiếp theo hoặc đang tải dữ liệu.";

        // Bộ lọc trạng thái hiển thị nhãn tiếng Việt thống nhất
        status.Items.Add(new FilterOption(null, "-- Tất cả trạng thái --"));
        foreach (var s in Body.ValidStatuses)
            status.Items.Add(new FilterOption(s, $"{Body.GetStatusLabel(s)} ({s})"));

        gender.Items.AddRange(
        [
            new FilterOption(null, "-- Tất cả giới tính --"),
            new FilterOption("Nam", "Nam"),
            new FilterOption("Nu", "Nữ"),
            new FilterOption("Khac", "Khác"),
            new FilterOption("KhongXacDinh", "Không xác định")
        ]);
        status.SelectedIndex = gender.SelectedIndex = 0;

        create.Visible = AccessControl.Can(AuthorizationPolicies.ResourceBody, AuthorizationPolicies.ActionCreate);
        create.Click += async (_, _) =>
        {
            if (!PermissionUi.Check(this, AuthorizationPolicies.ResourceBody, AuthorizationPolicies.ActionCreate)) return;
            using var f = new FrmLapHoSoThiThe();
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                page = 1;
                await LoadPageAsync();
            }
        };

        detailBtn.Click += async (_, _) => await OpenSelectedDetailAsync();
        assignStorageBtn.Visible = AccessControl.Can(AuthorizationPolicies.ResourceStorage, AuthorizationPolicies.ActionUpdate);
        assignStorageBtn.Click += async (_, _) => await OpenAssignStorageForSelectedAsync();

        // Cấu hình bảng hiển thị
        grid.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.RowTemplate.Height = 32;

        AddColumn(nameof(BodyDto.MaHoSoThiThe), "Mã hồ sơ", 55);
        AddColumn(nameof(BodyDto.ThoiGianPhatHien), "Thời gian phát hiện", 95);
        grid.Columns[nameof(BodyDto.ThoiGianPhatHien)]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        AddColumn(nameof(BodyDto.NhanTrangThai), "Trạng thái", 95);
        AddColumn(nameof(BodyDto.NhanGioiTinh), "Giới tính", 68);
        AddColumn(nameof(BodyDto.TuoiUocLuong), "Tuổi ước tính", 78);
        AddColumn(nameof(BodyDto.ViTriLuuTruHienThi), "Vị trí lưu trữ", 95);

        var restricted = AccessControl.RoleCode == AuthorizationPolicies.RoleMorgue
                         || AccessControl.ScopeOf("BODY", "VIEW") == AuthorizationPolicies.ScopePartial;
        if (restricted)
        {
            keyword.PlaceholderText = "Tìm mã hồ sơ";
            AddColumn(nameof(BodyDto.Khu), "Khu", 60);
        }
        else
        {
            AddColumn(nameof(BodyDto.DiaDiem), "Địa điểm phát hiện", 140);
            AddColumn(nameof(BodyDto.DacDiemCoThe), "Đặc điểm nhận dạng", 150);
        }

        // Hiển thị nhãn màu trạng thái nhất quán theo quy chuẩn trong Entity Body
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].Name == nameof(BodyDto.NhanTrangThai) &&
                grid.Rows[e.RowIndex].DataBoundItem is BodyDto body)
            {
                var bg = ColorTranslator.FromHtml(body.MauTrangThai);
                var fg = ColorTranslator.FromHtml(body.MauChuTrangThai);
                e.CellStyle!.BackColor = bg;
                e.CellStyle.ForeColor = fg;
                e.CellStyle.SelectionBackColor = bg;
                e.CellStyle.SelectionForeColor = fg;
                e.CellStyle.Font = UITheme.FontBold(9f);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        };

        grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0)
                await OpenSelectedDetailAsync();
        };

        search.Click += async (_, _) =>
        {
            active = new BodyFilterRequest
            {
                TuKhoa = keyword.Text.Trim(),
                TrangThai = (status.SelectedItem as FilterOption)?.Code,
                GioiTinh = (gender.SelectedItem as FilterOption)?.Code,
                TuNgay = from.Checked ? from.Value.Date : null,
                DenNgay = to.Checked ? to.Value.Date.AddDays(1).AddTicks(-1) : null
            };
            page = 1;
            await LoadPageAsync();
        };
        previous.Click += async (_, _) => { page--; await LoadPageAsync(); };
        next.Click += async (_, _) => { page++; await LoadPageAsync(); };
        Shown += async (_, _) =>
        {
            // Dashboard nhúng form này nên cửa sổ nhận Activated là Dashboard.
            var host = TopLevelControl as Form ?? this;
            host.Activated += RefreshOnReturn;
            Disposed += (_, _) => host.Activated -= RefreshOnReturn;
            await LoadPageAsync();
        };
        AcceptButton = search;
    }

    private void AddColumn(string property, string title, float fillWeight = 100) => grid.Columns.Add(
        new DataGridViewTextBoxColumn
        {
            Name = property,
            DataPropertyName = property,
            HeaderText = title,
            FillWeight = fillWeight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

    private async Task OpenSelectedDetailAsync()
    {
        if (grid.CurrentRow?.DataBoundItem is not BodyDto selected)
        {
            MessageBox.Show(this, "Vui lòng chọn một hồ sơ thi thể trong danh sách để xem chi tiết hoặc chuyển trạng thái.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!PermissionUi.Check(this, AuthorizationPolicies.ResourceBody, AuthorizationPolicies.ActionView))
            return;

        using var dlg = new FrmChiTietThiThe(selected.MaHoSoThiThe);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            await LoadPageAsync();
        }
    }

    private async Task OpenAssignStorageForSelectedAsync()
    {
        if (grid.CurrentRow?.DataBoundItem is not BodyDto selected)
        {
            MessageBox.Show(this, "Vui lòng chọn một hồ sơ thi thể trong danh sách để phân vị trí lưu trữ.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!PermissionUi.Check(this, AuthorizationPolicies.ResourceStorage, AuthorizationPolicies.ActionUpdate))
            return;

        if (selected.TrangThai is Body.StatusDaBanGiao or Body.StatusDongHoSo)
        {
            MessageBox.Show(
                this,
                $"Hồ sơ #{selected.MaHoSoThiThe} đang ở trạng thái '{selected.NhanTrangThai}', không thể phân vị trí lưu trữ.",
                "Không thể phân vị trí",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var currentSlot = selected.MaViTri.HasValue ? selected.ViTriLuuTruHienThi : null;
        using var dlg = new FrmPhanViTriThiThe(selected.MaHoSoThiThe, selected.TrangThai, currentSlot);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            await LoadPageAsync();
        }
    }

    private async void RefreshOnReturn(object? sender, EventArgs e)
    {
        if (!Visible || IsDisposed || loading) return;
        var id = (grid.CurrentRow?.DataBoundItem as BodyDto)?.MaHoSoThiThe;
        await LoadPageAsync();
        if (IsDisposed || id is null) return;
        foreach (DataGridViewRow row in grid.Rows)
        {
            if ((row.DataBoundItem as BodyDto)?.MaHoSoThiThe != id) continue;
            grid.CurrentCell = row.Cells[grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible)!.Index];
            break;
        }
    }

    private async Task LoadPageAsync()
    {
        if (loading) return;
        loading = true;
        search.Enabled = previous.Enabled = next.Enabled = detailBtn.Enabled = assignStorageBtn.Enabled = false;
        message.Text = "Đang tải hồ sơ…";
        try
        {
            using var db = Program.NewDb();
            active.Trang = page;
            var result = await new BodyService(new BodyRepository(db)).LayDanhSachAsync(active);
            if (IsDisposed) return;
            total = result.Total;
            grid.DataSource = result.Items;
            message.Text = total == 0
                ? "Không có hồ sơ phù hợp."
                : $"Trang {page} / {Math.Max(1, (total + 19) / 20)} · Tổng {total} hồ sơ (Nhấp đúp vào dòng hoặc bấm [Chi tiết & Trạng thái] để xem/chuyển trạng thái)";
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            grid.DataSource = null;
            total = 0;
            message.Text = ex is ForbiddenException or UnauthenticatedException or ArgumentException
                ? ex.Message : "Không tải được dữ liệu. Kiểm tra kết nối và thử lại.";
        }
        finally
        {
            loading = false;
            if (!IsDisposed)
            {
                search.Enabled = true;
                detailBtn.Enabled = total > 0;
                assignStorageBtn.Enabled = total > 0 && AccessControl.Can(AuthorizationPolicies.ResourceStorage, AuthorizationPolicies.ActionUpdate);
                previous.Enabled = page > 1;
                next.Enabled = (long)page * 20 < total;
            }
        }
    }
}
