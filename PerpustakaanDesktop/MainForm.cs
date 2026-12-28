using PerpustakaanDesktop.Models;
using PerpustakaanDesktop.Services;

namespace PerpustakaanDesktop;

public partial class MainForm : Form
{
    private readonly ApiService _api = new();
    private Book? _selectedBook;

    public MainForm()
    {
        InitializeComponent();
        lblApiEndpoint.Text = $"API: {_api.BaseUrl}";
        UpdateAuthUiState();
        UpdateFormModeState();
    }

    private void UpdateAuthUiState()
    {
        var isAdmin = _api.IsAdmin;

        pnlLoginInline.Visible = !_api.IsAuthenticated;
        pnlSessionInline.Visible = _api.IsAuthenticated;

        if (_api.IsAuthenticated && _api.CurrentUser != null)
        {
            var roleLabel = _api.CurrentUser.IsAdmin ? "Admin" : "Member";
            lblUserBadge.Text = $"{roleLabel}: {_api.CurrentUser.Name}";
        }

        txtTitle.Enabled = isAdmin;
        txtAuthor.Enabled = isAdmin;
        cmbCategory.Enabled = isAdmin;
        numStock.Enabled = isAdmin;
        txtCoverUrl.Enabled = isAdmin;
        txtDescription.Enabled = isAdmin;
        btnAdd.Enabled = isAdmin;
        btnUpdate.Enabled = isAdmin && _selectedBook != null;
        btnDelete.Enabled = isAdmin && _selectedBook != null;
        lblAuthHint.Visible = !isAdmin;
    }

    private void UpdateFormModeState()
    {
        if (_selectedBook == null)
        {
            lblModeBadge.Text = "Mode Tambah";
            lblModeBadge.BackColor = Color.FromArgb(209, 250, 229);
            lblModeBadge.ForeColor = Color.FromArgb(6, 95, 70);
        }
        else
        {
            lblModeBadge.Text = $"Edit ID #{_selectedBook.Id}";
            lblModeBadge.BackColor = Color.FromArgb(224, 242, 254);
            lblModeBadge.ForeColor = Color.FromArgb(3, 105, 161);
        }

        btnUpdate.Enabled = _api.IsAdmin && _selectedBook != null;
        btnDelete.Enabled = _api.IsAdmin && _selectedBook != null;
    }

    private void SetStatus(string message, bool isError = false)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError
            ? Color.FromArgb(254, 202, 202)
            : Color.FromArgb(226, 232, 240);
    }
}
