using PerpustakaanDesktop.Services;

namespace PerpustakaanDesktop;

public partial class LoginForm : Form
{
    private readonly ApiService _api;
    private bool _isSubmitting;

    public LoginForm(ApiService api, string? initialMessage = null)
    {
        _api = api;
        InitializeComponent();

        lblApiInfo.Text = $"API: {_api.BaseUrl}";
        if (!string.IsNullOrWhiteSpace(initialMessage))
        {
            ShowError(initialMessage);
        }

        chkShowPassword.CheckedChanged += (_, _) =>
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        };

        btnLogin.Click += async (_, _) => await HandleLoginAsync();
        Shown += (_, _) => txtUsername.Focus();
    }

    private async Task HandleLoginAsync()
    {
        if (_isSubmitting) return;

        var identifier = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
        {
            ShowError("Username/email dan password wajib diisi.");
            if (string.IsNullOrWhiteSpace(identifier))
            {
                txtUsername.Focus();
            }
            else
            {
                txtPassword.Focus();
            }
            return;
        }

        HideError();
        SetSubmitting(true);

        try
        {
            var res = await _api.LoginAsync(identifier, password);
            if (!res.Success || res.User == null)
            {
                ShowError(res.Message ?? "Login gagal. Periksa username/email dan password.");
                return;
            }

            if (!_api.IsAdmin)
            {
                _api.ClearSession();
                txtPassword.Clear();
                ShowError("Akses ditolak: hanya akun Administrator yang dapat masuk.");
                txtUsername.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        finally
        {
            SetSubmitting(false);
        }
    }

    private void SetSubmitting(bool isSubmitting)
    {
        _isSubmitting = isSubmitting;
        txtUsername.Enabled = !isSubmitting;
        txtPassword.Enabled = !isSubmitting;
        chkShowPassword.Enabled = !isSubmitting;
        btnLogin.Enabled = !isSubmitting;
        btnLogin.Text = isSubmitting ? "Memverifikasi..." : "Masuk ke Dashboard";
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }

    private void HideError()
    {
        lblError.Text = string.Empty;
        lblError.Visible = false;
    }
}
