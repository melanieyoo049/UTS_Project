using System.IO;
using System.Text;
using PerpustakaanDesktop.Models;
using PerpustakaanDesktop.Services;

namespace PerpustakaanDesktop;

public partial class MainForm : Form
{
    private const string AllCategoriesLabel = "Semua Kategori";
    private const string AllBorrowStatusLabel = "Semua Status";
    private const string AllRolesLabel = "Semua Peran";

    private static readonly HttpClient ImageHttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    private readonly ApiService _api = new();
    private readonly System.Windows.Forms.Timer _searchDebounceTimer = new() { Interval = 300 };

    private List<Book> _books = [];
    private Book? _selectedBook;
    private List<Borrowing> _borrowings = [];
    private Borrowing? _selectedBorrowing;
    private List<User> _members = [];
    private bool _suppressFilterEvents;
    private bool _suppressSelectionEvents;
    private bool _suppressBorrowSelectionEvents;
    private bool _isLoadingBooks;
    private bool _isLoadingBorrowings;
    private bool _isLoadingMembers;
    private bool _isSubmittingBook;
    private bool _isReturningBook;
    private CancellationTokenSource? _coverCts;
    private Font? _boldGridFont;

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
            _boldGridFont?.Dispose();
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

        // Aksi CRUD Buku (Panel kanan)
        btnAdd.Click += async (_, _) => await HandleAddBookAsync();
        btnUpdate.Click += async (_, _) => await HandleUpdateBookAsync();
        btnDelete.Click += async (_, _) => await HandleDeleteBookAsync();
        btnClear.Click += (_, _) => HandleClearForm();

        // Tab navigasi & Peminjaman (Admin)
        tabMain.SelectedIndexChanged += async (_, _) =>
        {
            if (tabMain.SelectedTab == tabBorrowings && _api.IsAdmin)
            {
                await LoadBorrowingsAsync();
            }
            else if (tabMain.SelectedTab == tabMembers && _api.IsAdmin)
            {
                await LoadMembersAsync();
            }
        };
        cmbFilterBorrowStatus.SelectedIndexChanged += (_, _) => ApplyBorrowingFilter();
        btnRefreshBorrowings.Click += async (_, _) => await LoadBorrowingsAsync();
        btnExportCsv.Click += (_, _) => HandleExportBorrowingsCsv();
        btnReturnBook.Click += async (_, _) => await HandleReturnBookAsync();
        dgvBorrowings.SelectionChanged += (_, _) => HandleBorrowingSelectionChanged();
        dgvBorrowings.CellFormatting += HandleBorrowingCellFormatting;

        // Daftar Member (Admin)
        txtSearchMember.TextChanged += (_, _) => ApplyMemberFilter();
        cmbFilterMemberRole.SelectedIndexChanged += (_, _) => ApplyMemberFilter();
        btnRefreshMembers.Click += async (_, _) => await LoadMembersAsync();
        dgvMembers.CellFormatting += HandleMemberCellFormatting;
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
            await LoadBorrowingsAsync();
            await LoadMembersAsync();
            SetStatus($"Berhasil masuk sebagai Admin ({_api.CurrentUser!.Name}). Semua fitur admin aktif.");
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
        ClearBorrowingsState();
        ClearMembersState();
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
    // CRUD BUKU (KHUSUS ADMIN)
    // =========================================================================

    private async Task HandleAddBookAsync()
    {
        if (_isSubmittingBook) return;
        if (!_api.IsAdmin)
        {
            SetStatus("Masuk sebagai Admin terlebih dahulu untuk menambah buku.", isError: true);
            return;
        }

        if (!TryBuildBookPayload(out var payload))
        {
            return;
        }

        SetBookSubmitting(true);
        SetStatus($"Menambahkan buku \"{payload.Title}\" ke server...");

        try
        {
            var res = await _api.CreateBookAsync(payload);
            if (res.StatusCode == 401)
            {
                HandleUnauthorized(res.Message);
                return;
            }

            if (!res.Success || res.Data == null)
            {
                SetStatus(res.Message ?? "Gagal menambahkan buku baru.", isError: true);
                return;
            }

            var createdBook = res.Data;
            await LoadCategoriesAsync();
            await LoadBooksAsync(keepSelectedId: createdBook.Id);
            SetStatus($"Buku \"{createdBook.Title}\" (ID #{createdBook.Id}) berhasil ditambahkan.");
        }
        finally
        {
            SetBookSubmitting(false);
        }
    }

