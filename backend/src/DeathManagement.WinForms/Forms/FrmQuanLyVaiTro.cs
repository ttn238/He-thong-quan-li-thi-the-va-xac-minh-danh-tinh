using DeathManagement.API.DTOs.Role;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Ma trận phân quyền theo Vai trò (RBAC) cho Admin.
/// </summary>
public partial class FrmQuanLyVaiTro : Form
{
    private readonly RoleService _roleService = new();
    private List<RoleDto> _roles = [];

    public FrmQuanLyVaiTro()
    {
        InitializeComponent();
        FormUi.Configure(this);
        btnSave.AccessibleDescription = "Cần quyền cập nhật phân quyền để lưu.";
        SetupGrid();
        _cboRoles.DisplayMember = nameof(RoleDto.TenVaiTro);
        _cboRoles.ValueMember = nameof(RoleDto.MaVaiTro);
        _cboRoles.SelectedIndexChanged += (_, _) => HienThiQuyenTheoVaiTro();
        btnClose.Click += (_, _) => Close();
        btnSave.Enabled = AccessControl.Can(ResourcePermission, ActionUpdate);
        btnSave.Click += async (_, _) => await LuuQuyenAsync();
        Load += async (_, _) => await TaiDuLieuAsync();
    }

    private void SetupGrid()
    {
        _grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "ColGrant", HeaderText = "Cấp quyền", FillWeight = 14 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColId", Visible = false });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColRes", HeaderText = "Tài nguyên", ReadOnly = true, FillWeight = 22 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColAct", HeaderText = "Hành động", ReadOnly = true, FillWeight = 26 });
        _grid.Columns.Add(new DataGridViewComboBoxColumn
        {
            Name = "ColScope",
            HeaderText = "Phạm vi",
            DataSource = new[] { "ALL", "OWN", "PARTIAL" },
            FillWeight = 18
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColDesc", HeaderText = "Mô tả", ReadOnly = true, FillWeight = 30 });
    }

    private async Task TaiDuLieuAsync()
    {
        try
        {
            _roles = await _roleService.GetRolesWithStatsAsync();
            var grouped = await _roleService.GetAllPermissionsGroupedAsync();
            _grid.Rows.Clear();
            foreach (var g in grouped)
            {
                foreach (var p in g.Permissions)
                    _grid.Rows.Add(false, p.MaQuyen, g.Resource, p.TenQuyen, "ALL", p.MoTa ?? string.Empty);
            }
            _cboRoles.DataSource = _roles;
            HienThiQuyenTheoVaiTro();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không tải được danh sách quyền: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HienThiQuyenTheoVaiTro()
    {
        if (_cboRoles.SelectedItem is not RoleDto role) return;
        _lblInfo.Text = $"Mã: {role.MaCode} • {role.UserCount} tài khoản đang dùng";
        var map = role.Permissions.ToDictionary(x => x.MaQuyen, x => x.PhamVi);
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.Cells["ColId"].Value is not int id) continue;
            if (map.TryGetValue(id, out var scope))
            {
                row.Cells["ColGrant"].Value = true;
                row.Cells["ColScope"].Value = scope is "OWN" or "PARTIAL" ? scope : "ALL";
            }
            else
            {
                row.Cells["ColGrant"].Value = false;
                row.Cells["ColScope"].Value = "ALL";
            }
        }
    }

    private async Task LuuQuyenAsync()
    {
        if (_cboRoles.SelectedItem is not RoleDto role) return;
        var items = new List<RolePermissionItemRequest>();
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.Cells["ColGrant"].Value is true && row.Cells["ColId"].Value is int id)
            {
                var scope = row.Cells["ColScope"].Value?.ToString() ?? "ALL";
                items.Add(new RolePermissionItemRequest { MaQuyen = id, PhamVi = scope });
            }
        }

        try
        {
            var curId = Session.TaiKhoan?.MaTaiKhoan ?? 0;
            await _roleService.UpdateRolePermissionsAsync(curId, role.MaVaiTro, new UpdateRolePermissionsRequest { Permissions = items });
            MessageBox.Show($"Đã cập nhật quyền cho vai trò '{role.TenVaiTro}'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await TaiDuLieuAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không lưu được quyền: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
