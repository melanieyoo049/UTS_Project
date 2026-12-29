namespace PerpustakaanDesktop;

partial class BookFormDialog
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSubtitle = null!;
    private System.Windows.Forms.Label lblModeBadge = null!;

    private System.Windows.Forms.Panel pnlBody = null!;
    private System.Windows.Forms.Panel pnlCoverCard = null!;
    private System.Windows.Forms.Label lblCoverHeading = null!;
    private System.Windows.Forms.PictureBox picCover = null!;
    private System.Windows.Forms.Label lblCoverHint = null!;
    private System.Windows.Forms.Button btnPreviewCover = null!;

    private System.Windows.Forms.Label lblTitleField = null!;
    private System.Windows.Forms.TextBox txtTitle = null!;
    private System.Windows.Forms.Label lblAuthorField = null!;
    private System.Windows.Forms.TextBox txtAuthor = null!;
    private System.Windows.Forms.Label lblCategoryField = null!;
    private System.Windows.Forms.ComboBox cmbCategory = null!;
    private System.Windows.Forms.Label lblStockField = null!;
    private System.Windows.Forms.NumericUpDown numStock = null!;
    private System.Windows.Forms.Label lblCoverUrlField = null!;
    private System.Windows.Forms.TextBox txtCoverUrl = null!;
    private System.Windows.Forms.Label lblDescriptionField = null!;
    private System.Windows.Forms.TextBox txtDescription = null!;
    private System.Windows.Forms.Label lblError = null!;

    private System.Windows.Forms.Panel pnlFooter = null!;
    private System.Windows.Forms.Button btnCancel = null!;
    private System.Windows.Forms.Button btnSave = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        var slate900 = System.Drawing.Color.FromArgb(15, 23, 42);
        var slate700 = System.Drawing.Color.FromArgb(51, 65, 85);
        var slate500 = System.Drawing.Color.FromArgb(100, 116, 139);
        var slate200 = System.Drawing.Color.FromArgb(226, 232, 240);
        var slate100 = System.Drawing.Color.FromArgb(241, 245, 249);
        var slate50 = System.Drawing.Color.FromArgb(248, 250, 252);
        var emerald500 = System.Drawing.Color.FromArgb(16, 185, 129);
        var roseBg = System.Drawing.Color.FromArgb(254, 242, 242);
        var roseText = System.Drawing.Color.FromArgb(185, 28, 28);

        var fontRegular = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        var fontSmall = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        var fontLabel = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
        var fontButton = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        var fontHeading = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);

        // Header
        this.pnlHeader = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 72,
            BackColor = slate900,
            Padding = new System.Windows.Forms.Padding(22, 12, 22, 12)
        };

        this.lblTitle = new System.Windows.Forms.Label
        {
            Text = "Tambah Buku Baru",
            Font = fontHeading,
            ForeColor = System.Drawing.Color.White,
            Location = new System.Drawing.Point(22, 12),
            Size = new System.Drawing.Size(440, 28)
        };

        this.lblSubtitle = new System.Windows.Forms.Label
        {
            Text = "Lengkapi informasi buku lalu simpan ke katalog perpustakaan.",
            Font = fontSmall,
            ForeColor = slate200,
            Location = new System.Drawing.Point(24, 42),
            Size = new System.Drawing.Size(440, 18)
        };

        this.lblModeBadge = new System.Windows.Forms.Label
        {
            Text = "MODE TAMBAH",
            Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
            ForeColor = slate900,
            BackColor = emerald500,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(506, 22),
            Size = new System.Drawing.Size(124, 26)
        };

        this.pnlHeader.Controls.Add(this.lblTitle);
        this.pnlHeader.Controls.Add(this.lblSubtitle);
        this.pnlHeader.Controls.Add(this.lblModeBadge);

        // Footer
        this.pnlFooter = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Bottom,
            Height = 64,
            BackColor = slate50,
            Padding = new System.Windows.Forms.Padding(22, 12, 22, 12)
        };

        var pnlFooterDivider = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 1,
            BackColor = slate200
        };

        this.btnCancel = new System.Windows.Forms.Button
        {
            Text = "Batal",
            Font = fontButton,
            BackColor = System.Drawing.Color.White,
            ForeColor = slate700,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Location = new System.Drawing.Point(344, 14),
            Size = new System.Drawing.Size(112, 36),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnCancel.FlatAppearance.BorderColor = slate200;

        this.btnSave = new System.Windows.Forms.Button
        {
            Text = "Simpan Buku",
            Font = fontButton,
            BackColor = emerald500,
            ForeColor = slate900,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Location = new System.Drawing.Point(466, 14),
            Size = new System.Drawing.Size(164, 36),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnSave.FlatAppearance.BorderSize = 0;

        this.pnlFooter.Controls.Add(this.btnCancel);
        this.pnlFooter.Controls.Add(this.btnSave);
        this.pnlFooter.Controls.Add(pnlFooterDivider);

        // Body
        this.pnlBody = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(22)
        };

        // Left cover preview card
        this.pnlCoverCard = new System.Windows.Forms.Panel
        {
            Location = new System.Drawing.Point(22, 20),
            Size = new System.Drawing.Size(176, 310),
            BackColor = slate50,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        this.lblCoverHeading = new System.Windows.Forms.Label
        {
            Text = "Pratinjau Cover",
            Font = fontLabel,
            ForeColor = slate700,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(8, 12),
            Size = new System.Drawing.Size(158, 20)
        };

        this.picCover = new System.Windows.Forms.PictureBox
        {
            Location = new System.Drawing.Point(16, 38),
            Size = new System.Drawing.Size(142, 198),
            SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom,
            BackColor = slate200,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        this.lblCoverHint = new System.Windows.Forms.Label
        {
            Text = "Isi URL cover untuk melihat gambar buku.",
            Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular),
            ForeColor = slate500,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(8, 240),
            Size = new System.Drawing.Size(158, 28)
        };

        this.btnPreviewCover = new System.Windows.Forms.Button
        {
            Text = "Muat Preview",
            Font = fontSmall,
            BackColor = slate100,
            ForeColor = slate700,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Location = new System.Drawing.Point(16, 272),
            Size = new System.Drawing.Size(142, 28),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnPreviewCover.FlatAppearance.BorderColor = slate200;

        this.pnlCoverCard.Controls.Add(this.lblCoverHeading);
        this.pnlCoverCard.Controls.Add(this.picCover);
        this.pnlCoverCard.Controls.Add(this.lblCoverHint);
        this.pnlCoverCard.Controls.Add(this.btnPreviewCover);

        // Right fields
        int fx = 220;
        int fw = 410;
        int fy = 18;

        this.lblTitleField = new System.Windows.Forms.Label
        {
            Text = "Judul Buku *",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 18)
        };
        fy += 20;

        this.txtTitle = new System.Windows.Forms.TextBox
        {
            Font = fontRegular,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 26),
            PlaceholderText = "Contoh: Filosofi Teras"
        };
        fy += 34;

        this.lblAuthorField = new System.Windows.Forms.Label
        {
            Text = "Penulis / Pengarang *",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 18)
        };
        fy += 20;

        this.txtAuthor = new System.Windows.Forms.TextBox
        {
            Font = fontRegular,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 26),
            PlaceholderText = "Nama lengkap penulis"
        };
        fy += 34;

        this.lblCategoryField = new System.Windows.Forms.Label
        {
            Text = "Kategori *",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(292, 18)
        };

        this.lblStockField = new System.Windows.Forms.Label
        {
            Text = "Stok *",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(fx + 306, fy),
            Size = new System.Drawing.Size(104, 18)
        };
        fy += 20;

        this.cmbCategory = new System.Windows.Forms.ComboBox
        {
            Font = fontRegular,
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(292, 26)
        };

        this.numStock = new System.Windows.Forms.NumericUpDown
        {
            Font = fontRegular,
            Minimum = 0,
            Maximum = 9999,
            Value = 1,
            Location = new System.Drawing.Point(fx + 306, fy),
            Size = new System.Drawing.Size(104, 26)
        };
        fy += 34;

        this.lblCoverUrlField = new System.Windows.Forms.Label
        {
            Text = "URL Cover Buku (Opsional)",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 18)
        };
        fy += 20;

        this.txtCoverUrl = new System.Windows.Forms.TextBox
        {
            Font = fontRegular,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 26),
            PlaceholderText = "https://..."
        };
        fy += 34;

        this.lblDescriptionField = new System.Windows.Forms.Label
        {
            Text = "Sinopsis / Deskripsi",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 18)
        };
        fy += 20;

        this.txtDescription = new System.Windows.Forms.TextBox
        {
            Font = fontRegular,
            Multiline = true,
            ScrollBars = System.Windows.Forms.ScrollBars.Vertical,
            Location = new System.Drawing.Point(fx, fy),
            Size = new System.Drawing.Size(fw, 82),
            PlaceholderText = "Ringkasan singkat isi buku..."
        };
        fy += 92;

        this.lblError = new System.Windows.Forms.Label
        {
            Text = string.Empty,
            Font = fontSmall,
            ForeColor = roseText,
            BackColor = roseBg,
            Padding = new System.Windows.Forms.Padding(8, 5, 8, 5),
            Location = new System.Drawing.Point(22, fy),
            Size = new System.Drawing.Size(608, 36),
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
            Visible = false
        };

        this.pnlBody.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            this.pnlCoverCard,
            this.lblTitleField,
            this.txtTitle,
            this.lblAuthorField,
            this.txtAuthor,
            this.lblCategoryField,
            this.lblStockField,
            this.cmbCategory,
            this.numStock,
            this.lblCoverUrlField,
            this.txtCoverUrl,
            this.lblDescriptionField,
            this.txtDescription,
            this.lblError
        });

        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(654, 526);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Tambah Buku Baru — Perpustakaan Desktop";
        this.AcceptButton = this.btnSave;
        this.CancelButton = this.btnCancel;

        this.Controls.Add(this.pnlBody);
        this.Controls.Add(this.pnlFooter);
        this.Controls.Add(this.pnlHeader);
    }

    #endregion
}
