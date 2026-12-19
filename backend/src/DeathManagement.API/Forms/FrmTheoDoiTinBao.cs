using System.Data;
using System.Text.RegularExpressions;
using DeathManagement.API.Security;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Tra cứu &amp; Theo dõi trạng thái xử lý tin báo (Task 10.4 / QLTT-99).
/// Hỗ trợ tra cứu theo Mã tin báo (TB000001) hoặc Số điện thoại người gửi.
/// </summary>
public sealed class FrmTheoDoiTinBao : Form
{
    private readonly TextBox txtMaTin = new() { Width = 170, PlaceholderText = "VD: TB000001", MaxLength = 15 };
    private readonly TextBox txtSdt = new() { Width = 170, PlaceholderText = "Hoặc SĐT người gửi", MaxLength = 15 };
    private readonly Button btnTraCuu = new() { Text = "🔍 TRA CỨU TIẾN TRÌNH", AutoSize = true, Padding = new Padding(12, 6, 12, 6), BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Label lblNotice = new() { AutoSize = true, ForeColor = UITheme.Muted, Padding = new Padding(8, 7, 0, 0) };
    private readonly FlowLayoutPanel pnlResults = new() { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(16), BackColor = UITheme.Bg };

    private static readonly (string Key, string Title)[] Steps =
    [
        ("MoiTiepNhan", "1. Mới tiếp nhận"),
        ("DaTiepNhan", "2. Phân loại / Tiếp nhận"),
        ("DangXacMinh", "3. Đang xác minh"),
        ("DaXuLy", "4. Đã xử lý")
    ];

    public FrmTheoDoiTinBao(string? initialCode = null)
    {
        Text = "Theo dõi trạng thái tin báo (Task 10.4)";
        Size = new Size(980, 680);
        MinimumSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUi();
        if (!string.IsNullOrWhiteSpace(initialCode))
        {
            txtMaTin.Text = initialCode.Trim().ToUpperInvariant();
            Shown += async (_, _) => await SearchAsync();
        }
        btnTraCuu.Click += async (_, _) => await SearchAsync();
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = UITheme.Navy, Padding = new Padding(18, 10, 18, 8) };
        header.Controls.Add(new Label { Text = "THEO DÕI TIẾN TRÌNH XỬ LÝ TIN BÁO", Font = UITheme.FontHeading(12.5f), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 10) });
        header.Controls.Add(new Label { Text = "Nhập mã tin báo (TB000001) hoặc số điện thoại để xem tiến độ xử lý & phản hồi từ cán bộ.", Font = UITheme.FontRegular(9), ForeColor = UITheme.Gold, AutoSize = true, Location = new Point(20, 38) });

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(14, 12, 14, 8), BackColor = Color.White, WrapContents = true };
        toolbar.Controls.Add(new Label { Text = "Mã tin:", AutoSize = true, Margin = new Padding(2, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(txtMaTin);
        toolbar.Controls.Add(new Label { Text = "Số điện thoại:", AutoSize = true, Margin = new Padding(10, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(txtSdt);
        btnTraCuu.FlatAppearance.BorderSize = 0;
        toolbar.Controls.Add(btnTraCuu);
        toolbar.Controls.Add(lblNotice);

        Controls.Add(pnlResults);
        Controls.Add(toolbar);
        Controls.Add(header);
    }

    private async Task SearchAsync()
    {
        if (!AccessControl.Can(ResourceIncident, ActionView) && !AccessControl.Can(ResourceIncident, ActionCreate))
        {
            MessageBox.Show(this, "Bạn không có quyền tra cứu tin báo.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var code = txtMaTin.Text.Trim().ToUpperInvariant();
        var phone = Regex.Replace(txtSdt.Text.Trim(), @"[\s().+-]", "");
        if (string.IsNullOrEmpty(code) && string.IsNullOrEmpty(phone))
        {
            lblNotice.Text = "Vui lòng nhập Mã tin hoặc Số điện thoại.";
            return;
        }

        btnTraCuu.Enabled = false;
        lblNotice.Text = "Đang tra cứu…";
        pnlResults.Controls.Clear();

        try
        {
            var scope = AccessControl.ScopeOf(ResourceIncident, ActionView) ?? AccessControl.ScopeOf(ResourceIncident, ActionCreate);
            var userId = AccessControl.UserId ?? 0;

            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            var sql = """
                SELECT tb.MaTin, tb.TieuDe, tb.TrangThai, tb.MucDoUuTien, tb.NgayTiepNhan,
                       tb.DiaDiem, ISNULL(tb.PhanHoiNguoiBao, tb.GhiChuXuLy) AS PhanHoi,
                       ISNULL(lt.TenLoaiTinBao, N'Khác') AS TenLoai
                FROM dbo.TinBao tb
                LEFT JOIN dbo.LoaiTinBao lt ON tb.MaLoaiTinBao = lt.MaLoaiTinBao
                WHERE 1 = 1
                """;
            if (!string.IsNullOrEmpty(code))
            {
                sql += " AND tb.MaTin = @MaTin";
                AddParam(cmd, "@MaTin", code);
            }
            if (!string.IsNullOrEmpty(phone))
            {
                sql += " AND REPLACE(REPLACE(REPLACE(ISNULL(tb.SoDienThoaiNguoiBao, ''), ' ', ''), '-', ''), '.', '') = @Phone";
                AddParam(cmd, "@Phone", phone);
            }
            if (scope == ScopeOwn)
            {
                sql += " AND tb.MaTaiKhoanTiepNhan = @UserId";
                AddParam(cmd, "@UserId", userId);
            }
            sql += " ORDER BY tb.NgayTiepNhan DESC";
            cmd.CommandText = sql;

            using var reader = await cmd.ExecuteReaderAsync();
            var count = 0;
            while (await reader.ReadAsync())
            {
                count++;
                var maTin = reader.GetString(0);
                var tieuDe = reader.GetString(1);
                var trangThai = reader.GetString(2);
                var mucDo = reader.IsDBNull(3) ? "BinhThuong" : reader.GetString(3);
                var ngayTao = reader.GetDateTime(4);
                var diaDiem = reader.IsDBNull(5) ? "Chưa rõ" : reader.GetString(5);
                var ghiChu = reader.IsDBNull(6) ? null : reader.GetString(6);
                var loaiTin = reader.GetString(7);

                pnlResults.Controls.Add(BuildTrackingCard(maTin, tieuDe, trangThai, mucDo, ngayTao, diaDiem, ghiChu, loaiTin));
            }

            lblNotice.Text = count == 0
                ? "Không tìm thấy tin báo phù hợp."
                : $"Tìm thấy {count} tin báo.";
        }
        catch (Exception ex)
        {
            lblNotice.Text = "Lỗi tra cứu: " + ex.Message;
        }
        finally
        {
            btnTraCuu.Enabled = true;
        }
    }

    private Panel BuildTrackingCard(
        string maTin, string tieuDe, string trangThai, string mucDo,
        DateTime ngayTao, string diaDiem, string? ghiChu, string loaiTin)
    {
        var card = new Panel
        {
            Width = Math.Max(700, pnlResults.ClientSize.Width - 45),
            Height = string.IsNullOrWhiteSpace(ghiChu) ? 200 : 245,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 14)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var lblCode = new Label
        {
            Text = $"{maTin} · {loaiTin}",
            Font = UITheme.FontBold(10),
            ForeColor = UITheme.Navy,
            AutoSize = true,
            Location = new Point(16, 12)
        };
        var badge = new Label
        {
            Text = StatusLabel(trangThai),
            Font = UITheme.FontBold(8.5f),
            BackColor = StatusColor(trangThai),
            ForeColor = Color.White,
            AutoSize = true,
            Padding = new Padding(8, 3, 8, 3),
            Location = new Point(card.Width - 180, 12)
        };
        var lblTitle = new Label
        {
            Text = tieuDe,
            Font = UITheme.FontBold(11),
            ForeColor = UITheme.DarkText,
            AutoSize = true,
            Location = new Point(16, 40)
        };
        var lblMeta = new Label
        {
            Text = $"📍 {diaDiem}   |   🕒 Gửi lúc: {ngayTao:dd/MM/yyyy HH:mm}   |   Mức độ: {mucDo}",
            Font = UITheme.FontRegular(8.5f),
            ForeColor = UITheme.Muted,
            AutoSize = true,
            Location = new Point(16, 68)
        };

        // Thanh tiến trình 4 bước
        var stepIdx = StepIndex(trangThai);
        var pnlSteps = new TableLayoutPanel
        {
            ColumnCount = 4,
            RowCount = 1,
            Location = new Point(16, 98),
            Size = new Size(card.Width - 36, 56)
        };
        for (int i = 0; i < 4; i++)
        {
            pnlSteps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var reached = i <= stepIdx;
            var isReject = trangThai == "TuChoi" && i == 3;
            var isNeedMore = trangThai == "YeuCauBoSung" && i == 1;
            var stepColor = isReject ? ColorTranslator.FromHtml("#dc2626")
                : isNeedMore ? ColorTranslator.FromHtml("#d97706")
                : reached ? ColorTranslator.FromHtml("#15803d")
                : ColorTranslator.FromHtml("#cbd5e1");

            var box = new Panel { Dock = DockStyle.Fill, Padding = new Padding(2) };
            var bar = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = stepColor };
            var lbl = new Label
            {
                Text = isReject ? "4. Từ chối" : isNeedMore ? "2. Yêu cầu bổ sung" : Steps[i].Title,
                Dock = DockStyle.Fill,
                Font = reached ? UITheme.FontBold(8.5f) : UITheme.FontRegular(8.5f),
                ForeColor = reached ? stepColor : UITheme.Muted,
                Padding = new Padding(0, 6, 0, 0)
            };
            box.Controls.Add(lbl);
            box.Controls.Add(bar);
            pnlSteps.Controls.Add(box, i, 0);
        }

        card.Controls.AddRange([lblCode, badge, lblTitle, lblMeta, pnlSteps]);

        if (!string.IsNullOrWhiteSpace(ghiChu))
        {
            var lblNote = new Label
            {
                Text = $"💬 Phản hồi của cán bộ: {ghiChu}",
                Font = UITheme.FontRegular(9f),
                ForeColor = UITheme.Navy,
                BackColor = ColorTranslator.FromHtml("#eff6ff"),
                AutoSize = false,
                Size = new Size(card.Width - 36, 42),
                Padding = new Padding(10, 8, 10, 8),
                Location = new Point(16, 166)
            };
            card.Controls.Add(lblNote);
        }

        return card;
    }

    private static int StepIndex(string status) => status switch
    {
        "MoiTiepNhan" => 0,
        "DaTiepNhan" or "YeuCauBoSung" => 1,
        "DangXacMinh" => 2,
        "DaXuLy" or "TuChoi" => 3,
        _ => 0
    };

    private static string StatusLabel(string status) => status switch
    {
        "MoiTiepNhan" => "Mới tiếp nhận",
        "DaTiepNhan" => "Đã tiếp nhận",
        "YeuCauBoSung" => "Yêu cầu bổ sung",
        "DangXacMinh" => "Đang xác minh",
        "DaXuLy" => "Đã xử lý",
        "TuChoi" => "Từ chối",
        _ => status
    };

    private static Color StatusColor(string status) => status switch
    {
        "DaXuLy" => ColorTranslator.FromHtml("#15803d"),
        "TuChoi" => ColorTranslator.FromHtml("#dc2626"),
        "YeuCauBoSung" => ColorTranslator.FromHtml("#d97706"),
        "DangXacMinh" => UITheme.Blue,
        _ => UITheme.Navy
    };

    private static void AddParam(System.Data.Common.DbCommand cmd, string name, object? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value ?? DBNull.Value;
        cmd.Parameters.Add(p);
    }
}
