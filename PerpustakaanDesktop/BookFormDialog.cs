using System.IO;
using PerpustakaanDesktop.Models;
using PerpustakaanDesktop.Services;

namespace PerpustakaanDesktop;

public partial class BookFormDialog : Form
{
    private static readonly HttpClient ImageHttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    private readonly ApiService _api;
    private readonly Book? _editingBook;
    private CancellationTokenSource? _coverCts;
    private bool _isSubmitting;

    public Book? SavedBook { get; private set; }
    public bool SessionExpired { get; private set; }
    public string? SessionExpiredMessage { get; private set; }

    public BookFormDialog(ApiService api, IEnumerable<string> categories, Book? editingBook = null)
    {
        _api = api;
        _editingBook = editingBook;

        InitializeComponent();

        foreach (var category in categories)
        {
            if (!string.IsNullOrWhiteSpace(category))
            {
                cmbCategory.Items.Add(category);
            }
        }

        ApplyMode();

        btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        btnSave.Click += async (_, _) => await HandleSaveAsync();
        btnPreviewCover.Click += async (_, _) => await LoadCoverPreviewAsync(txtCoverUrl.Text);

        FormClosing += (_, _) =>
        {
            CancelPendingCoverLoad();
            ReplaceCoverImage(null);
        };

        Shown += async (_, _) =>
        {
            txtTitle.Focus();
            if (_editingBook != null && !string.IsNullOrWhiteSpace(_editingBook.CoverUrl))
            {
                await LoadCoverPreviewAsync(_editingBook.CoverUrl);
            }
        };
    }

    private void ApplyMode()
    {
        if (_editingBook == null)
        {
            Text = "Tambah Buku Baru — Perpustakaan Desktop";
            lblTitle.Text = "Tambah Buku Baru";
            lblSubtitle.Text = "Lengkapi informasi buku lalu simpan ke katalog perpustakaan.";
            lblModeBadge.Text = "MODE TAMBAH";
            lblModeBadge.BackColor = Color.FromArgb(16, 185, 129);
            lblModeBadge.ForeColor = Color.FromArgb(15, 23, 42);
            btnSave.Text = "+ Simpan Buku";
            btnSave.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.ForeColor = Color.FromArgb(15, 23, 42);
            return;
        }

        Text = $"Edit Buku #{_editingBook.Id} — Perpustakaan Desktop";
        lblTitle.Text = $"Edit Buku #{_editingBook.Id}";
        lblSubtitle.Text = "Perbarui informasi buku yang dipilih lalu simpan perubahan.";
        lblModeBadge.Text = "MODE EDIT";
        lblModeBadge.BackColor = Color.FromArgb(2, 132, 199);
        lblModeBadge.ForeColor = Color.White;
        btnSave.Text = "Simpan Perubahan";
        btnSave.BackColor = Color.FromArgb(2, 132, 199);
        btnSave.ForeColor = Color.White;

        txtTitle.Text = _editingBook.Title;
        txtAuthor.Text = _editingBook.Author;
        cmbCategory.Text = _editingBook.Category;
        numStock.Value = Math.Clamp(_editingBook.Stock, (int)numStock.Minimum, (int)numStock.Maximum);
        txtCoverUrl.Text = _editingBook.CoverUrl ?? string.Empty;
        txtDescription.Text = _editingBook.Description ?? string.Empty;
    }

    private async Task HandleSaveAsync()
    {
        if (_isSubmitting) return;
        HideError();

        if (!TryBuildPayload(out var payload))
        {
            return;
        }

        SetSubmitting(true);

        try
        {
            var res = _editingBook == null
                ? await _api.CreateBookAsync(payload)
                : await _api.UpdateBookAsync(_editingBook.Id, payload);

            if (res.StatusCode == 401)
            {
                SessionExpired = true;
                SessionExpiredMessage = string.IsNullOrWhiteSpace(res.Message)
                    ? "Sesi Admin berakhir. Silakan login kembali."
                    : res.Message;
                DialogResult = DialogResult.Abort;
                Close();
                return;
            }

            if (!res.Success || res.Data == null)
            {
                ShowError(res.Message ?? (_editingBook == null
                    ? "Gagal menambahkan buku baru."
                    : "Gagal memperbarui data buku."));
                return;
            }

            SavedBook = res.Data;
            DialogResult = DialogResult.OK;
            Close();
        }
        finally
        {
            SetSubmitting(false);
        }
    }

    private bool TryBuildPayload(out BookPayload payload)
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
            ShowError("Judul buku wajib diisi.");
            txtTitle.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            ShowError("Penulis / pengarang wajib diisi.");
            txtAuthor.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            ShowError("Kategori buku wajib diisi atau dipilih.");
            cmbCategory.Focus();
            return false;
        }

        if (!string.IsNullOrWhiteSpace(coverUrl) &&
            (!Uri.TryCreate(coverUrl, UriKind.Absolute, out var coverUri) ||
             (coverUri.Scheme != Uri.UriSchemeHttp && coverUri.Scheme != Uri.UriSchemeHttps)))
        {
            ShowError("URL cover harus diawali http:// atau https:// (atau kosongkan).");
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

    private async Task LoadCoverPreviewAsync(string? coverUrl)
    {
        CancelPendingCoverLoad();

        if (string.IsNullOrWhiteSpace(coverUrl))
        {
            ReplaceCoverImage(null);
            lblCoverHint.Text = "Isi URL cover untuk melihat gambar buku.";
            return;
        }

        if (!Uri.TryCreate(coverUrl.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            ReplaceCoverImage(null);
            lblCoverHint.Text = "URL cover harus http:// atau https://";
            return;
        }

        var cts = new CancellationTokenSource();
        _coverCts = cts;
        lblCoverHint.Text = "Memuat gambar cover...";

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
            lblCoverHint.Text = "Preview cover berhasil dimuat.";
        }
        catch
        {
            if (!cts.IsCancellationRequested)
            {
                ReplaceCoverImage(null);
                lblCoverHint.Text = "Gagal memuat gambar dari URL tersebut.";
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

    private void SetSubmitting(bool isSubmitting)
    {
        _isSubmitting = isSubmitting;
        txtTitle.Enabled = !isSubmitting;
        txtAuthor.Enabled = !isSubmitting;
        cmbCategory.Enabled = !isSubmitting;
        numStock.Enabled = !isSubmitting;
        txtCoverUrl.Enabled = !isSubmitting;
        txtDescription.Enabled = !isSubmitting;
        btnPreviewCover.Enabled = !isSubmitting;
        btnCancel.Enabled = !isSubmitting;
        btnSave.Enabled = !isSubmitting;
        btnSave.Text = isSubmitting
            ? "Menyimpan..."
            : (_editingBook == null ? "+ Simpan Buku" : "Simpan Perubahan");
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
