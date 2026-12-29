namespace PerpustakaanDesktop;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    // Header & Inline Auth
    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblAppTitle = null!;
    private System.Windows.Forms.Label lblAppSubtitle = null!;
    private System.Windows.Forms.Panel pnlLoginInline = null!;
    private System.Windows.Forms.Label lblUsername = null!;
    private System.Windows.Forms.TextBox txtUsername = null!;
    private System.Windows.Forms.Label lblPassword = null!;
    private System.Windows.Forms.TextBox txtPassword = null!;
    private System.Windows.Forms.Button btnLogin = null!;
    private System.Windows.Forms.Panel pnlSessionInline = null!;
    private System.Windows.Forms.Label lblUserBadge = null!;
    private System.Windows.Forms.Button btnLogout = null!;

    // Tab Navigasi Utama
    private System.Windows.Forms.TabControl tabMain = null!;
    private System.Windows.Forms.TabPage tabCatalog = null!;
    private System.Windows.Forms.TabPage tabBorrowings = null!;
    private System.Windows.Forms.TabPage tabMembers = null!;

    // Tab 3: Daftar Member / Pengguna (Admin)
    private System.Windows.Forms.Panel pnlMembersCard = null!;
    private System.Windows.Forms.Label lblMembersHeading = null!;
    private System.Windows.Forms.Label lblMembersSummary = null!;
    private System.Windows.Forms.Label lblMembersAuthHint = null!;
    private System.Windows.Forms.Panel pnlMembersToolbar = null!;
    private System.Windows.Forms.TextBox txtSearchMember = null!;
    private System.Windows.Forms.ComboBox cmbFilterMemberRole = null!;
    private System.Windows.Forms.Button btnRefreshMembers = null!;
    private System.Windows.Forms.DataGridView dgvMembers = null!;

    // Tab 2: Peminjaman & Pengembalian (Admin)
    private System.Windows.Forms.Panel pnlBorrowCard = null!;
    private System.Windows.Forms.Label lblBorrowHeading = null!;
    private System.Windows.Forms.Label lblBorrowSummary = null!;
    private System.Windows.Forms.Label lblBorrowAuthHint = null!;
    private System.Windows.Forms.Panel pnlBorrowToolbar = null!;
    private System.Windows.Forms.ComboBox cmbFilterBorrowStatus = null!;
    private System.Windows.Forms.Button btnRefreshBorrowings = null!;
    private System.Windows.Forms.Button btnExportCsv = null!;
    private System.Windows.Forms.Button btnReturnBook = null!;
    private System.Windows.Forms.DataGridView dgvBorrowings = null!;

    // Main Single-Screen Workspace (Master Left | Detail+Form Right)
    private System.Windows.Forms.TableLayoutPanel tlpWorkspace = null!;

    // Left Panel: Master Catalog Table
    private System.Windows.Forms.Panel pnlMasterCard = null!;
    private System.Windows.Forms.Label lblCatalogHeading = null!;
    private System.Windows.Forms.Label lblBookCount = null!;
    private System.Windows.Forms.Panel pnlToolbar = null!;
    private System.Windows.Forms.TextBox txtSearch = null!;
    private System.Windows.Forms.ComboBox cmbFilterCategory = null!;
    private System.Windows.Forms.Button btnRefresh = null!;
    private System.Windows.Forms.DataGridView dgvBooks = null!;

    // Right Panel: Detail Preview & Inline CRUD Form
    private System.Windows.Forms.Panel pnlDetailCard = null!;
    private System.Windows.Forms.Panel pnlDetailScroll = null!;
    private System.Windows.Forms.Label lblDetailHeading = null!;
    private System.Windows.Forms.Label lblModeBadge = null!;
    private System.Windows.Forms.Panel pnlPreviewBox = null!;
    private System.Windows.Forms.PictureBox picCover = null!;
    private System.Windows.Forms.Label lblPreviewId = null!;
    private System.Windows.Forms.Label lblPreviewTitle = null!;
    private System.Windows.Forms.Label lblPreviewMeta = null!;
    private System.Windows.Forms.Label lblPreviewStock = null!;

    private System.Windows.Forms.Label lblTitleField = null!;
    private System.Windows.Forms.TextBox txtTitle = null!;
    private System.Windows.Forms.Label lblAuthorField = null!;
    private System.Windows.Forms.TextBox txtAuthor = null!;
    private System.Windows.Forms.Label lblCategoryField = null!;
    private System.Windows.Forms.ComboBox cmbCategory = null!;
    private System.Windows.Forms.Label lblStockField = null!;
    private System.Windows.Forms.NumericUpDown numStock = null!;
    private System.Windows.Forms.Label lblCoverField = null!;
    private System.Windows.Forms.TextBox txtCoverUrl = null!;
    private System.Windows.Forms.Label lblDescriptionField = null!;
    private System.Windows.Forms.TextBox txtDescription = null!;

    private System.Windows.Forms.Panel pnlActions = null!;
    private System.Windows.Forms.Button btnAdd = null!;
    private System.Windows.Forms.Button btnUpdate = null!;
    private System.Windows.Forms.Button btnDelete = null!;
    private System.Windows.Forms.Button btnClear = null!;
    private System.Windows.Forms.Label lblAuthHint = null!;

    // Bottom Status Bar
    private System.Windows.Forms.Panel pnlStatusBar = null!;
    private System.Windows.Forms.Label lblStatus = null!;
    private System.Windows.Forms.Label lblApiEndpoint = null!;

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

        // Colors matching Perpustakaan theme (Slate + Emerald)
        var slate900 = System.Drawing.Color.FromArgb(15, 23, 42);
        var slate800 = System.Drawing.Color.FromArgb(30, 41, 59);
        var slate700 = System.Drawing.Color.FromArgb(51, 65, 85);
        var slate600 = System.Drawing.Color.FromArgb(71, 85, 105);
        var slate500 = System.Drawing.Color.FromArgb(100, 116, 139);
        var slate200 = System.Drawing.Color.FromArgb(226, 232, 240);
        var slate100 = System.Drawing.Color.FromArgb(241, 245, 249);
        var emerald500 = System.Drawing.Color.FromArgb(16, 185, 129);
        var sky600 = System.Drawing.Color.FromArgb(2, 132, 199);
        var rose600 = System.Drawing.Color.FromArgb(225, 29, 72);
        var amber400 = System.Drawing.Color.FromArgb(251, 191, 36);

        var fontRegular = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        var fontSmall = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        var fontLabel = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        var fontButton = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        var fontSection = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        var fontTitle = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);

        // =====================================================================
        // HEADER BAR (Title + Inline Login/Session — NO Pop-up Form)
        // =====================================================================
        this.pnlHeader = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 74,
            BackColor = slate900,
            Padding = new System.Windows.Forms.Padding(20, 8, 20, 8)
        };

        var tlpHeader = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = System.Drawing.Color.Transparent,
            Margin = new System.Windows.Forms.Padding(0)
        };
        tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 500F));
        tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        var pnlBrand = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.Transparent
        };

        this.lblAppTitle = new System.Windows.Forms.Label
        {
            Text = "Perpustakaan Desktop",
            ForeColor = System.Drawing.Color.White,
            Font = fontTitle,
            AutoSize = true,
            Location = new System.Drawing.Point(0, 4)
        };

        this.lblAppSubtitle = new System.Windows.Forms.Label
        {
            Text = "Single-Screen Workspace • REST API Client",
            ForeColor = emerald500,
            Font = fontSmall,
            AutoSize = true,
            Location = new System.Drawing.Point(2, 33)
        };

        pnlBrand.Controls.Add(this.lblAppTitle);
        pnlBrand.Controls.Add(this.lblAppSubtitle);

        var pnlAuthHost = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.Transparent
        };

        this.pnlLoginInline = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.Transparent
        };

        this.lblUsername = new System.Windows.Forms.Label
        {
            Text = "Username / Email",
            ForeColor = slate200,
            Font = fontSmall,
            AutoSize = true,
            Location = new System.Drawing.Point(6, 2)
        };

        this.txtUsername = new System.Windows.Forms.TextBox
        {
            Location = new System.Drawing.Point(6, 21),
            Size = new System.Drawing.Size(180, 25),
            Font = fontRegular,
            PlaceholderText = "admin"
        };

        this.lblPassword = new System.Windows.Forms.Label
        {
            Text = "Password",
            ForeColor = slate200,
            Font = fontSmall,
            AutoSize = true,
            Location = new System.Drawing.Point(196, 2)
        };

        this.txtPassword = new System.Windows.Forms.TextBox
        {
            Location = new System.Drawing.Point(196, 21),
            Size = new System.Drawing.Size(172, 25),
            Font = fontRegular,
            UseSystemPasswordChar = true,
            PlaceholderText = "••••••••"
        };

        this.btnLogin = new System.Windows.Forms.Button
        {
            Text = "Masuk Admin",
            Location = new System.Drawing.Point(378, 19),
            Size = new System.Drawing.Size(116, 29),
            BackColor = emerald500,
            ForeColor = slate900,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnLogin.FlatAppearance.BorderSize = 0;

        this.pnlLoginInline.Controls.Add(this.lblUsername);
        this.pnlLoginInline.Controls.Add(this.txtUsername);
        this.pnlLoginInline.Controls.Add(this.lblPassword);
        this.pnlLoginInline.Controls.Add(this.txtPassword);
        this.pnlLoginInline.Controls.Add(this.btnLogin);

        this.pnlSessionInline = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.Transparent,
            Visible = false
        };

        this.lblUserBadge = new System.Windows.Forms.Label
        {
            Text = "Admin: -",
            ForeColor = amber400,
            BackColor = slate800,
            Font = fontButton,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(128, 12),
            Size = new System.Drawing.Size(262, 32)
        };

        this.btnLogout = new System.Windows.Forms.Button
        {
            Text = "Keluar",
            Location = new System.Drawing.Point(400, 12),
            Size = new System.Drawing.Size(94, 32),
            BackColor = slate700,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnLogout.FlatAppearance.BorderSize = 0;

        this.pnlSessionInline.Controls.Add(this.lblUserBadge);
        this.pnlSessionInline.Controls.Add(this.btnLogout);

        pnlAuthHost.Controls.Add(this.pnlLoginInline);
        pnlAuthHost.Controls.Add(this.pnlSessionInline);

        tlpHeader.Controls.Add(pnlBrand, 0, 0);
        tlpHeader.Controls.Add(pnlAuthHost, 1, 0);
        this.pnlHeader.Controls.Add(tlpHeader);

        // =====================================================================
        // BOTTOM STATUS BAR
        // =====================================================================
        this.pnlStatusBar = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Bottom,
            Height = 32,
            BackColor = slate900,
            Padding = new System.Windows.Forms.Padding(16, 6, 16, 6)
        };

        this.lblStatus = new System.Windows.Forms.Label
        {
            Text = "Siap digunakan. Masuk sebagai Admin untuk menambah, mengubah, atau menghapus buku.",
            ForeColor = slate200,
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Fill,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.lblApiEndpoint = new System.Windows.Forms.Label
        {
            Text = "API: http://localhost:3000/api",
            ForeColor = slate500,
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Right,
            Width = 260,
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        this.pnlStatusBar.Controls.Add(this.lblStatus);
        this.pnlStatusBar.Controls.Add(this.lblApiEndpoint);

        // =====================================================================
        // WORKSPACE (2 Columns: Left Master Table | Right Detail + CRUD Form)
        // =====================================================================
        this.tlpWorkspace = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = slate100,
            Padding = new System.Windows.Forms.Padding(16)
        };
        this.tlpWorkspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpWorkspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 444F));
        this.tlpWorkspace.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        // ---------------------------------------------------------------------
        // LEFT: MASTER CATALOG CARD
        // ---------------------------------------------------------------------
        this.pnlMasterCard = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Margin = new System.Windows.Forms.Padding(0, 0, 12, 0),
            Padding = new System.Windows.Forms.Padding(16),
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        var pnlMasterHeader = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 32
        };

        this.lblCatalogHeading = new System.Windows.Forms.Label
        {
            Text = "Katalog Buku Perpustakaan",
            ForeColor = slate900,
            Font = fontSection,
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 280,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.lblBookCount = new System.Windows.Forms.Label
        {
            Text = "0 judul • 0 stok",
            ForeColor = slate500,
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Right,
            Width = 220,
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        pnlMasterHeader.Controls.Add(this.lblCatalogHeading);
        pnlMasterHeader.Controls.Add(this.lblBookCount);

        this.pnlToolbar = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 46,
            Padding = new System.Windows.Forms.Padding(0, 8, 0, 8)
        };

        var tlpToolbar = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1
        };
        tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
        tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
        tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
        tlpToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        this.txtSearch = new System.Windows.Forms.TextBox
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            Font = fontRegular,
            Margin = new System.Windows.Forms.Padding(0, 2, 8, 0),
            PlaceholderText = "Cari judul atau penulis..."
        };

        this.cmbFilterCategory = new System.Windows.Forms.ComboBox
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            Font = fontRegular,
            Margin = new System.Windows.Forms.Padding(0, 1, 8, 0)
        };
        this.cmbFilterCategory.Items.Add("Semua Kategori");
        this.cmbFilterCategory.SelectedIndex = 0;

        this.btnRefresh = new System.Windows.Forms.Button
        {
            Text = "Segarkan",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = slate800,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(0),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnRefresh.FlatAppearance.BorderSize = 0;

        tlpToolbar.Controls.Add(this.txtSearch, 0, 0);
        tlpToolbar.Controls.Add(this.cmbFilterCategory, 1, 0);
        tlpToolbar.Controls.Add(this.btnRefresh, 2, 0);
        this.pnlToolbar.Controls.Add(tlpToolbar);

        this.dgvBooks = new System.Windows.Forms.DataGridView
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = System.Drawing.Color.White,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
            CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeight = 36,
            ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            EnableHeadersVisualStyles = false,
            GridColor = slate200,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        };
        this.dgvBooks.RowTemplate.Height = 34;

        this.dgvBooks.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = slate800,
            ForeColor = System.Drawing.Color.White,
            Font = fontLabel,
            SelectionBackColor = slate800,
            SelectionForeColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvBooks.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = System.Drawing.Color.White,
            ForeColor = slate900,
            Font = fontRegular,
            SelectionBackColor = System.Drawing.Color.FromArgb(209, 250, 229),
            SelectionForeColor = slate900,
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvBooks.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        };

        var colId = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            FillWeight = 12F,
            MinimumWidth = 45
        };
        var colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colTitle",
            HeaderText = "Judul Buku",
            DataPropertyName = "Title",
            FillWeight = 36F
        };
        var colAuthor = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colAuthor",
            HeaderText = "Penulis",
            DataPropertyName = "Author",
            FillWeight = 22F
        };
        var colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colCategory",
            HeaderText = "Kategori",
            DataPropertyName = "Category",
            FillWeight = 20F
        };
        var colStock = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colStock",
            HeaderText = "Stok",
            DataPropertyName = "Stock",
            FillWeight = 10F,
            MinimumWidth = 52
        };
        colStock.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        colStock.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

        this.dgvBooks.Columns.AddRange(colId, colTitle, colAuthor, colCategory, colStock);

        // Add in reverse docking order so Fill occupies remaining space below Top panels
        this.pnlMasterCard.Controls.Add(this.dgvBooks);
        this.pnlMasterCard.Controls.Add(this.pnlToolbar);
        this.pnlMasterCard.Controls.Add(pnlMasterHeader);

        // ---------------------------------------------------------------------
        // RIGHT: DETAIL PREVIEW + INLINE CRUD FORM CARD
        // ---------------------------------------------------------------------
        this.pnlDetailCard = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Margin = new System.Windows.Forms.Padding(0),
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        this.pnlDetailScroll = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            AutoScroll = true,
            Padding = new System.Windows.Forms.Padding(16)
        };

        int w = 392;
        int y = 10;

        this.lblDetailHeading = new System.Windows.Forms.Label
        {
            Text = "Detail & Form Buku",
            UseMnemonic = false,
            ForeColor = slate900,
            Font = fontSection,
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(230, 24)
        };

        this.lblModeBadge = new System.Windows.Forms.Label
        {
            Text = "Mode Tambah",
            ForeColor = System.Drawing.Color.FromArgb(6, 95, 70),
            BackColor = System.Drawing.Color.FromArgb(209, 250, 229),
            Font = fontSmall,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(282, y + 1),
            Size = new System.Drawing.Size(126, 22)
        };
        y += 30;

        // Detail Preview Box (PictureBox + Summary)
        this.pnlPreviewBox = new System.Windows.Forms.Panel
        {
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 102),
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252),
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        this.picCover = new System.Windows.Forms.PictureBox
        {
            Location = new System.Drawing.Point(8, 8),
            Size = new System.Drawing.Size(64, 84),
            SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom,
            BackColor = slate200,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        this.lblPreviewId = new System.Windows.Forms.Label
        {
            Text = "ID: Belum dipilih",
            ForeColor = slate500,
            Font = fontSmall,
            Location = new System.Drawing.Point(82, 8),
            Size = new System.Drawing.Size(298, 17)
        };

        this.lblPreviewTitle = new System.Windows.Forms.Label
        {
            Text = "Pilih buku di tabel kiri",
            ForeColor = slate900,
            Font = fontButton,
            Location = new System.Drawing.Point(82, 26),
            Size = new System.Drawing.Size(298, 30)
        };

        this.lblPreviewMeta = new System.Windows.Forms.Label
        {
            Text = "atau isi form untuk menambah buku baru.",
            ForeColor = slate600,
            Font = fontSmall,
            Location = new System.Drawing.Point(82, 57),
            Size = new System.Drawing.Size(298, 18)
        };

        this.lblPreviewStock = new System.Windows.Forms.Label
        {
            Text = "Stok: -",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(82, 76),
            Size = new System.Drawing.Size(298, 18)
        };

        this.pnlPreviewBox.Controls.Add(this.picCover);
        this.pnlPreviewBox.Controls.Add(this.lblPreviewId);
        this.pnlPreviewBox.Controls.Add(this.lblPreviewTitle);
        this.pnlPreviewBox.Controls.Add(this.lblPreviewMeta);
        this.pnlPreviewBox.Controls.Add(this.lblPreviewStock);
        y += 110;

        // Form Fields
        this.lblTitleField = new System.Windows.Forms.Label
        {
            Text = "Judul Buku *",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 16)
        };
        y += 17;

        this.txtTitle = new System.Windows.Forms.TextBox
        {
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 24),
            Font = fontRegular,
            PlaceholderText = "Contoh: Filosofi Teras"
        };
        y += 29;

        this.lblAuthorField = new System.Windows.Forms.Label
        {
            Text = "Penulis / Pengarang *",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 16)
        };
        y += 17;

        this.txtAuthor = new System.Windows.Forms.TextBox
        {
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 24),
            Font = fontRegular,
            PlaceholderText = "Nama penulis"
        };
        y += 29;

        // Category + Stock side by side
        this.lblCategoryField = new System.Windows.Forms.Label
        {
            Text = "Kategori *",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(280, 16)
        };

        this.lblStockField = new System.Windows.Forms.Label
        {
            Text = "Stok *",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(310, y),
            Size = new System.Drawing.Size(98, 16)
        };
        y += 17;

        this.cmbCategory = new System.Windows.Forms.ComboBox
        {
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(282, 24),
            Font = fontRegular,
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        };

        this.numStock = new System.Windows.Forms.NumericUpDown
        {
            Location = new System.Drawing.Point(310, y),
            Size = new System.Drawing.Size(98, 24),
            Font = fontRegular,
            Minimum = 0,
            Maximum = 9999,
            Value = 1
        };
        y += 29;

        this.lblCoverField = new System.Windows.Forms.Label
        {
            Text = "URL Cover Buku (Opsional)",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 16)
        };
        y += 17;

        this.txtCoverUrl = new System.Windows.Forms.TextBox
        {
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 24),
            Font = fontRegular,
            PlaceholderText = "https://..."
        };
        y += 29;

        this.lblDescriptionField = new System.Windows.Forms.Label
        {
            Text = "Sinopsis / Deskripsi",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 16)
        };
        y += 17;

        this.txtDescription = new System.Windows.Forms.TextBox
        {
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 56),
            Font = fontRegular,
            Multiline = true,
            ScrollBars = System.Windows.Forms.ScrollBars.Vertical,
            PlaceholderText = "Ringkasan singkat isi buku..."
        };
        y += 64;

        // Action Buttons (2x2 Grid)
        this.pnlActions = new System.Windows.Forms.Panel
        {
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 72)
        };

        this.btnAdd = new System.Windows.Forms.Button
        {
            Text = "+ Tambah Buku",
            Location = new System.Drawing.Point(0, 0),
            Size = new System.Drawing.Size(191, 33),
            BackColor = emerald500,
            ForeColor = slate900,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnAdd.FlatAppearance.BorderSize = 0;

        this.btnUpdate = new System.Windows.Forms.Button
        {
            Text = "Simpan Update",
            Location = new System.Drawing.Point(201, 0),
            Size = new System.Drawing.Size(191, 33),
            BackColor = sky600,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnUpdate.FlatAppearance.BorderSize = 0;

        this.btnDelete = new System.Windows.Forms.Button
        {
            Text = "Hapus Buku",
            Location = new System.Drawing.Point(0, 39),
            Size = new System.Drawing.Size(191, 33),
            BackColor = rose600,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnDelete.FlatAppearance.BorderSize = 0;

        this.btnClear = new System.Windows.Forms.Button
        {
            Text = "Bersihkan Form",
            Location = new System.Drawing.Point(201, 39),
            Size = new System.Drawing.Size(191, 33),
            BackColor = slate600,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnClear.FlatAppearance.BorderSize = 0;

        this.pnlActions.Controls.Add(this.btnAdd);
        this.pnlActions.Controls.Add(this.btnUpdate);
        this.pnlActions.Controls.Add(this.btnDelete);
        this.pnlActions.Controls.Add(this.btnClear);
        y += 78;

        this.lblAuthHint = new System.Windows.Forms.Label
        {
            Text = "⚠ Masuk sebagai Admin di bar atas untuk mengaktifkan Tambah, Update, dan Hapus.",
            ForeColor = System.Drawing.Color.FromArgb(180, 83, 9),
            Font = fontSmall,
            Location = new System.Drawing.Point(16, y),
            Size = new System.Drawing.Size(w, 30)
        };

        this.pnlDetailScroll.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            this.lblDetailHeading,
            this.lblModeBadge,
            this.pnlPreviewBox,
            this.lblTitleField,
            this.txtTitle,
            this.lblAuthorField,
            this.txtAuthor,
            this.lblCategoryField,
            this.lblStockField,
            this.cmbCategory,
            this.numStock,
            this.lblCoverField,
            this.txtCoverUrl,
            this.lblDescriptionField,
            this.txtDescription,
            this.pnlActions,
            this.lblAuthHint
        });

        this.pnlDetailCard.Controls.Add(this.pnlDetailScroll);

        // Assemble Workspace
        this.tlpWorkspace.Controls.Add(this.pnlMasterCard, 0, 0);
        this.tlpWorkspace.Controls.Add(this.pnlDetailCard, 1, 0);

        // =====================================================================
        // TAB 2: PEMINJAMAN & PENGEMBALIAN (ADMIN)
        // =====================================================================
        this.pnlBorrowCard = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(16),
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        var pnlBorrowHeader = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 32
        };

        this.lblBorrowHeading = new System.Windows.Forms.Label
        {
            Text = "Transaksi Peminjaman & Pengembalian",
            UseMnemonic = false,
            ForeColor = slate900,
            Font = fontSection,
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 380,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.lblBorrowSummary = new System.Windows.Forms.Label
        {
            Text = "0 transaksi • 0 aktif • 0 terlambat",
            ForeColor = slate500,
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Right,
            Width = 340,
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        pnlBorrowHeader.Controls.Add(this.lblBorrowHeading);
        pnlBorrowHeader.Controls.Add(this.lblBorrowSummary);

        this.lblBorrowAuthHint = new System.Windows.Forms.Label
        {
            Text = "⚠ Masuk sebagai Admin di bar atas untuk melihat transaksi peminjaman dan memverifikasi pengembalian.",
            ForeColor = System.Drawing.Color.FromArgb(180, 83, 9),
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 24,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.pnlBorrowToolbar = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 46,
            Padding = new System.Windows.Forms.Padding(0, 6, 0, 8)
        };

        var tlpBorrowToolbar = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1
        };
        tlpBorrowToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
        tlpBorrowToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tlpBorrowToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116F));
        tlpBorrowToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
        tlpBorrowToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
        tlpBorrowToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        this.cmbFilterBorrowStatus = new System.Windows.Forms.ComboBox
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            Font = fontRegular,
            Margin = new System.Windows.Forms.Padding(0, 2, 8, 0)
        };
        this.cmbFilterBorrowStatus.Items.AddRange(new object[]
        {
            "Semua Status",
            "Dipinjam",
            "Terlambat",
            "Dikembalikan"
        });
        this.cmbFilterBorrowStatus.SelectedIndex = 0;

        var pnlBorrowSpacer = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill
        };

        this.btnRefreshBorrowings = new System.Windows.Forms.Button
        {
            Text = "Segarkan",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = slate800,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(0, 0, 8, 0),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnRefreshBorrowings.FlatAppearance.BorderSize = 0;

        this.btnExportCsv = new System.Windows.Forms.Button
        {
            Text = "Ekspor CSV",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = sky600,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(0, 0, 8, 0),
            Cursor = System.Windows.Forms.Cursors.Hand,
            Enabled = false
        };
        this.btnExportCsv.FlatAppearance.BorderSize = 0;

        this.btnReturnBook = new System.Windows.Forms.Button
        {
            Text = "Verifikasi Pengembalian",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = emerald500,
            ForeColor = slate900,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(0),
            Cursor = System.Windows.Forms.Cursors.Hand,
            Enabled = false
        };
        this.btnReturnBook.FlatAppearance.BorderSize = 0;

        tlpBorrowToolbar.Controls.Add(this.cmbFilterBorrowStatus, 0, 0);
        tlpBorrowToolbar.Controls.Add(pnlBorrowSpacer, 1, 0);
        tlpBorrowToolbar.Controls.Add(this.btnRefreshBorrowings, 2, 0);
        tlpBorrowToolbar.Controls.Add(this.btnExportCsv, 3, 0);
        tlpBorrowToolbar.Controls.Add(this.btnReturnBook, 4, 0);
        this.pnlBorrowToolbar.Controls.Add(tlpBorrowToolbar);

        this.dgvBorrowings = new System.Windows.Forms.DataGridView
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = System.Drawing.Color.White,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
            CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeight = 36,
            ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            EnableHeadersVisualStyles = false,
            GridColor = slate200,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        };
        this.dgvBorrowings.RowTemplate.Height = 34;

        this.dgvBorrowings.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = slate800,
            ForeColor = System.Drawing.Color.White,
            Font = fontLabel,
            SelectionBackColor = slate800,
            SelectionForeColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvBorrowings.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = System.Drawing.Color.White,
            ForeColor = slate900,
            Font = fontRegular,
            SelectionBackColor = System.Drawing.Color.FromArgb(209, 250, 229),
            SelectionForeColor = slate900,
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvBorrowings.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        };

        var colBorrowId = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colBorrowId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            FillWeight = 6F,
            MinimumWidth = 42
        };
        var colBorrowUser = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colBorrowUser",
            HeaderText = "Peminjam",
            DataPropertyName = "UserName",
            FillWeight = 16F
        };
        var colBorrowBook = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colBorrowBook",
            HeaderText = "Judul Buku",
            DataPropertyName = "BookTitle",
            FillWeight = 24F
        };
        var colBorrowDate = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colBorrowDate",
            HeaderText = "Tgl Pinjam",
            DataPropertyName = "BorrowDate",
            FillWeight = 10F
        };
        var colDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colDueDate",
            HeaderText = "Tenggat",
            DataPropertyName = "DueDate",
            FillWeight = 10F
        };
        var colReturnDate = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colReturnDate",
            HeaderText = "Tgl Kembali",
            DataPropertyName = "ReturnDate",
            FillWeight = 10F
        };
        var colBorrowStatus = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colBorrowStatus",
            HeaderText = "Status",
            DataPropertyName = "StatusText",
            FillWeight = 10F
        };
        colBorrowStatus.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        colBorrowStatus.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

        var colLateDays = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colLateDays",
            HeaderText = "Telat (hr)",
            DataPropertyName = "LateDays",
            FillWeight = 7F,
            MinimumWidth = 62
        };
        colLateDays.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        colLateDays.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

        var colFineText = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colFineText",
            HeaderText = "Denda",
            DataPropertyName = "FineText",
            FillWeight = 11F,
            MinimumWidth = 86
        };
        colFineText.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        colFineText.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;

        this.dgvBorrowings.Columns.AddRange(
            colBorrowId,
            colBorrowUser,
            colBorrowBook,
            colBorrowDate,
            colDueDate,
            colReturnDate,
            colBorrowStatus,
            colLateDays,
            colFineText);

        // Reverse docking order so Fill occupies space below Top controls
        this.pnlBorrowCard.Controls.Add(this.dgvBorrowings);
        this.pnlBorrowCard.Controls.Add(this.pnlBorrowToolbar);
        this.pnlBorrowCard.Controls.Add(this.lblBorrowAuthHint);
        this.pnlBorrowCard.Controls.Add(pnlBorrowHeader);

        // =====================================================================
        // TAB 3: DAFTAR MEMBER / PENGGUNA (ADMIN)
        // =====================================================================
        this.pnlMembersCard = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(16),
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        var pnlMembersHeader = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 32
        };

        this.lblMembersHeading = new System.Windows.Forms.Label
        {
            Text = "Daftar Pengguna & Member",
            UseMnemonic = false,
            ForeColor = slate900,
            Font = fontSection,
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 320,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.lblMembersSummary = new System.Windows.Forms.Label
        {
            Text = "0 pengguna • 0 admin • 0 member",
            ForeColor = slate500,
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Right,
            Width = 320,
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        pnlMembersHeader.Controls.Add(this.lblMembersHeading);
        pnlMembersHeader.Controls.Add(this.lblMembersSummary);

        this.lblMembersAuthHint = new System.Windows.Forms.Label
        {
            Text = "⚠ Masuk sebagai Admin di bar atas untuk melihat daftar pengguna & member.",
            ForeColor = System.Drawing.Color.FromArgb(180, 83, 9),
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 24,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.pnlMembersToolbar = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 46,
            Padding = new System.Windows.Forms.Padding(0, 6, 0, 8)
        };

        var tlpMembersToolbar = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1
        };
        tlpMembersToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 320F));
        tlpMembersToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
        tlpMembersToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tlpMembersToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116F));
        tlpMembersToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        this.txtSearchMember = new System.Windows.Forms.TextBox
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            Font = fontRegular,
            Margin = new System.Windows.Forms.Padding(0, 3, 8, 0),
            PlaceholderText = "Cari nama, username, atau email..."
        };

        this.cmbFilterMemberRole = new System.Windows.Forms.ComboBox
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            Font = fontRegular,
            Margin = new System.Windows.Forms.Padding(0, 2, 8, 0)
        };
        this.cmbFilterMemberRole.Items.AddRange(new object[]
        {
            "Semua Peran",
            "Admin",
            "Member"
        });
        this.cmbFilterMemberRole.SelectedIndex = 0;

        var pnlMembersSpacer = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill
        };

        this.btnRefreshMembers = new System.Windows.Forms.Button
        {
            Text = "Segarkan",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = slate800,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(0),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnRefreshMembers.FlatAppearance.BorderSize = 0;

        tlpMembersToolbar.Controls.Add(this.txtSearchMember, 0, 0);
        tlpMembersToolbar.Controls.Add(this.cmbFilterMemberRole, 1, 0);
        tlpMembersToolbar.Controls.Add(pnlMembersSpacer, 2, 0);
        tlpMembersToolbar.Controls.Add(this.btnRefreshMembers, 3, 0);
        this.pnlMembersToolbar.Controls.Add(tlpMembersToolbar);

        this.dgvMembers = new System.Windows.Forms.DataGridView
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = System.Drawing.Color.White,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
            CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeight = 36,
            ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            EnableHeadersVisualStyles = false,
            GridColor = slate200,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        };
        this.dgvMembers.RowTemplate.Height = 34;

        this.dgvMembers.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = slate800,
            ForeColor = System.Drawing.Color.White,
            Font = fontLabel,
            SelectionBackColor = slate800,
            SelectionForeColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvMembers.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = System.Drawing.Color.White,
            ForeColor = slate900,
            Font = fontRegular,
            SelectionBackColor = System.Drawing.Color.FromArgb(209, 250, 229),
            SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42),
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvMembers.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        };

        var colMemberId = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colMemberId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            FillWeight = 8F,
            MinimumWidth = 45
        };
        var colMemberName = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colMemberName",
            HeaderText = "Nama Lengkap",
            DataPropertyName = "Name",
            FillWeight = 26F
        };
        var colMemberUsername = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colMemberUsername",
            HeaderText = "Username",
            DataPropertyName = "Username",
            FillWeight = 18F
        };
        var colMemberEmail = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colMemberEmail",
            HeaderText = "Email",
            DataPropertyName = "Email",
            FillWeight = 26F
        };
        var colMemberRole = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colMemberRole",
            HeaderText = "Peran",
            DataPropertyName = "RoleText",
            FillWeight = 10F
        };
        colMemberRole.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        colMemberRole.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

        var colMemberCreated = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colMemberCreated",
            HeaderText = "Tgl Daftar",
            DataPropertyName = "CreatedAt",
            FillWeight = 16F
        };

        this.dgvMembers.Columns.AddRange(
            colMemberId,
            colMemberName,
            colMemberUsername,
            colMemberEmail,
            colMemberRole,
            colMemberCreated);

        // Reverse docking order
        this.pnlMembersCard.Controls.Add(this.dgvMembers);
        this.pnlMembersCard.Controls.Add(this.pnlMembersToolbar);
        this.pnlMembersCard.Controls.Add(this.lblMembersAuthHint);
        this.pnlMembersCard.Controls.Add(pnlMembersHeader);

        // =====================================================================
        // TAB CONTROL (Katalog Buku | Peminjaman | Daftar Member)
        // =====================================================================
        this.tabCatalog = new System.Windows.Forms.TabPage
        {
            Text = "  Katalog Buku  ",
            BackColor = slate100,
            UseVisualStyleBackColor = false
        };
        this.tabCatalog.Controls.Add(this.tlpWorkspace);

        this.tabBorrowings = new System.Windows.Forms.TabPage
        {
            Text = "  Peminjaman  ",
            BackColor = slate100,
            Padding = new System.Windows.Forms.Padding(16),
            UseVisualStyleBackColor = false
        };
        this.tabBorrowings.Controls.Add(this.pnlBorrowCard);

        this.tabMembers = new System.Windows.Forms.TabPage
        {
            Text = "  Daftar Member  ",
            BackColor = slate100,
            Padding = new System.Windows.Forms.Padding(16),
            UseVisualStyleBackColor = false
        };
        this.tabMembers.Controls.Add(this.pnlMembersCard);

        this.tabMain = new System.Windows.Forms.TabControl
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            Font = fontButton,
            Padding = new System.Drawing.Point(12, 6)
        };
        this.tabMain.TabPages.Add(this.tabCatalog);
        this.tabMain.TabPages.Add(this.tabBorrowings);
        this.tabMain.TabPages.Add(this.tabMembers);

        // =====================================================================
        // FORM
        // =====================================================================
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = slate100;
        this.ClientSize = new System.Drawing.Size(1240, 740);
        this.MinimumSize = new System.Drawing.Size(1020, 680);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Sistem Manajemen Perpustakaan — Desktop";

        this.Controls.Add(this.tabMain);
        this.Controls.Add(this.pnlStatusBar);
        this.Controls.Add(this.pnlHeader);
    }

    #endregion
}