    private async Task HandleUpdateBookAsync()
    {
        if (_isSubmittingBook) return;
        if (!_api.IsAdmin)
        {
            SetStatus("Masuk sebagai Admin terlebih dahulu untuk mengubah data buku.", isError: true);
            return;
        }

        if (_selectedBook == null)
        {
            SetStatus("Pilih buku di tabel kiri terlebih dahulu sebelum menyimpan update.", isError: true);
            return;
        }

        if (!TryBuildBookPayload(out var payload))
        {
            return;
        }

        var targetId = _selectedBook.Id;
        SetBookSubmitting(true);
        SetStatus($"Menyimpan perubahan untuk buku ID #{targetId}...");

        try
        {
            var res = await _api.UpdateBookAsync(targetId, payload);
            if (res.StatusCode == 401)
            {
                HandleUnauthorized(res.Message);
                return;
            }

            if (!res.Success || res.Data == null)
            {
                SetStatus(res.Message ?? "Gagal memperbarui data buku.", isError: true);
                return;
            }

            var updatedBook = res.Data;
            await LoadCategoriesAsync();
            await LoadBooksAsync(keepSelectedId: updatedBook.Id);
            SetStatus($"Perubahan buku \"{updatedBook.Title}\" (ID #{updatedBook.Id}) berhasil disimpan.");
        }
        finally
        {
            SetBookSubmitting(false);
        }
    }

