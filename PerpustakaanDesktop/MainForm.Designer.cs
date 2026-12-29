namespace PerpustakaanDesktop;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    // Header (Clean Post-Login Admin Bar)
    private System.Windows.Forms.Panel pnlHeaderAccent = null!;
    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblBrandBadge = null!;
    private System.Windows.Forms.Label lblAppTitle = null!;
    private System.Windows.Forms.Label lblAppSubtitle = null!;
    private System.Windows.Forms.Label lblUserBadge = null!;
    private System.Windows.Forms.Button btnLogout = null!;

    // Quick Summary KPI Strip
    private System.Windows.Forms.Panel pnlStatsStrip = null!;
    private System.Windows.Forms.TableLayoutPanel tlpStats = null!;
    private System.Windows.Forms.Label lblStatBooks = null!;
    private System.Windows.Forms.Label lblStatStock = null!;
    private System.Windows.Forms.Label lblStatActiveBorrow = null!;
    private System.Windows.Forms.Label lblStatMembers = null!;

    // Tab Navigasi Utama
    private System.Windows.Forms.TabControl tabMain = null!;
    private System.Windows.Forms.TabPage tabCatalog = null!;
    private System.Windows.Forms.TabPage tabBorrowings = null!;
    private System.Windows.Forms.TabPage tabMembers = null!;

    // Tab 1: Katalog Buku (Master Table Left | Clean Detail Preview Right)
    private System.Windows.Forms.TableLayoutPanel tlpWorkspace = null!;
    private System.Windows.Forms.Panel pnlMasterCard = null!;
    private System.Windows.Forms.Label lblCatalogHeading = null!;
    private System.Windows.Forms.Label lblBookCount = null!;
    private System.Windows.Forms.Panel pnlToolbar = null!;
    private System.Windows.Forms.TextBox txtSearch = null!;
    private System.Windows.Forms.ComboBox cmbFilterCategory = null!;
    private System.Windows.Forms.Button btnRefresh = null!;
    private System.Windows.Forms.Button btnOpenAddBook = null!;
    private System.Windows.Forms.DataGridView dgvBooks = null!;

    private System.Windows.Forms.Panel pnlDetailCard = null!;
    private System.Windows.Forms.Panel pnlDetailHeader = null!;
    private System.Windows.Forms.Label lblDetailHeading = null!;
    private System.Windows.Forms.Label lblPreviewIdBadge = null!;
    private System.Windows.Forms.Panel pnlDetailBody = null!;
    private System.Windows.Forms.PictureBox picCover = null!;
    private System.Windows.Forms.Label lblPreviewTitle = null!;
    private System.Windows.Forms.Label lblPreviewAuthor = null!;
    private System.Windows.Forms.Label lblPreviewCategory = null!;
    private System.Windows.Forms.Label lblPreviewStock = null!;
    private System.Windows.Forms.Label lblPreviewDescHeading = null!;
    private System.Windows.Forms.TextBox txtPreviewDescription = null!;
    private System.Windows.Forms.Panel pnlDetailFooter = null!;
    private System.Windows.Forms.Button btnEditBook = null!;
    private System.Windows.Forms.Button btnDeleteBook = null!;

    // Tab 2: Peminjaman & Pengembalian (Admin)
    private System.Windows.Forms.Panel pnlBorrowCard = null!;
    private System.Windows.Forms.Label lblBorrowHeading = null!;
    private System.Windows.Forms.Label lblBorrowSummary = null!;
    private System.Windows.Forms.Panel pnlBorrowToolbar = null!;
    private System.Windows.Forms.ComboBox cmbFilterBorrowStatus = null!;
    private System.Windows.Forms.Button btnRefreshBorrowings = null!;
    private System.Windows.Forms.Button btnExportCsv = null!;
    private System.Windows.Forms.Button btnReturnBook = null!;
    private System.Windows.Forms.DataGridView dgvBorrowings = null!;

    // Tab 3: Daftar Member / Pengguna (Admin)
    private System.Windows.Forms.Panel pnlMembersCard = null!;
    private System.Windows.Forms.Label lblMembersHeading = null!;
    private System.Windows.Forms.Label lblMembersSummary = null!;
    private System.Windows.Forms.Panel pnlMembersToolbar = null!;
    private System.Windows.Forms.TextBox txtSearchMember = null!;
    private System.Windows.Forms.ComboBox cmbFilterMemberRole = null!;
    private System.Windows.Forms.Button btnRefreshMembers = null!;
    private System.Windows.Forms.DataGridView dgvMembers = null!;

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

        // Fresh post-login palette (Deep Teal-Slate Header + Soft Cool Canvas + Emerald Accent)
        var headerBg = System.Drawing.Color.FromArgb(14, 37, 46);
        var headerChipBg = System.Drawing.Color.FromArgb(24, 58, 70);
        var canvasBg = System.Drawing.Color.FromArgb(235, 241, 245);
        var slate900 = System.Drawing.Color.FromArgb(15, 23, 42);
        var slate800 = System.Drawing.Color.FromArgb(30, 41, 59);
        var slate700 = System.Drawing.Color.FromArgb(51, 65, 85);
        var slate600 = System.Drawing.Color.FromArgb(71, 85, 105);
        var slate500 = System.Drawing.Color.FromArgb(100, 116, 139);
        var slate200 = System.Drawing.Color.FromArgb(226, 232, 240);
        var slate50 = System.Drawing.Color.FromArgb(248, 250, 252);
        var emerald500 = System.Drawing.Color.FromArgb(16, 185, 129);
        var emerald300 = System.Drawing.Color.FromArgb(110, 231, 183);
        var sky600 = System.Drawing.Color.FromArgb(2, 132, 199);
        var amber600 = System.Drawing.Color.FromArgb(217, 119, 6);
        var indigo500 = System.Drawing.Color.FromArgb(99, 102, 241);
        var rose600 = System.Drawing.Color.FromArgb(225, 29, 72);

        var fontRegular = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        var fontSmall = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        var fontLabel = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        var fontButton = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        var fontSection = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        var fontTitle = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        var fontStatValue = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);

        // =====================================================================
        // TOP ACCENT STRIP + HEADER BAR
        // =====================================================================
        this.pnlHeaderAccent = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 4,
            BackColor = emerald500
        };

        this.pnlHeader = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 68,
            BackColor = headerBg,
            Padding = new System.Windows.Forms.Padding(20, 10, 20, 10)
        };

        var pnlBrand = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 460,
            BackColor = System.Drawing.Color.Transparent
        };

        this.lblBrandBadge = new System.Windows.Forms.Label
        {
            Text = "PD",
            Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
            ForeColor = slate900,
            BackColor = emerald500,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(0, 3),
            Size = new System.Drawing.Size(42, 42)
        };

        this.lblAppTitle = new System.Windows.Forms.Label
        {
            Text = "Perpustakaan Desktop",
            ForeColor = System.Drawing.Color.White,
            Font = fontTitle,
            AutoSize = true,
            Location = new System.Drawing.Point(54, 1)
        };

        this.lblAppSubtitle = new System.Windows.Forms.Label
        {
            Text = "Dashboard Administrasi • Kelola Katalog, Peminjaman & Member",
            ForeColor = emerald300,
            Font = fontSmall,
            AutoSize = true,
            Location = new System.Drawing.Point(56, 28)
        };

        pnlBrand.Controls.Add(this.lblBrandBadge);
        pnlBrand.Controls.Add(this.lblAppTitle);
        pnlBrand.Controls.Add(this.lblAppSubtitle);

        var pnlSessionRight = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Right,
            Width = 370,
            BackColor = System.Drawing.Color.Transparent
        };

        this.lblUserBadge = new System.Windows.Forms.Label
        {
            Text = "Admin: -",
            ForeColor = System.Drawing.Color.White,
            BackColor = headerChipBg,
            Font = fontButton,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(8, 7),
            Size = new System.Drawing.Size(256, 34)
        };

        this.btnLogout = new System.Windows.Forms.Button
        {
            Text = "Keluar",
            Location = new System.Drawing.Point(274, 7),
            Size = new System.Drawing.Size(96, 34),
            BackColor = rose600,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnLogout.FlatAppearance.BorderSize = 0;

        pnlSessionRight.Controls.Add(this.lblUserBadge);
        pnlSessionRight.Controls.Add(this.btnLogout);

        this.pnlHeader.Controls.Add(pnlSessionRight);
        this.pnlHeader.Controls.Add(pnlBrand);

        // =====================================================================
        // KPI SUMMARY STRIP
        // =====================================================================
        this.pnlStatsStrip = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 92,
            BackColor = canvasBg,
            Padding = new System.Windows.Forms.Padding(16, 14, 16, 4)
        };

        this.tlpStats = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = System.Drawing.Color.Transparent
        };
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        this.lblStatBooks = new System.Windows.Forms.Label
        {
            Text = "0",
            Font = fontStatValue,
            ForeColor = slate900,
            Dock = System.Windows.Forms.DockStyle.Fill,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };
        this.lblStatStock = new System.Windows.Forms.Label
        {
            Text = "0",
            Font = fontStatValue,
            ForeColor = slate900,
            Dock = System.Windows.Forms.DockStyle.Fill,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };
        this.lblStatActiveBorrow = new System.Windows.Forms.Label
        {
            Text = "0",
            Font = fontStatValue,
            ForeColor = slate900,
            Dock = System.Windows.Forms.DockStyle.Fill,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };
        this.lblStatMembers = new System.Windows.Forms.Label
        {
            Text = "0",
            Font = fontStatValue,
            ForeColor = slate900,
            Dock = System.Windows.Forms.DockStyle.Fill,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.tlpStats.Controls.Add(CreateStatCard("TOTAL JUDUL BUKU", this.lblStatBooks, emerald500, slate500, fontLabel, new System.Windows.Forms.Padding(0, 0, 8, 0)), 0, 0);
        this.tlpStats.Controls.Add(CreateStatCard("TOTAL STOK BUKU", this.lblStatStock, sky600, slate500, fontLabel, new System.Windows.Forms.Padding(4, 0, 8, 0)), 1, 0);
        this.tlpStats.Controls.Add(CreateStatCard("PEMINJAMAN AKTIF", this.lblStatActiveBorrow, amber600, slate500, fontLabel, new System.Windows.Forms.Padding(4, 0, 8, 0)), 2, 0);
        this.tlpStats.Controls.Add(CreateStatCard("TOTAL PENGGUNA", this.lblStatMembers, indigo500, slate500, fontLabel, new System.Windows.Forms.Padding(4, 0, 0, 0)), 3, 0);

        this.pnlStatsStrip.Controls.Add(this.tlpStats);

        // =====================================================================
        // BOTTOM STATUS BAR
        // =====================================================================
        this.pnlStatusBar = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Bottom,
            Height = 30,
            BackColor = headerBg,
            Padding = new System.Windows.Forms.Padding(16, 5, 16, 5)
        };

        this.lblStatus = new System.Windows.Forms.Label
        {
            Text = "Siap digunakan.",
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
        // TAB 1: KATALOG BUKU (Master Table Left | Clean Detail Preview Right)
        // =====================================================================
        this.tlpWorkspace = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = canvasBg,
            Padding = new System.Windows.Forms.Padding(16)
        };
        this.tlpWorkspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpWorkspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 332F));
        this.tlpWorkspace.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        // Left: Master Catalog Card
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
            Height = 30
        };

        this.lblCatalogHeading = new System.Windows.Forms.Label
        {
            Text = "Katalog Buku Perpustakaan",
            ForeColor = slate900,
            Font = fontSection,
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 300,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.lblBookCount = new System.Windows.Forms.Label
        {
            Text = "Klik 2x baris untuk edit",
            ForeColor = slate500,
            Font = fontSmall,
            Dock = System.Windows.Forms.DockStyle.Right,
            Width = 260,
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        pnlMasterHeader.Controls.Add(this.lblCatalogHeading);
        pnlMasterHeader.Controls.Add(this.lblBookCount);

        this.pnlToolbar = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 48,
            Padding = new System.Windows.Forms.Padding(0, 8, 0, 8)
        };

        var tlpToolbar = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1
        };
        tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
        tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
        tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
        tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 148F));
        tlpToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        this.txtSearch = new System.Windows.Forms.TextBox
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            Font = fontRegular,
            Margin = new System.Windows.Forms.Padding(0, 3, 8, 0),
            PlaceholderText = "Cari judul atau penulis..."
        };

        this.cmbFilterCategory = new System.Windows.Forms.ComboBox
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            Font = fontRegular,
            Margin = new System.Windows.Forms.Padding(0, 2, 8, 0)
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
            Margin = new System.Windows.Forms.Padding(0, 0, 8, 0),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnRefresh.FlatAppearance.BorderSize = 0;

        this.btnOpenAddBook = new System.Windows.Forms.Button
        {
            Text = "+ Tambah Buku",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = emerald500,
            ForeColor = slate900,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(0),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnOpenAddBook.FlatAppearance.BorderSize = 0;

        tlpToolbar.Controls.Add(this.txtSearch, 0, 0);
        tlpToolbar.Controls.Add(this.cmbFilterCategory, 1, 0);
        tlpToolbar.Controls.Add(this.btnRefresh, 2, 0);
        tlpToolbar.Controls.Add(this.btnOpenAddBook, 3, 0);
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
        this.dgvBooks.RowTemplate.Height = 36;

        this.dgvBooks.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = headerBg,
            ForeColor = System.Drawing.Color.White,
            Font = fontLabel,
            SelectionBackColor = headerBg,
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
            BackColor = slate50
        };

        var colId = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            FillWeight = 9F,
            MinimumWidth = 44
        };
        var colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colTitle",
            HeaderText = "Judul Buku",
            DataPropertyName = "Title",
            FillWeight = 39F
        };
        var colAuthor = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colAuthor",
            HeaderText = "Penulis",
            DataPropertyName = "Author",
            FillWeight = 23F
        };
        var colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn
        {
            Name = "colCategory",
            HeaderText = "Kategori",
            DataPropertyName = "Category",
            FillWeight = 19F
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

        this.pnlMasterCard.Controls.Add(this.dgvBooks);
        this.pnlMasterCard.Controls.Add(this.pnlToolbar);
        this.pnlMasterCard.Controls.Add(pnlMasterHeader);

        // Right: Clean Detail Preview Card (No always-visible CRUD form!)
        this.pnlDetailCard = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Margin = new System.Windows.Forms.Padding(0),
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        this.pnlDetailHeader = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 46,
            BackColor = slate50,
            Padding = new System.Windows.Forms.Padding(16, 10, 16, 10)
        };

        this.lblDetailHeading = new System.Windows.Forms.Label
        {
            Text = "Detail Buku",
            ForeColor = slate900,
            Font = fontSection,
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 170,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };

        this.lblPreviewIdBadge = new System.Windows.Forms.Label
        {
            Text = "Belum dipilih",
            ForeColor = slate600,
            BackColor = slate200,
            Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
            Dock = System.Windows.Forms.DockStyle.Right,
            Width = 104,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        };

        this.pnlDetailHeader.Controls.Add(this.lblDetailHeading);
        this.pnlDetailHeader.Controls.Add(this.lblPreviewIdBadge);

        this.pnlDetailFooter = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Bottom,
            Height = 62,
            BackColor = slate50,
            Padding = new System.Windows.Forms.Padding(16, 12, 16, 12)
        };

        var pnlDetailFooterLine = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 1,
            BackColor = slate200
        };

        var tlpDetailActions = new System.Windows.Forms.TableLayoutPanel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new System.Windows.Forms.Padding(0, 6, 0, 0)
        };
        tlpDetailActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tlpDetailActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tlpDetailActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        this.btnEditBook = new System.Windows.Forms.Button
        {
            Text = "Edit Buku",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = sky600,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(0, 0, 5, 0),
            Cursor = System.Windows.Forms.Cursors.Hand,
            Enabled = false
        };
        this.btnEditBook.FlatAppearance.BorderSize = 0;

        this.btnDeleteBook = new System.Windows.Forms.Button
        {
            Text = "Hapus Buku",
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = rose600,
            ForeColor = System.Drawing.Color.White,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Font = fontButton,
            Margin = new System.Windows.Forms.Padding(5, 0, 0, 0),
            Cursor = System.Windows.Forms.Cursors.Hand,
            Enabled = false
        };
        this.btnDeleteBook.FlatAppearance.BorderSize = 0;

        tlpDetailActions.Controls.Add(this.btnEditBook, 0, 0);
        tlpDetailActions.Controls.Add(this.btnDeleteBook, 1, 0);
        this.pnlDetailFooter.Controls.Add(tlpDetailActions);
        this.pnlDetailFooter.Controls.Add(pnlDetailFooterLine);

        this.pnlDetailBody = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            AutoScroll = true,
            Padding = new System.Windows.Forms.Padding(16)
        };

        this.picCover = new System.Windows.Forms.PictureBox
        {
            Location = new System.Drawing.Point(86, 14),
            Size = new System.Drawing.Size(142, 192),
            SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom,
            BackColor = slate200,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        this.lblPreviewTitle = new System.Windows.Forms.Label
        {
            Text = "Pilih buku di tabel kiri",
            ForeColor = slate900,
            Font = fontSection,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(16, 218),
            Size = new System.Drawing.Size(284, 42)
        };

        this.lblPreviewAuthor = new System.Windows.Forms.Label
        {
            Text = "untuk melihat detail lengkapnya.",
            ForeColor = slate600,
            Font = fontRegular,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(16, 260),
            Size = new System.Drawing.Size(284, 22)
        };

        this.lblPreviewCategory = new System.Windows.Forms.Label
        {
            Text = "Kategori: -",
            ForeColor = System.Drawing.Color.FromArgb(3, 105, 161),
            BackColor = System.Drawing.Color.FromArgb(224, 242, 254),
            Font = fontLabel,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(16, 290),
            Size = new System.Drawing.Size(138, 26)
        };

        this.lblPreviewStock = new System.Windows.Forms.Label
        {
            Text = "Stok: -",
            ForeColor = slate700,
            BackColor = slate200,
            Font = fontLabel,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(162, 290),
            Size = new System.Drawing.Size(138, 26)
        };

        this.lblPreviewDescHeading = new System.Windows.Forms.Label
        {
            Text = "Sinopsis / Deskripsi",
            ForeColor = slate700,
            Font = fontLabel,
            Location = new System.Drawing.Point(16, 328),
            Size = new System.Drawing.Size(284, 18)
        };

        this.txtPreviewDescription = new System.Windows.Forms.TextBox
        {
            Location = new System.Drawing.Point(16, 350),
            Size = new System.Drawing.Size(284, 108),
            Font = fontSmall,
            ForeColor = slate600,
            BackColor = slate50,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = System.Windows.Forms.ScrollBars.Vertical,
            Text = "Belum ada buku dipilih. Klik salah satu baris buku untuk melihat ringkasan, atau tekan '+ Tambah Buku' untuk menambahkan judul baru."
        };

        this.pnlDetailBody.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            this.picCover,
            this.lblPreviewTitle,
            this.lblPreviewAuthor,
            this.lblPreviewCategory,
            this.lblPreviewStock,
            this.lblPreviewDescHeading,
            this.txtPreviewDescription
        });

        this.pnlDetailCard.Controls.Add(this.pnlDetailBody);
        this.pnlDetailCard.Controls.Add(this.pnlDetailFooter);
        this.pnlDetailCard.Controls.Add(this.pnlDetailHeader);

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
            Width = 360,
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        pnlBorrowHeader.Controls.Add(this.lblBorrowHeading);
        pnlBorrowHeader.Controls.Add(this.lblBorrowSummary);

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
            BackColor = headerBg,
            ForeColor = System.Drawing.Color.White,
            Font = fontLabel,
            SelectionBackColor = headerBg,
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
            BackColor = slate50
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

        this.pnlBorrowCard.Controls.Add(this.dgvBorrowings);
        this.pnlBorrowCard.Controls.Add(this.pnlBorrowToolbar);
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
            BackColor = headerBg,
            ForeColor = System.Drawing.Color.White,
            Font = fontLabel,
            SelectionBackColor = headerBg,
            SelectionForeColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvMembers.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = System.Drawing.Color.White,
            ForeColor = slate900,
            Font = fontRegular,
            SelectionBackColor = System.Drawing.Color.FromArgb(209, 250, 229),
            SelectionForeColor = slate900,
            Padding = new System.Windows.Forms.Padding(6, 0, 6, 0)
        };

        this.dgvMembers.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
        {
            BackColor = slate50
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

        this.pnlMembersCard.Controls.Add(this.dgvMembers);
        this.pnlMembersCard.Controls.Add(this.pnlMembersToolbar);
        this.pnlMembersCard.Controls.Add(pnlMembersHeader);

        // =====================================================================
        // TAB CONTROL
        // =====================================================================
        this.tabCatalog = new System.Windows.Forms.TabPage
        {
            Text = "  Katalog Buku  ",
            BackColor = canvasBg,
            UseVisualStyleBackColor = false
        };
        this.tabCatalog.Controls.Add(this.tlpWorkspace);

        this.tabBorrowings = new System.Windows.Forms.TabPage
        {
            Text = "  Peminjaman  ",
            BackColor = canvasBg,
            Padding = new System.Windows.Forms.Padding(16),
            UseVisualStyleBackColor = false
        };
        this.tabBorrowings.Controls.Add(this.pnlBorrowCard);

        this.tabMembers = new System.Windows.Forms.TabPage
        {
            Text = "  Daftar Member  ",
            BackColor = canvasBg,
            Padding = new System.Windows.Forms.Padding(16),
            UseVisualStyleBackColor = false
        };
        this.tabMembers.Controls.Add(this.pnlMembersCard);

        this.tabMain = new System.Windows.Forms.TabControl
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            Font = fontButton,
            Padding = new System.Drawing.Point(16, 7)
        };
        this.tabMain.TabPages.Add(this.tabCatalog);
        this.tabMain.TabPages.Add(this.tabBorrowings);
        this.tabMain.TabPages.Add(this.tabMembers);

        // =====================================================================
        // FORM
        // =====================================================================
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = canvasBg;
        this.ClientSize = new System.Drawing.Size(1240, 760);
        this.MinimumSize = new System.Drawing.Size(1020, 680);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Dashboard Admin — Sistem Manajemen Perpustakaan";

        this.Controls.Add(this.tabMain);
        this.Controls.Add(this.pnlStatsStrip);
        this.Controls.Add(this.pnlStatusBar);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.pnlHeaderAccent);
    }

    private static System.Windows.Forms.Panel CreateStatCard(
        string title,
        System.Windows.Forms.Label valueLabel,
        System.Drawing.Color accentColor,
        System.Drawing.Color titleColor,
        System.Drawing.Font titleFont,
        System.Windows.Forms.Padding margin)
    {
        var card = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Margin = margin,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        var accent = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 5,
            BackColor = accentColor
        };

        var content = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            Padding = new System.Windows.Forms.Padding(14, 10, 12, 8)
        };

        var lblTitle = new System.Windows.Forms.Label
        {
            Text = title,
            Font = titleFont,
            ForeColor = titleColor,
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 18
        };

        content.Controls.Add(valueLabel);
        content.Controls.Add(lblTitle);

        card.Controls.Add(content);
        card.Controls.Add(accent);
        return card;
    }

    #endregion
}
