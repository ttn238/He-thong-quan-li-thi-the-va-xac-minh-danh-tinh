using DeathManagement.API.Data;
using DeathManagement.API.Forms;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.Extensions.Configuration;

namespace DeathManagement.API;

internal static class Program
{
    internal static IConfigurationRoot Config => AppRuntime.Config;
    public static ApplicationDbContext NewDb() => AppRuntime.NewDb();
    public static string ApiBaseUrl => AppRuntime.ApiBaseUrl;
    public static string AiBaseUrl => AppRuntime.AiBaseUrl;
    public static int AiTimeoutSeconds => AppRuntime.AiTimeoutSeconds;

    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        AppRuntime.InitializeSecurityAndAudit();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => XuLyLoiToanCuc(e.Exception);

        bool showWelcome = true;
        while (true)
        {
            if (showWelcome)
            {
                using var welcome = new FrmWelcome();
                if (welcome.ShowDialog() != DialogResult.OK) break;
                showWelcome = false;
            }

            using var login = new FrmLogin();
            if (login.ShowDialog() != DialogResult.OK) break;     // đóng form đăng nhập = thoát

            using var home = new FrmDashboard();
            home.ShowDialog();
            if (home.DialogResult != DialogResult.Retry) break;   // bấm Đăng xuất = quay lại đăng nhập
        }
    }

    static void XuLyLoiToanCuc(Exception ex)
    {
        switch (ex)
        {
            case UnauthenticatedException:
                {
                    MessageBox.Show(ex.Message + "\nVui lòng đăng nhập lại.", "Phiên đăng nhập",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Session.Clear();
                    var forms = Application.OpenForms.Cast<Form>().ToList();
                    foreach (var con in forms.Where(x => x is not FrmDashboard)) con.Close();
                    foreach (var dash in forms.OfType<FrmDashboard>()) dash.DialogResult = DialogResult.Retry;
                    break;
                }

            case ForbiddenException:
                MessageBox.Show(ex.Message, "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                break;

            default:
                MessageBox.Show("Đã xảy ra lỗi không mong muốn:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }
}
