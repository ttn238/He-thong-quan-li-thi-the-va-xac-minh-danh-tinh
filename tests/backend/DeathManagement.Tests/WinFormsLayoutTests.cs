using DeathManagement.API.DTOs.Handover;
using Body = DeathManagement.API.Entities.Body;
using DeathManagement.API.Security;
using System.Security.Claims;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using DeathManagement.API.DTOs.Image;
using DeathManagement.API.Forms;

namespace DeathManagement.Tests;

[Collection("Auth two layer")]
public class WinFormsLayoutTests
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr window);

    [Fact]
    public void AllFormsFitSmallWorkAreas()
    {
        var errors = new List<string>();
        var thread = new Thread(() =>
        {
            // Use the monitor DPI on this STA only. The test runner may be DPI-virtualized.
            var awareness = Environment.GetEnvironmentVariable("LAYOUT_DPI") == "96" ? -1 : -4;
            SetThreadDpiAwarenessContext(awareness);
            var saved = AccessControl.PrincipalProvider;
            var claims = new[] { AuthorizationPolicies.RoleOfficer, AuthorizationPolicies.RoleAdmin, AuthorizationPolicies.RoleMorgue }
                .SelectMany(AuthorizationPolicies.BuildPermissionClaims)
                .Select(p => new Claim(JwtTokenService.ClaimPerm, p));
            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "layout"));
            AccessControl.PrincipalProvider = () => user;
            try
            {
                var assembly = typeof(FrmDashboard).Assembly;
                var fit = assembly.GetType("DeathManagement.API.Forms.FormUi")!.GetMethod("Fit", BindingFlags.NonPublic | BindingFlags.Static)!;
                using var bitmap = new Bitmap(10, 10);
                var image = new ImageDto(1, "a", "a", "a", "a", "png", 1, 10, 10, null, false, null, null, null, null, null, 1, "Test", DateTime.Today, "");
                var types = assembly.GetTypes().Where(t => t.IsPublic && t.Name.StartsWith("Frm") && typeof(Form).IsAssignableFrom(t)).ToArray();
                Assert.Equal(36, types.Length);
                foreach (var type in types)
                {
                    try
                    {
                        var ctor = type.GetConstructors().MinBy(c => c.GetParameters().Length)!;
                        using var form = (Form)ctor.Invoke(ctor.GetParameters().Select(p =>
                            p.ParameterType == typeof(ImageDto) ? (object)image :
                            p.ParameterType == typeof(Image) ? bitmap : p.HasDefaultValue ? p.DefaultValue :
                            Activator.CreateInstance(p.ParameterType)).ToArray());
                        _ = form.Handle;
                        if (form is FrmBanGiaoThiThe handover) CheckHandover(handover);
                        if (form is FrmThongBao notifications) CheckNotifications(notifications);
                        var original = form.ClientSize;
                        var dpi = (int)GetDpiForWindow(form.Handle);
                        var area = new Rectangle(0, 0, 1280, 720 - dpi / 2);
                        if (type == typeof(FrmDashboard)) Console.WriteLine($"DPI {dpi} (context {awareness})");
                        fit.Invoke(null, [form, area]);
                        using var host = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual,
                            Location = new Point(-8000, -8000), AutoScroll = true, ClientSize = original };
                        var content = form.Controls[0];
                        host.Controls.Add(content);
                        host.Show();
                        foreach (var size in new[] { area.Size, new Size(1366, 768 - dpi / 2), new Size(1024, 536), new Size(1092, 574), area.Size })
                        {
                            form.Size = size;
                            host.Size = size;
                            foreach (var button in VisibleButtons(host))
                            {
                                var parent = button.Parent!;

                                using var graphics = button.CreateGraphics();
                                var text = TextRenderer.MeasureText(graphics, button.Text, button.Font, Size.Empty, TextFormatFlags.NoPadding);
                                if (text.Width > button.ClientSize.Width - button.Padding.Horizontal || text.Height > button.ClientSize.Height - button.Padding.Vertical)
                                    errors.Add($"{type.Name} {button.Text} text {text.Width}x{text.Height} in {button.Width}x{button.Height}");
                                if (parent.Controls.OfType<Button>().Any(other => other.Visible && other != button && button.Bounds.IntersectsWith(other.Bounds)))
                                    errors.Add($"{type.Name} {button.Text} overlaps");
                                if (parent.Controls.OfType<DataGridView>().Any(g => g.Visible && g.Bounds.IntersectsWith(button.Bounds)))
                                    errors.Add($"{type.Name} {button.Text} overlaps grid");
                                if (parent is ScrollableControl { AutoScroll: true }) continue;
                                if (!parent.ClientRectangle.Contains(button.Bounds))
                                    errors.Add($"{type.Name} {button.Text} {button.Bounds} in {parent.ClientSize}");
                                for (var ancestor = parent.Parent; ancestor != null; ancestor = ancestor.Parent)
                                {
                                    if (ancestor is ScrollableControl { AutoScroll: true }) break;
                                    var bounds = new Rectangle(ancestor.PointToClient(button.PointToScreen(Point.Empty)), button.Size);
                                    if (!ancestor.ClientRectangle.Contains(bounds))
                                        errors.Add($"{type.Name} {button.Text} clipped by {ancestor.Name} {ancestor.GetType().Name}");
                                }
                            }
                        }
                    }
                    catch (Exception e) { errors.Add(type.Name + " " + e.GetBaseException().Message); }
                }
            } finally { AccessControl.PrincipalProvider = saved; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(60)));
        Assert.True(errors.Count == 0, string.Join("\n", errors.Distinct().Take(70)));
    }

    private static void CheckHandover(FrmBanGiaoThiThe form)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T)form.GetType().GetField(name, flags)!.GetValue(form)!;
        var grid = Field<DataGridView>("_dgvHandovers");
        var item = new HandoverDto();
        var row = grid.Rows[grid.Rows.Add()];
        row.Tag = item;
        grid.CurrentCell = row.Cells[0];
        foreach (var (status, action) in new[]
        {
            ("ChoBanGiao", "_btnStepInspect"), ("DangKiemTra", "_btnStepDeliver"),
            ("DaGiao", "_btnStepConfirm"), ("DaXacNhan", "_btnCloseBody")
        })
        {
            item.TrangThai = status;
            item.TrangThaiThiThe = Body.StatusDaBanGiao;
            form.GetType().GetMethod("UpdateHandoverStepButtons", flags)!.Invoke(form, null);
            Assert.True(Field<Button>(action).Enabled, status + " " + action);
            Assert.Equal(status is "ChoBanGiao" or "DangKiemTra", Field<Button>("_btnStepCancel").Enabled);
        }
        var saved = AccessControl.PrincipalProvider;
        try
        {
            AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity([], "no-permissions"));
            form.GetType().GetMethod("UpdateHandoverStepButtons", flags)!.Invoke(form, null);
            foreach (var name in new[] { "_btnStepInspect", "_btnStepDeliver", "_btnStepConfirm", "_btnStepCancel", "_btnCloseBody" })
            {
                var button = Field<Button>(name);
                Assert.False(button.Enabled);
                Assert.False(string.IsNullOrWhiteSpace(button.AccessibleDescription));
            }
        }
        finally { AccessControl.PrincipalProvider = saved; }
    }

    private static void CheckNotifications(FrmThongBao form)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var method = form.GetType().GetMethod("RunActionAsync", flags)!;
        var pending = new TaskCompletionSource();
        var calls = 0;
        Func<Task> action = () => { calls++; return pending.Task; };
        var first = (Task)method.Invoke(form, [action])!;
        foreach (var name in new[] { "btnLamMoi", "btnDong", "btnDanhDauDoc", "btnDocTatCa", "btnXuLyKhanCap" })
        {
            var button = (Button)form.GetType().GetField(name, flags)!.GetValue(form)!;
            Assert.False(button.Enabled);
            Assert.False(string.IsNullOrWhiteSpace(button.AccessibleDescription));
        }
        var second = (Task)method.Invoke(form, [action])!;
        Assert.True(second.IsCompletedSuccessfully);
        Assert.Equal(1, calls);
        pending.SetResult();
        first.GetAwaiter().GetResult();
        Assert.True(((Button)form.GetType().GetField("btnLamMoi", flags)!.GetValue(form)!).Enabled);
    }

    private static IEnumerable<Button> VisibleButtons(Control control)
    {
        control.PerformLayout();
        if (control is TabControl tabs)
        {
            foreach (TabPage page in tabs.TabPages)
            {
                tabs.SelectedTab = page;
                foreach (var button in VisibleButtons(page)) yield return button;
            }
            yield break;
        }
        foreach (Control child in control.Controls)
        {
            if (!child.Visible) continue;
            if (child is Button b) yield return b;
            else foreach (var button in VisibleButtons(child)) yield return button;
        }
    }
}
