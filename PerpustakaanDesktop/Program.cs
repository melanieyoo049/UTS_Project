using PerpustakaanDesktop.Services;

namespace PerpustakaanDesktop;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var api = new ApiService();
        string? loginNotice = null;

        while (true)
        {
            using var loginForm = new LoginForm(api, loginNotice);
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using var mainForm = new MainForm(api);
            Application.Run(mainForm);

            if (!mainForm.LogoutRequested)
            {
                break;
            }

            loginNotice = mainForm.LogoutMessage;
        }
    }
}
