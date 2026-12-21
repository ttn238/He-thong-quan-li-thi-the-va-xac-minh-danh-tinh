using System.Data;
using DeathManagement.API.Common;
using DeathManagement.API.Data;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

public partial class FrmQuanLyNguoiDung : Form
{
    public FrmQuanLyNguoiDung()
    {
        AccessControl.Require(ResourceAccount, ActionView);   // chặn từ gốc nếu thiếu quyền
        InitializeComponent();
        FormUi.Configure(this);
        btnSua.AccessibleDescription = "Cần quyền cập nhật tài khoản.";
        btnKhoa.AccessibleDescription = "Cần quyền cập nhật tài khoản.";
        btnXacNhanGanRole.AccessibleDescription = "Cần quyền quản lý phân quyền.";

        BuildUI();
        Load += (_, _) => LoadFiltersAndData();
    }

    private void BuildUI()
    {
        pnlHeader.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Gold, 2);
            e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
        };

        pnlFilter.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawLine(pen, 0, 0, pnlFilter.Width, 0);
            e.Graphics.DrawLine(pen, 0, pnlFilter.Height - 1, pnlFilter.Width, pnlFilter.Height - 1);
        };

        txtTimKiem.TextChanged += (s, e) => LoadUsers();
        cboLocVaiTro.SelectedIndexChanged += (s, e) => LoadUsers();
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "HoatDong", "KhoaTam", "Khoa" });
        cboLocTrangThai.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndexChanged += (s, e) => LoadUsers();

        btnThem.Click += (s, e) =>
        {
            if (!PermissionUi.Check(this, ResourceAccount, ActionCreate)) return;
            using var f = new FrmThemSuaNguoiDung();
            if (f.ShowDialog() == DialogResult.OK) LoadUsers();
        };

        btnLamMoi.Click += (s, e) =>
        {
            txtTimKiem.Clear();
            cboLocVaiTro.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            LoadUsers();
        };

        pnlGridBorder.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlGridBorder.Width - 1, pnlGridBorder.Height - 1);
        };

        SetupDataGrid();

        pnlBottom.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawLine(pen, 0, 0, pnlBottom.Width, 0);
        };

        btnSua.Click += (s, e) => SuaNguoiDungDuocChon();
        btnKhoa.Click += async (s, e) => await KhoaMoKhoaNguoiDung();
        btnXacNhanGanRole.Click += async (s, e) => await XuLyGanVaiTro();
        btnDong.Click += (s, e) => Close();

        btnPhanQuyen.Visible = AccessControl.Can(ResourcePermission, ActionView);
        btnPhanQuyen.Click += (_, _) => { using var f = new FrmQuanLyVaiTro(); f.ShowDialog(this); };

        btnNhatKy.Visible = AccessControl.Can(ResourceAudit, ActionView);
        btnNhatKy.Click += (_, _) => { using var f = new FrmNhatKyHeThong(); f.ShowDialog(this); };

        // Ẩn/vô hiệu hóa theo quyền (gợi ý giao diện; interceptor ở DB vẫn chặn nếu bị lách)
        btnThem.Visible = AccessControl.Can(ResourceAccount, ActionCreate);
        btnSua.Enabled = btnKhoa.Enabled = AccessControl.Can(ResourceAccount, ActionUpdate);
        cboGanVaiTro.Enabled = btnXacNhanGanRole.Enabled = AccessControl.Can(ResourcePermission, ActionUpdate);
    }

    private void SetupDataGrid()
    {
        dgvUsers.EnableHeadersVisualStyles = false;
        dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvUsers.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9);
        dgvUsers.ColumnHeadersHeight = 38;
        dgvUsers.RowTemplate.Height = 34;
        dgvUsers.DefaultCellStyle.Font = UITheme.FontRegular(9);
        dgvUsers.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#d0e1fd");
        dgvUsers.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
        dgvUsers.GridColor = UITheme.Line;

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaTaiKhoan", HeaderText = "Mã TK", FillWeight = 40 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenDangNhap", HeaderText = "Tên đăng nhập", FillWeight = 75 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoTen", HeaderText = "Họ và tên", FillWeight = 110 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "VaiTro", HeaderText = "Vai trò", FillWeight = 100 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi", HeaderText = "Đơn vị công tác", FillWeight = 110 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoDienThoai", HeaderText = "Số ĐT", FillWeight = 65 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "CCCD", HeaderText = "Số CCCD", FillWeight = 70 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 60 });

        dgvUsers.CellFormatting += (s, e) =>
        {
            if (dgvUsers.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                var val = e.Value.ToString();
                if (val == "HoatDong")
                {
                    e.CellStyle!.ForeColor = UITheme.Green;
                    e.CellStyle.Font = UITheme.FontBold(8.5f);
                }
                else
                {
                    e.CellStyle!.ForeColor = UITheme.Red;
                    e.CellStyle.Font = UITheme.FontBold(8.5f);
                }
            }
        };

        dgvUsers.SelectionChanged += (s, e) => CapNhatNutChucNang();
    }

    private void LoadFiltersAndData()
    {
        try
        {
            AccessControl.Require(ResourceAccount, ActionView);
            using var db = Program.NewDb();
            var roles = db.Roles.AsNoTracking().ToList();

            // Filter vai trò
            var filterRoles = new List<Role> { new() { MaVaiTro = 0, TenVaiTro = "-- Tất cả vai trò --" } };
            filterRoles.AddRange(roles);
            cboLocVaiTro.DataSource = filterRoles;
            cboLocVaiTro.DisplayMember = "TenVaiTro";
            cboLocVaiTro.ValueMember = "MaVaiTro";

            // Quick Role combobox
            cboGanVaiTro.DataSource = roles;
            cboGanVaiTro.DisplayMember = "TenVaiTro";
            cboGanVaiTro.ValueMember = "MaVaiTro";

            LoadUsers();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadUsers()
    {
        try
        {
            using var db = Program.NewDb();
            var query = db.Users.AsNoTracking().Include(x => x.Role).AsQueryable();

            // Lọc theo từ khóa
            var kw = txtTimKiem.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(x => x.TenDangNhap.ToLower().Contains(kw) ||
                                         x.HoTen.ToLower().Contains(kw) ||
                                         (x.Email != null && x.Email.ToLower().Contains(kw)) ||
                                         (x.CCCD != null && x.CCCD.Contains(kw)) ||
                                         (x.SoDienThoai != null && x.SoDienThoai.Contains(kw)));
            }

            // Lọc theo vai trò
            if (cboLocVaiTro.SelectedValue is int roleId && roleId > 0)
            {
                query = query.Where(x => x.MaVaiTro == roleId);
            }

            // Lọc theo trạng thái
            var tt = cboLocTrangThai.SelectedItem?.ToString();
            if (tt != null && tt != "Tất cả")
            {
                query = query.Where(x => x.TrangThai == tt);
            }

            var list = query.OrderBy(x => x.MaTaiKhoan).ToList();

            dgvUsers.Rows.Clear();
            foreach (var u in list)
            {
                dgvUsers.Rows.Add(
                    u.MaTaiKhoan,
                    u.TenDangNhap,
                    u.HoTen,
                    u.Role?.TenVaiTro ?? "Chưa phân vai trò",
                    u.DonVi ?? "-",
                    u.SoDienThoai ?? "-",
                    u.CCCD ?? "-",
                    u.TrangThai
                );
            }

            lblTongSo.Text = $"Tổng số tài khoản: {list.Count}";
            CapNhatNutChucNang();
        }
        catch (Exception ex)
        {
            lblTongSo.Text = "Lỗi tải dữ liệu: " + ex.Message;
        }
    }

    private User? GetSelectedUser()
    {
        if (dgvUsers.SelectedRows.Count == 0) return null;
        var row = dgvUsers.SelectedRows[0];
        if (row.Cells["MaTaiKhoan"].Value is long id)
        {
            using var db = Program.NewDb();
            return db.Users.Include(x => x.Role).FirstOrDefault(x => x.MaTaiKhoan == id);
        }
        return null;
    }

    private void CapNhatNutChucNang()
    {
        var u = GetSelectedUser();
        if (u != null && u.Role != null)
        {
            cboGanVaiTro.SelectedValue = u.MaVaiTro;
        }
    }

    private void SuaNguoiDungDuocChon()
    {
        var u = GetSelectedUser();
        if (u == null)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản để chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var f = new FrmThemSuaNguoiDung(u.MaTaiKhoan);
        if (f.ShowDialog() == DialogResult.OK) LoadUsers();
    }

    private async Task KhoaMoKhoaNguoiDung()
    {
        var u = GetSelectedUser();
        if (u == null) return;

        var curId = Session.TaiKhoan?.MaTaiKhoan;
        if (curId.HasValue && curId.Value == u.MaTaiKhoan)
        {
            MessageBox.Show("Bạn không thể tự khóa tài khoản quản trị của chính mình!", "Cảnh báo an toàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var trangThaiMoi = u.TrangThai == "HoatDong" ? "Khoa" : "HoatDong";
        var hanhDong = trangThaiMoi == "Khoa" ? "Khóa" : "Mở khóa";

        var confirm = MessageBox.Show($"Bạn có chắc chắn muốn {hanhDong.ToLower()} tài khoản '{u.TenDangNhap}'?",
            "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            using var db = Program.NewDb();
            var target = await db.Users.FirstOrDefaultAsync(x => x.MaTaiKhoan == u.MaTaiKhoan);
            if (target != null)
            {
                target.TrangThai = trangThaiMoi;
                target.NgayCapNhat = DateTime.UtcNow;
                await db.SaveChangesAsync();

                // Ghi vết nhật ký
                try
                {
                    var tenHanhDong = $"{hanhDong}TaiKhoan";   // truyền như THAM SỐ, không nhét {..} vào trong N'...'
                    await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_GhiNhatKy {tenHanhDong}, {target.TenDangNhap}, {curId}");
                }
                catch { }

                MessageBox.Show($"{hanhDong} tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi cập nhật trạng thái: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task XuLyGanVaiTro()
    {
        var u = GetSelectedUser();
        if (u == null)
        {
            MessageBox.Show("Vui lòng chọn tài khoản cần gán vai trò.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var curId = Session.TaiKhoan?.MaTaiKhoan;
        if (curId.HasValue && curId.Value == u.MaTaiKhoan)
        {
            MessageBox.Show("Quy tắc an toàn: Quản trị viên không được phép tự thay đổi vai trò của chính mình!",
                "Chống leo thang đặc quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cboGanVaiTro.SelectedValue is not int newRoleId || newRoleId <= 0)
        {
            MessageBox.Show("Vai trò không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var roleService = new RoleService();
            await roleService.AssignRoleAsync(curId ?? 0, new DTOs.Role.AssignRoleRequest
            {
                MaTaiKhoan = u.MaTaiKhoan,
                MaVaiTro = newRoleId
            });

            // Ghi vết nhật ký
            try
            {
                using var db = Program.NewDb();
                await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_GhiNhatKy N'PhanQuyenVaiTro', {u.TenDangNhap}, {curId}");
            }
            catch { }

            MessageBox.Show($"Đã gán vai trò '{RoleConstants.GetName(newRoleId)}' cho tài khoản '{u.TenDangNhap}' thành công!",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo kiểm soát phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
