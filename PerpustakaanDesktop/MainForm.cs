using System.IO;
using PerpustakaanDesktop.Models;
using PerpustakaanDesktop.Services;

namespace PerpustakaanDesktop;

public partial class MainForm : Form
{
    private const string AllCategoriesLabel = "Semua Kategori";

    private static readonly HttpClient ImageHttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    private readonly ApiService _api = new();
    private readonly System.Windows.Forms.Timer _searchDebounceTimer = new() { Interval = 300 };

    private List<Book> _books = [];
    private Book? _selectedBook;
    private bool _suppressFilterEvents;
    private bool _suppressSelectionEvents;
    private bool _isLoadingBooks;
    private CancellationTokenSource? _coverCts;

    public MainForm()
    {
        InitializeComponent();
        lblApiEndpoint.Text = $"API: {_api.BaseUrl}";

        WireEvents();
        UpdateAuthUiState();
        UpdateFormModeState();
        ResetPreviewPanel();
    }

    private void WireEvents()
    {
        Shown += async (_, _) => await RefreshAllAsync();
        FormClosing += (_, _) =>
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Dispose();
            CancelPendingCoverLoad();
            ReplaceCoverImage(null);
        };

        // Autentikasi Admin inline
        btnLogin.Click += async (_, _) => await HandleLoginAsync();
        txtPassword.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await HandleLoginAsync();
            }
        };
        txtUsername.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtPassword.Focus();
            }
        };
        btnLogout.Click += (_, _) => HandleLogout();

        // Katalog: pencarian (debounce), filter kategori, dan refresh
        _searchDebounceTimer.Tick += async (_, _) =>
        {
            _searchDebounceTimer.Stop();
            await LoadBooksAsync();
        };
        txtSearch.TextChanged += (_, _) =>
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        };
        cmbFilterCategory.SelectedIndexChanged += async (_, _) =>
        {
            if (_suppressFilterEvents) return;
            await LoadBooksAsync();
        };
        btnRefresh.Click += async (_, _) => await RefreshAllAsync();

        // Seleksi baris tabel -> Preview detail & isi form kanan
        dgvBooks.SelectionChanged += async (_, _) => await HandleBookSelectionChangedAsync();
    }

    // =========================================================================
    // AUTENTIKASI ADMIN INLINE
    // =========================================================================

    private async Task HandleLoginAsync()
    {
        var identifier = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
        {
            SetStatus("Username/email dan password wajib diisi.", isError: true);
            return;
        }

        SetLoginControlsEnabled(false);
        SetStatus("Memverifikasi akun ke server...");

        try
        {
            var res = await _api.LoginAsync(identifier, password);
            if (!res.Success || res.User == null)
            {
                SetStatus(res.Message ?? "Login gagal. Periksa username/email dan password.", isError: true);
                return;
            }

            if (!_api.IsAdmin)
            {
                _api.ClearSession();
                txtPassword.Clear();
                SetStatus("Akses ditolak: akun ini bukan Administrator. Hanya Admin yang dapat mengelola buku.", isError: true);
                return;
            }

            txtPassword.Clear();
            UpdateAuthUiState();
            UpdateFormModeState();
            SetStatus($"Berhasil masuk sebagai Admin ({_api.CurrentUser!.Name}). Form kelola buku aktif.");
        }
        finally
        {
            SetLoginControlsEnabled(true);
        }
    }

    private void HandleLogout()
    {
        _api.ClearSession();
        txtPassword.Clear();
        UpdateAuthUiState();
        UpdateFormModeState();
        SetStatus("Anda telah keluar. Aplikasi kembali ke mode baca saja.");
    }

    private void SetLoginControlsEnabled(bool enabled)
    {
        txtUsername.Enabled = enabled;
        txtPassword.Enabled = enabled;
        btnLogin.Enabled = enabled;
        btnLogin.Text = enabled ? "Masuk Admin" : "Proses...";
    }

    // =========================================================================
    // BACA DATA KATALOG & KATEGORI (REST API)
    // =========================================================================

    private async Task RefreshAllAsync()
    {
        btnRefresh.Enabled = false;
        try
        {
            await LoadCategoriesAsync();
            await LoadBooksAsync(keepSelectedId: _selectedBook?.Id);
        }
        finally
        {
            btnRefresh.Enabled = true;
        }
    }

    private async Task LoadCategoriesAsync()
    {
        var res = await _api.GetCategoriesAsync();
        if (!res.Success || res.Data == null)
        {
            return;
        }

        var currentFilter = cmbFilterCategory.SelectedItem?.ToString() ?? AllCategoriesLabel;
        var currentFormCategory = cmbCategory.Text;

        _suppressFilterEvents = true;
        try
        {
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add(AllCategoriesLabel);
            foreach (var category in res.Data)
            {
                cmbFilterCategory.Items.Add(category);
            }

            var filterIndex = cmbFilterCategory.Items.IndexOf(currentFilter);
            cmbFilterCategory.SelectedIndex = filterIndex >= 0 ? filterIndex : 0;

            cmbCategory.Items.Clear();
            foreach (var category in res.Data)
            {
                cmbCategory.Items.Add(category);
            }
            cmbCategory.Text = currentFormCategory;
        }
        finally
        {
            _suppressFilterEvents = false;
        }
    }

    private async Task LoadBooksAsync(int? keepSelectedId = null)
    {
        if (_isLoadingBooks) return;
        _isLoadingBooks = true;

        var search = txtSearch.Text.Trim();
        var selectedCat = cmbFilterCategory.SelectedItem?.ToString();
        var category = string.IsNullOrWhiteSpace(selectedCat) || selectedCat == AllCategoriesLabel
            ? string.Empty
            : selectedCat;

        SetStatus("Memuat katalog buku dari server...");

        try
        {
            var res = await _api.GetBooksAsync(search, category);
            if (!res.Success || res.Data == null)
            {
                SetStatus(res.Message ?? "Gagal memuat data katalog buku.", isError: true);
                return;
            }

            _books = res.Data;
            var totalStock = _books.Sum(b => b.Stock);
            lblBookCount.Text = $"{_books.Count} judul • {totalStock} stok";

            _suppressSelectionEvents = true;
            try
            {
                dgvBooks.DataSource = null;
                dgvBooks.DataSource = _books;
                dgvBooks.ClearSelection();

                if (keepSelectedId.HasValue)
                {
                    SelectRowByBookId(keepSelectedId.Value);
                }
            }
            finally
            {
                _suppressSelectionEvents = false;
            }

            if (keepSelectedId.HasValue)
            {
                var updatedBook = _books.FirstOrDefault(b => b.Id == keepSelectedId.Value);
                if (updatedBook != null)
                {
                    await ShowBookDetailsAsync(updatedBook);
                }
                else
                {
                    _selectedBook = null;
                    UpdateFormModeState();
                    ResetPreviewPanel();
                }
            }
            else if (_selectedBook != null && !_books.Any(b => b.Id == _selectedBook.Id))
            {
                _selectedBook = null;
                UpdateFormModeState();
                ResetPreviewPanel();
            }

            SetStatus(_books.Count == 0
                ? "Tidak ada buku yang cocok dengan pencarian/filter."
                : $"Berhasil memuat {_books.Count} judul buku dari {_api.BaseUrl}.");
        }
        finally
        {
            _isLoadingBooks = false;
        }
    }

    private void SelectRowByBookId(int bookId)
    {
        foreach (DataGridViewRow row in dgvBooks.Rows)
        {
            if (row.DataBoundItem is Book book && book.Id == bookId)
            {
                row.Selected = true;
                if (row.Index >= 0 && row.Index < dgvBooks.Rows.Count)
                {
                    dgvBooks.FirstDisplayedScrollingRowIndex = row.Index;
                }
                break;
            }
        }
    }

    // =========================================================================
    // PREVIEW DETAIL & COVER ASYNC
    // =========================================================================

    private async Task HandleBookSelectionChangedAsync()
    {
        if (_suppressSelectionEvents) return;

        if (dgvBooks.SelectedRows.Count == 0 ||
            dgvBooks.SelectedRows[0].DataBoundItem is not Book book)
        {
            return;
        }

        await ShowBookDetailsAsync(book);
    }

    private async Task ShowBookDetailsAsync(Book book)
    {
        _selectedBook = book;
        UpdateFormModeState();

        lblPreviewId.Text = $"ID Buku: #{book.Id}";
        lblPreviewTitle.Text = book.Title;
        lblPreviewMeta.Text = $"{book.Author} • {book.Category}";
        lblPreviewStock.Text = book.Stock > 0
            ? $"Stok Tersedia: {book.Stock} buku"
            : "Stok Habis (0)";
        lblPreviewStock.ForeColor = book.Stock > 0
            ? Color.FromArgb(6, 95, 70)
            : Color.FromArgb(190, 18, 60);

        txtTitle.Text = book.Title;
        txtAuthor.Text = book.Author;
        cmbCategory.Text = book.Category;
        numStock.Value = Math.Clamp(book.Stock, (int)numStock.Minimum, (int)numStock.Maximum);
        txtCoverUrl.Text = book.CoverUrl ?? string.Empty;
        txtDescription.Text = book.Description ?? string.Empty;

        await LoadCoverPreviewAsync(book.CoverUrl);
    }

    private void ResetPreviewPanel()
    {
        CancelPendingCoverLoad();
        ReplaceCoverImage(null);

        lblPreviewId.Text = "ID: Belum dipilih";
        lblPreviewTitle.Text = "Pilih buku di tabel kiri";
        lblPreviewMeta.Text = "atau isi form untuk menambah buku baru.";
        lblPreviewStock.Text = "Stok: -";
        lblPreviewStock.ForeColor = Color.FromArgb(51, 65, 85);
    }

    private async Task LoadCoverPreviewAsync(string? coverUrl)
    {
        CancelPendingCoverLoad();

        if (string.IsNullOrWhiteSpace(coverUrl) ||
            !Uri.TryCreate(coverUrl.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            ReplaceCoverImage(null);
            return;
        }

        var cts = new CancellationTokenSource();
        _coverCts = cts;

        try
        {
            var bytes = await ImageHttpClient.GetByteArrayAsync(uri, cts.Token);
            if (cts.IsCancellationRequested) return;

            using var ms = new MemoryStream(bytes);
            using var decoded = Image.FromStream(ms);
            var copy = new Bitmap(decoded);

            if (cts.IsCancellationRequested)
            {
                copy.Dispose();
                return;
            }

            ReplaceCoverImage(copy);
        }
        catch
        {
            if (!cts.IsCancellationRequested)
            {
                ReplaceCoverImage(null);
            }
        }
    }

    private void CancelPendingCoverLoad()
    {
        if (_coverCts == null) return;
        _coverCts.Cancel();
        _coverCts.Dispose();
        _coverCts = null;
    }

    private void ReplaceCoverImage(Image? nextImage)
    {
        var previous = picCover.Image;
        picCover.Image = nextImage;
        previous?.Dispose();
    }

    // =========================================================================
    // HELPER STATUS & STATE UI
    // =========================================================================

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
