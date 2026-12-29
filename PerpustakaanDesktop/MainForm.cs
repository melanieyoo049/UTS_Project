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

    private readonly ApiService _api;
    private readonly System.Windows.Forms.Timer _searchDebounceTimer = new() { Interval = 300 };

    private List<string> _categories = [];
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
    private bool _isDeletingBook;
    private bool _isReturningBook;
    private CancellationTokenSource? _coverCts;
    private Font? _boldGridFont;

    public bool LogoutRequested { get; private set; }
    public string? LogoutMessage { get; private set; }

    public MainForm(ApiService api)
    {
        _api = api;
        InitializeComponent();

        lblApiEndpoint.Text = $"API: {_api.BaseUrl}";
        lblUserBadge.Text = _api.CurrentUser != null
            ? $"Admin: {_api.CurrentUser.Name}"
            : "Admin";

        WireEvents();
        ResetPreviewPanel();
    }

    private void WireEvents()
    {
        Shown += async (_, _) => await LoadInitialDashboardAsync();
        FormClosing += (_, _) =>
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Dispose();
            CancelPendingCoverLoad();
            ReplaceCoverImage(null);
            _boldGridFont?.Dispose();
        };

        btnLogout.Click += (_, _) => HandleLogout();

        // Katalog: pencarian (debounce), filter kategori, refresh, dan buka form tambah buku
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
        btnRefresh.Click += async (_, _) => await RefreshAllBooksAsync();
        btnOpenAddBook.Click += async (_, _) => await OpenBookDialogAsync(editingBook: null);

        // Seleksi baris tabel -> Preview detail kanan; double-click -> buka dialog Edit Buku
        dgvBooks.SelectionChanged += async (_, _) => await HandleBookSelectionChangedAsync();
        dgvBooks.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (dgvBooks.Rows[e.RowIndex].DataBoundItem is Book book)
            {
                await OpenBookDialogAsync(editingBook: book);
            }
        };

        // Aksi Edit & Hapus dari panel detail kanan
        btnEditBook.Click += async (_, _) =>
        {
            if (_selectedBook != null)
            {
                await OpenBookDialogAsync(editingBook: _selectedBook);
            }
        };
        btnDeleteBook.Click += async (_, _) => await HandleDeleteBookAsync();

        // Tab navigasi & Peminjaman (Admin)
        tabMain.SelectedIndexChanged += async (_, _) =>
        {
            if (tabMain.SelectedTab == tabBorrowings)
            {
                await LoadBorrowingsAsync(keepSelectedId: _selectedBorrowing?.Id);
            }
            else if (tabMain.SelectedTab == tabMembers)
            {
                await LoadMembersAsync();
            }
        };
        cmbFilterBorrowStatus.SelectedIndexChanged += (_, _) => ApplyBorrowingFilter();
        btnRefreshBorrowings.Click += async (_, _) => await LoadBorrowingsAsync(keepSelectedId: _selectedBorrowing?.Id);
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
    // SESI & LOAD AWAL DASHBOARD
    // =========================================================================

    private async Task LoadInitialDashboardAsync()
    {
        await RefreshAllBooksAsync();
        await LoadBorrowingsAsync();
        await LoadMembersAsync();
        SetStatus($"Selamat datang, {_api.CurrentUser?.Name ?? "Admin"}. Semua fitur administrasi aktif.");
    }

    private void HandleLogout()
    {
        LogoutRequested = true;
        LogoutMessage = null;
        _api.ClearSession();
        Close();
    }

    private void HandleUnauthorized(string? serverMessage)
    {
        LogoutRequested = true;
        LogoutMessage = string.IsNullOrWhiteSpace(serverMessage)
            ? "Sesi Admin berakhir. Silakan login kembali."
            : $"{serverMessage} Silakan login kembali.";
        _api.ClearSession();
        Close();
    }

    // =========================================================================
    // BACA DATA KATALOG & KATEGORI (REST API)
    // =========================================================================

    private async Task RefreshAllBooksAsync()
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

        _categories = res.Data;
        var currentFilter = cmbFilterCategory.SelectedItem?.ToString() ?? AllCategoriesLabel;

        _suppressFilterEvents = true;
        try
        {
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add(AllCategoriesLabel);
            foreach (var category in _categories)
            {
                cmbFilterCategory.Items.Add(category);
            }

            var filterIndex = cmbFilterCategory.Items.IndexOf(currentFilter);
            cmbFilterCategory.SelectedIndex = filterIndex >= 0 ? filterIndex : 0;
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
            lblBookCount.Text = $"{_books.Count} judul • {totalStock} stok • klik 2x untuk edit";

            if (string.IsNullOrWhiteSpace(search) && string.IsNullOrWhiteSpace(category))
            {
                lblStatBooks.Text = _books.Count.ToString("N0");
                lblStatStock.Text = totalStock.ToString("N0");
            }
            else if (lblStatBooks.Text == "0")
            {
                lblStatBooks.Text = _books.Count.ToString("N0");
                lblStatStock.Text = totalStock.ToString("N0");
            }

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
                    ResetPreviewPanel();
                }
            }
            else if (_selectedBook != null && !_books.Any(b => b.Id == _selectedBook.Id))
            {
                _selectedBook = null;
                ResetPreviewPanel();
            }

            SetStatus(_books.Count == 0
                ? "Tidak ada buku yang cocok dengan pencarian/filter."
                : $"Berhasil memuat {_books.Count} judul buku.");
        }
        finally
        {
            _isLoadingBooks = false;
            UpdateBookActionState();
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
        UpdateBookActionState();

        lblPreviewIdBadge.Text = $"ID #{book.Id}";
        lblPreviewIdBadge.BackColor = Color.FromArgb(209, 250, 229);
        lblPreviewIdBadge.ForeColor = Color.FromArgb(6, 95, 70);

        lblPreviewTitle.Text = book.Title;
        lblPreviewAuthor.Text = book.Author;
        lblPreviewCategory.Text = book.Category;

        if (book.Stock > 0)
        {
            lblPreviewStock.Text = $"Stok: {book.Stock}";
            lblPreviewStock.BackColor = Color.FromArgb(209, 250, 229);
            lblPreviewStock.ForeColor = Color.FromArgb(6, 95, 70);
        }
        else
        {
            lblPreviewStock.Text = "Stok Habis";
            lblPreviewStock.BackColor = Color.FromArgb(254, 226, 226);
            lblPreviewStock.ForeColor = Color.FromArgb(190, 18, 60);
        }

        txtPreviewDescription.Text = string.IsNullOrWhiteSpace(book.Description)
            ? "Belum ada sinopsis atau deskripsi untuk buku ini."
            : book.Description;

        await LoadCoverPreviewAsync(book.CoverUrl);
    }

    private void ResetPreviewPanel()
    {
        CancelPendingCoverLoad();
        ReplaceCoverImage(null);

        lblPreviewIdBadge.Text = "Belum dipilih";
        lblPreviewIdBadge.BackColor = Color.FromArgb(226, 232, 240);
        lblPreviewIdBadge.ForeColor = Color.FromArgb(71, 85, 105);

        lblPreviewTitle.Text = "Pilih buku di tabel kiri";
        lblPreviewAuthor.Text = "untuk melihat detail lengkapnya.";
        lblPreviewCategory.Text = "Kategori: -";
        lblPreviewStock.Text = "Stok: -";
        lblPreviewStock.BackColor = Color.FromArgb(226, 232, 240);
        lblPreviewStock.ForeColor = Color.FromArgb(51, 65, 85);
        txtPreviewDescription.Text = "Belum ada buku dipilih. Klik salah satu baris buku untuk melihat ringkasan, atau tekan '+ Tambah Buku' untuk menambahkan judul baru.";

        UpdateBookActionState();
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
    // DIALOG TAMBAH / EDIT & HAPUS BUKU
    // =========================================================================

    private async Task OpenBookDialogAsync(Book? editingBook)
    {
        using var dialog = new BookFormDialog(_api, _categories, editingBook);
        var result = dialog.ShowDialog(this);

        if (dialog.SessionExpired)
        {
            HandleUnauthorized(dialog.SessionExpiredMessage);
            return;
        }

        if (result != DialogResult.OK || dialog.SavedBook == null)
        {
            return;
        }

        var saved = dialog.SavedBook;
        await LoadCategoriesAsync();
        await LoadBooksAsync(keepSelectedId: saved.Id);

        SetStatus(editingBook == null
            ? $"Buku \"{saved.Title}\" (ID #{saved.Id}) berhasil ditambahkan."
            : $"Perubahan buku \"{saved.Title}\" (ID #{saved.Id}) berhasil disimpan.");
    }

    private async Task HandleDeleteBookAsync()
    {
        if (_isDeletingBook || _selectedBook == null) return;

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

        _isDeletingBook = true;
        UpdateBookActionState();
        dgvBooks.Enabled = false;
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

            _selectedBook = null;
            ResetPreviewPanel();
            await LoadCategoriesAsync();
            await LoadBooksAsync();
            SetStatus($"Buku \"{targetTitle}\" (ID #{targetId}) berhasil dihapus.");
        }
        finally
        {
            _isDeletingBook = false;
            dgvBooks.Enabled = true;
            UpdateBookActionState();
        }
    }

    private void UpdateBookActionState()
    {
        var hasSelection = _selectedBook != null;
        btnOpenAddBook.Enabled = !_isDeletingBook;
        btnEditBook.Enabled = !_isDeletingBook && hasSelection;
        btnDeleteBook.Enabled = !_isDeletingBook && hasSelection;
    }

    // =========================================================================
    // PEMINJAMAN & PENGEMBALIAN + DENDA (KHUSUS ADMIN)
    // =========================================================================

    private async Task LoadBorrowingsAsync(int? keepSelectedId = null)
    {
        if (_isLoadingBorrowings) return;
        _isLoadingBorrowings = true;
        btnRefreshBorrowings.Enabled = false;

        try
        {
            if (tabMain.SelectedTab == tabBorrowings)
            {
                SetStatus("Memuat transaksi peminjaman dari server...");
            }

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
            UpdateBorrowActionState();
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

        lblStatActiveBorrow.Text = activeCount.ToString("N0");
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

    private void UpdateBorrowActionState()
    {
        cmbFilterBorrowStatus.Enabled = !_isReturningBook;
        btnRefreshBorrowings.Enabled = !_isLoadingBorrowings && !_isReturningBook;
        btnExportCsv.Enabled = !_isReturningBook && _borrowings.Count > 0;
        btnReturnBook.Enabled = !_isReturningBook && _selectedBorrowing != null && !_selectedBorrowing.IsReturned;
    }

    // =========================================================================
    // DAFTAR MEMBER / PENGGUNA (KHUSUS ADMIN)
    // =========================================================================

    private async Task LoadMembersAsync()
    {
        if (_isLoadingMembers) return;
        _isLoadingMembers = true;
        btnRefreshMembers.Enabled = false;

        try
        {
            if (tabMain.SelectedTab == tabMembers)
            {
                SetStatus("Memuat daftar pengguna & member dari server...");
            }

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
            btnRefreshMembers.Enabled = true;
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

        lblStatMembers.Text = _members.Count.ToString("N0");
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

    // =========================================================================
    // HELPER STATUS
    // =========================================================================

    private void SetStatus(string message, bool isError = false)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError
            ? Color.FromArgb(254, 202, 202)
            : Color.FromArgb(226, 232, 240);
    }
}