    private async Task HandleDeleteBookAsync()
    {
        if (_isSubmittingBook) return;
        if (!_api.IsAdmin)
        {
            SetStatus("Masuk sebagai Admin terlebih dahulu untuk menghapus buku.", isError: true);
            return;
        }

        if (_selectedBook == null)
        {
            SetStatus("Pilih buku yang ingin dihapus di tabel kiri.", isError: true);
            return;
        }

        var targetId = _selectedBook.Id;
        var targetTitle = _selectedBook.Title;

        var confirm = MessageBox.Show(
            $"Yakin ingin menghapus buku \"{targetTitle}\" (ID #{targetId})?\nTindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus Buku",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        SetBookSubmitting(true);
        SetStatus($"Menghapus buku \"{targetTitle}\" (ID #{targetId})...");

        try
        {
            var res = await _api.DeleteBookAsync(targetId);
            if (res.StatusCode == 401)
            {
                HandleUnauthorized(res.Message);
                return;
            }

            if (!res.Success)
            {
                SetStatus(res.Message ?? "Gagal menghapus buku.", isError: true);
                return;
            }

            ResetFormForNewEntry();
            await LoadCategoriesAsync();
            await LoadBooksAsync();
            SetStatus($"Buku \"{targetTitle}\" (ID #{targetId}) berhasil dihapus.");
        }
        finally
        {
            SetBookSubmitting(false);
        }
    }

    private void HandleClearForm()
    {
        ResetFormForNewEntry();
        SetStatus("Form dibersihkan. Mode tambah buku baru aktif.");
    }

    private bool TryBuildBookPayload(out BookPayload payload)
    {
        payload = new BookPayload();

        var title = txtTitle.Text.Trim();
        var author = txtAuthor.Text.Trim();
        var category = cmbCategory.Text.Trim();
        var coverUrl = txtCoverUrl.Text.Trim();
        var description = txtDescription.Text.Trim();
        var stock = (int)numStock.Value;

        if (string.IsNullOrWhiteSpace(title))
        {
            SetStatus("Judul buku wajib diisi.", isError: true);
            txtTitle.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            SetStatus("Penulis / pengarang wajib diisi.", isError: true);
            txtAuthor.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            SetStatus("Kategori buku wajib diisi atau dipilih.", isError: true);
            cmbCategory.Focus();
            return false;
        }

        if (!string.IsNullOrWhiteSpace(coverUrl) &&
            (!Uri.TryCreate(coverUrl, UriKind.Absolute, out var coverUri) ||
             (coverUri.Scheme != Uri.UriSchemeHttp && coverUri.Scheme != Uri.UriSchemeHttps)))
        {
            SetStatus("URL cover harus diawali http:// atau https:// (atau kosongkan).", isError: true);
            txtCoverUrl.Focus();
            return false;
        }

        payload = new BookPayload
        {
            Title = title,
            Author = author,
            Category = category,
            Stock = stock,
            CoverUrl = coverUrl,
            Description = description
        };
        return true;
    }

    private void ResetFormForNewEntry()
    {
        _selectedBook = null;

        _suppressSelectionEvents = true;
        try
        {
            dgvBooks.ClearSelection();
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        txtTitle.Clear();
        txtAuthor.Clear();
        cmbCategory.Text = string.Empty;
        numStock.Value = Math.Clamp(1, (int)numStock.Minimum, (int)numStock.Maximum);
        txtCoverUrl.Clear();
        txtDescription.Clear();

        ResetPreviewPanel();
        UpdateFormModeState();

        if (_api.IsAdmin && txtTitle.Enabled)
        {
            txtTitle.Focus();
        }
    }

    private void SetBookSubmitting(bool isSubmitting)
    {
        _isSubmittingBook = isSubmitting;
        var canEdit = _api.IsAdmin && !isSubmitting;

        txtTitle.Enabled = canEdit;
        txtAuthor.Enabled = canEdit;
        cmbCategory.Enabled = canEdit;
        numStock.Enabled = canEdit;
        txtCoverUrl.Enabled = canEdit;
        txtDescription.Enabled = canEdit;
        btnAdd.Enabled = canEdit;
        btnUpdate.Enabled = canEdit && _selectedBook != null;
        btnDelete.Enabled = canEdit && _selectedBook != null;
        btnClear.Enabled = !isSubmitting;
        dgvBooks.Enabled = !isSubmitting;
    }

    private void HandleUnauthorized(string? serverMessage)
    {
        _api.ClearSession();
        txtPassword.Clear();
        ClearBorrowingsState();
        ClearMembersState();
        UpdateAuthUiState();
        UpdateFormModeState();
        SetStatus(
            string.IsNullOrWhiteSpace(serverMessage)
                ? "Sesi Admin berakhir. Silakan login kembali."
                : $"{serverMessage} Silakan login kembali.",
            isError: true);
    }

    // =========================================================================
    // PEMINJAMAN & PENGEMBALIAN + DENDA (KHUSUS ADMIN)
    // =========================================================================

    private async Task LoadBorrowingsAsync(int? keepSelectedId = null)
    {
        if (!_api.IsAdmin)
        {
            ClearBorrowingsState();
            if (tabMain.SelectedTab == tabBorrowings)
            {
                SetStatus("Masuk sebagai Admin untuk melihat transaksi peminjaman.", isError: true);
            }
            return;
        }

        if (_isLoadingBorrowings) return;
        _isLoadingBorrowings = true;
        btnRefreshBorrowings.Enabled = false;

        try
        {
            SetStatus("Memuat transaksi peminjaman dari server...");
            var res = await _api.GetAllBorrowingsAsync();
            if (res.StatusCode == 401)
            {
                HandleUnauthorized(res.Message);
                return;
            }

            if (!res.Success || res.Data == null)
            {
                SetStatus(res.Message ?? "Gagal memuat data peminjaman.", isError: true);
                return;
            }

            _borrowings = res.Data;
            ApplyBorrowingFilter(keepSelectedId);

            if (tabMain.SelectedTab == tabBorrowings)
            {
                SetStatus($"Berhasil memuat {_borrowings.Count} transaksi peminjaman.");
            }
        }
        finally
        {
            _isLoadingBorrowings = false;
            btnRefreshBorrowings.Enabled = _api.IsAdmin && !_isReturningBook;
        }
    }

    private void ApplyBorrowingFilter(int? keepSelectedId = null)
    {
        var filter = cmbFilterBorrowStatus.SelectedItem?.ToString() ?? AllBorrowStatusLabel;
        var filtered = filter == AllBorrowStatusLabel
            ? _borrowings
            : _borrowings.Where(b => string.Equals(b.StatusText, filter, StringComparison.OrdinalIgnoreCase)).ToList();

        var activeCount = _borrowings.Count(b => !b.IsReturned);
        var lateCount = _borrowings.Count(b => !b.IsReturned && b.LateDays > 0);
        var totalFine = _borrowings.Where(b => !b.IsReturned).Sum(b => b.FineAmount);
        lblBorrowSummary.Text = totalFine > 0
            ? $"{_borrowings.Count} transaksi • {activeCount} aktif • {lateCount} telat (Rp {totalFine:N0})"
            : $"{_borrowings.Count} transaksi • {activeCount} aktif • {lateCount} terlambat";

        _suppressBorrowSelectionEvents = true;
        try
        {
            dgvBorrowings.DataSource = null;
            dgvBorrowings.DataSource = filtered;
            dgvBorrowings.ClearSelection();

            _selectedBorrowing = null;
            if (keepSelectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgvBorrowings.Rows)
                {
                    if (row.DataBoundItem is Borrowing b && b.Id == keepSelectedId.Value)
                    {
                        row.Selected = true;
                        _selectedBorrowing = b;
                        break;
                    }
                }
            }
        }
        finally
        {
            _suppressBorrowSelectionEvents = false;
        }

        UpdateBorrowActionState();
    }

    private void HandleBorrowingSelectionChanged()
    {
        if (_suppressBorrowSelectionEvents) return;

        _selectedBorrowing = dgvBorrowings.SelectedRows.Count > 0 &&
                             dgvBorrowings.SelectedRows[0].DataBoundItem is Borrowing b
            ? b
            : null;

        UpdateBorrowActionState();
    }

    private async Task HandleReturnBookAsync()
    {
        if (_isReturningBook) return;
        if (!_api.IsAdmin)
        {
            SetStatus("Masuk sebagai Admin untuk memverifikasi pengembalian buku.", isError: true);
            return;
        }

        if (_selectedBorrowing == null || _selectedBorrowing.IsReturned)
        {
            SetStatus("Pilih transaksi peminjaman yang masih aktif (belum dikembalikan).", isError: true);
            return;
        }

        var borrow = _selectedBorrowing;
        var fineInfo = borrow.FineAmount > 0
            ? $"\n\nPerhatian: Terlambat {borrow.LateDays} hari — Denda: {borrow.FineText}"
            : "\n\nTepat waktu (tidak ada denda).";

        var confirm = MessageBox.Show(
            $"Verifikasi pengembalian buku berikut?\n\nPeminjam: {borrow.UserName}\nBuku: {borrow.BookTitle}\nTenggat: {borrow.DueDate}{fineInfo}",
            "Konfirmasi Pengembalian Buku",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        _isReturningBook = true;
        UpdateBorrowActionState();
        dgvBorrowings.Enabled = false;
        SetStatus($"Memverifikasi pengembalian transaksi #{borrow.Id}...");

        try
        {
            var res = await _api.ReturnBookAsync(borrow.Id);
            if (res.StatusCode == 401)
            {
                HandleUnauthorized(res.Message);
                return;
            }

            if (!res.Success)
            {
                SetStatus(res.Message ?? "Gagal memverifikasi pengembalian buku.", isError: true);
                return;
            }

            await LoadBorrowingsAsync(keepSelectedId: borrow.Id);
            await LoadBooksAsync(keepSelectedId: _selectedBook?.Id);
            SetStatus($"Pengembalian \"{borrow.BookTitle}\" oleh {borrow.UserName} terverifikasi. Stok buku diperbarui.");
        }
        finally
        {
            _isReturningBook = false;
            dgvBorrowings.Enabled = true;
            UpdateBorrowActionState();
        }
    }

    private void HandleBorrowingCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvBorrowings.Rows.Count || e.CellStyle == null) return;
        if (dgvBorrowings.Rows[e.RowIndex].DataBoundItem is not Borrowing borrow) return;

        _boldGridFont ??= new Font(dgvBorrowings.Font, FontStyle.Bold);

        var colName = dgvBorrowings.Columns[e.ColumnIndex].Name;
        if (colName == "colBorrowStatus")
        {
            if (borrow.IsReturned)
            {
                e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70);
                e.CellStyle.Font = _boldGridFont;
            }
            else if (borrow.LateDays > 0)
            {
                e.CellStyle.ForeColor = Color.FromArgb(190, 18, 60);
                e.CellStyle.Font = _boldGridFont;
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(3, 105, 161);
                e.CellStyle.Font = _boldGridFont;
            }
        }
        else if (colName == "colFineText" && borrow.FineAmount > 0)
        {
            e.CellStyle.ForeColor = Color.FromArgb(190, 18, 60);
            e.CellStyle.Font = _boldGridFont;
        }
        else if (colName == "colReturnDate" && string.IsNullOrWhiteSpace(borrow.ReturnDate))
        {
            e.Value = "-";
            e.FormattingApplied = true;
        }
    }

    private void HandleExportBorrowingsCsv()
    {
        if (!_api.IsAdmin)
        {
            SetStatus("Masuk sebagai Admin untuk mengekspor laporan peminjaman.", isError: true);
            return;
        }

        if (_borrowings.Count == 0)
        {
            SetStatus("Tidak ada data peminjaman untuk diekspor.", isError: true);
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Title = "Simpan Laporan Peminjaman (CSV)",
            Filter = "File CSV (*.csv)|*.csv",
            DefaultExt = "csv",
            FileName = $"data_peminjaman_{DateTime.Now:yyyy-MM-dd}.csv"
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("No,Peminjam,Email,Judul Buku,Tanggal Pinjam,Tenggat Waktu,Tanggal Kembali,Status,Hari Terlambat,Denda (Rp)");

            for (var i = 0; i < _borrowings.Count; i++)
            {
                var b = _borrowings[i];
                var statusLabel = b.IsReturned
                    ? "Dikembalikan"
                    : (b.LateDays > 0 ? "Terlambat" : "Sedang Dipinjam");

                var fields = new[]
                {
                    (i + 1).ToString(),
                    EscapeCsv(b.UserName),
                    EscapeCsv(b.UserEmail),
                    EscapeCsv(b.BookTitle),
                    EscapeCsv(string.IsNullOrWhiteSpace(b.BorrowDate) ? "-" : b.BorrowDate),
                    EscapeCsv(string.IsNullOrWhiteSpace(b.DueDate) ? "-" : b.DueDate),
                    EscapeCsv(string.IsNullOrWhiteSpace(b.ReturnDate) ? "-" : b.ReturnDate!),
                    EscapeCsv(statusLabel),
                    b.LateDays.ToString(),
                    b.FineAmount.ToString()
                };

                sb.AppendLine(string.Join(",", fields));
            }

            // UTF-8 dengan BOM agar langsung terbaca rapi di Microsoft Excel
            File.WriteAllText(saveDialog.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            SetStatus($"Laporan {_borrowings.Count} transaksi berhasil diekspor ke {Path.GetFileName(saveDialog.FileName)}.");
        }
        catch (Exception ex)
        {
            SetStatus($"Gagal mengekspor CSV: {ex.Message}", isError: true);
        }
    }

    private static string EscapeCsv(string value)
    {
        var escaped = value.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }

    private void ClearBorrowingsState()
    {
        _borrowings = [];
        _selectedBorrowing = null;
        _suppressBorrowSelectionEvents = true;
        try
        {
            dgvBorrowings.DataSource = null;
        }
        finally
        {
            _suppressBorrowSelectionEvents = false;
        }

        lblBorrowSummary.Text = "0 transaksi • 0 aktif • 0 terlambat";
        UpdateBorrowActionState();
    }

    private void UpdateBorrowActionState()
    {
        var isAdmin = _api.IsAdmin;
        lblBorrowAuthHint.Visible = !isAdmin;
        cmbFilterBorrowStatus.Enabled = isAdmin && !_isReturningBook;
        btnRefreshBorrowings.Enabled = isAdmin && !_isLoadingBorrowings && !_isReturningBook;
        btnExportCsv.Enabled = isAdmin && !_isReturningBook && _borrowings.Count > 0;
        btnReturnBook.Enabled = isAdmin && !_isReturningBook && _selectedBorrowing != null && !_selectedBorrowing.IsReturned;
    }

    // =========================================================================
    // DAFTAR MEMBER / PENGGUNA (KHUSUS ADMIN)
    // =========================================================================

    private async Task LoadMembersAsync()
    {
        if (!_api.IsAdmin)
        {
            ClearMembersState();
            if (tabMain.SelectedTab == tabMembers)
            {
                SetStatus("Masuk sebagai Admin untuk melihat daftar pengguna & member.", isError: true);
            }
            return;
        }

        if (_isLoadingMembers) return;
        _isLoadingMembers = true;
        btnRefreshMembers.Enabled = false;

        try
        {
            SetStatus("Memuat daftar pengguna & member dari server...");
            var res = await _api.GetUsersAsync();
            if (res.StatusCode == 401)
            {
                HandleUnauthorized(res.Message);
                return;
            }

            if (!res.Success || res.Data == null)
            {
                SetStatus(res.Message ?? "Gagal memuat daftar pengguna.", isError: true);
                return;
            }

            _members = res.Data;
            ApplyMemberFilter();

            if (tabMain.SelectedTab == tabMembers)
            {
                SetStatus($"Berhasil memuat {_members.Count} pengguna.");
            }
        }
        finally
        {
            _isLoadingMembers = false;
            UpdateMemberActionState();
        }
    }

    private void ApplyMemberFilter()
    {
        var query = txtSearchMember.Text.Trim();
        var roleFilter = cmbFilterMemberRole.SelectedItem?.ToString() ?? AllRolesLabel;

        var filtered = _members.Where(u =>
        {
            var matchRole = roleFilter == AllRolesLabel ||
                            string.Equals(u.RoleText, roleFilter, StringComparison.OrdinalIgnoreCase);

            var matchQuery = string.IsNullOrWhiteSpace(query) ||
                             u.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                             u.Username.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                             u.Email.Contains(query, StringComparison.OrdinalIgnoreCase);

            return matchRole && matchQuery;
        }).ToList();

        var adminCount = _members.Count(u => u.IsAdmin);
        var memberCount = _members.Count - adminCount;
        lblMembersSummary.Text = $"{_members.Count} pengguna • {adminCount} admin • {memberCount} member";

        dgvMembers.DataSource = null;
        dgvMembers.DataSource = filtered;
        dgvMembers.ClearSelection();
    }

    private void HandleMemberCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvMembers.Rows.Count || e.CellStyle == null) return;
        if (dgvMembers.Rows[e.RowIndex].DataBoundItem is not User user) return;

        _boldGridFont ??= new Font(dgvMembers.Font, FontStyle.Bold);

        var colName = dgvMembers.Columns[e.ColumnIndex].Name;
        if (colName == "colMemberRole")
        {
            e.CellStyle.ForeColor = user.IsAdmin
                ? Color.FromArgb(180, 83, 9)
                : Color.FromArgb(6, 95, 70);
            e.CellStyle.Font = _boldGridFont;
        }
        else if (colName == "colMemberCreated" && string.IsNullOrWhiteSpace(user.CreatedAt))
        {
            e.Value = "-";
            e.FormattingApplied = true;
        }
    }

    private void ClearMembersState()
    {
        _members = [];
        dgvMembers.DataSource = null;
        lblMembersSummary.Text = "0 pengguna • 0 admin • 0 member";
        UpdateMemberActionState();
    }

    private void UpdateMemberActionState()
    {
        var isAdmin = _api.IsAdmin;
        lblMembersAuthHint.Visible = !isAdmin;
        txtSearchMember.Enabled = isAdmin;
        cmbFilterMemberRole.Enabled = isAdmin;
        btnRefreshMembers.Enabled = isAdmin && !_isLoadingMembers;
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
        UpdateBorrowActionState();
        UpdateMemberActionState();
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

        btnUpdate.Enabled = _api.IsAdmin && !_isSubmittingBook && _selectedBook != null;
        btnDelete.Enabled = _api.IsAdmin && !_isSubmittingBook && _selectedBook != null;
    }

    private void SetStatus(string message, bool isError = false)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError
            ? Color.FromArgb(254, 202, 202)
            : Color.FromArgb(226, 232, 240);
    }
}
