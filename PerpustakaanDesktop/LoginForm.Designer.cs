namespace PerpustakaanDesktop;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Panel pnlCard = null!;
    private System.Windows.Forms.Panel pnlBrand = null!;
    private System.Windows.Forms.Panel pnlAccentBar = null!;
    private System.Windows.Forms.Label lblBrandIcon = null!;
    private System.Windows.Forms.Label lblBrandTitle = null!;
    private System.Windows.Forms.Label lblBrandTagline = null!;
    private System.Windows.Forms.Label lblFeatureList = null!;
    private System.Windows.Forms.Label lblApiInfo = null!;

    private System.Windows.Forms.Panel pnlFormSide = null!;
    private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblSubheading = null!;
    private System.Windows.Forms.Label lblUsername = null!;
    private System.Windows.Forms.TextBox txtUsername = null!;
    private System.Windows.Forms.Label lblPassword = null!;
    private System.Windows.Forms.TextBox txtPassword = null!;
    private System.Windows.Forms.CheckBox chkShowPassword = null!;
    private System.Windows.Forms.Label lblError = null!;
    private System.Windows.Forms.Button btnLogin = null!;
    private System.Windows.Forms.Label lblHint = null!;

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

        var slate950 = System.Drawing.Color.FromArgb(9, 14, 26);
        var slate900 = System.Drawing.Color.FromArgb(15, 23, 42);
        var slate800 = System.Drawing.Color.FromArgb(30, 41, 59);
        var slate700 = System.Drawing.Color.FromArgb(51, 65, 85);
        var slate500 = System.Drawing.Color.FromArgb(100, 116, 139);
        var slate300 = System.Drawing.Color.FromArgb(203, 213, 225);
        var emerald500 = System.Drawing.Color.FromArgb(16, 185, 129);
        var emerald400 = System.Drawing.Color.FromArgb(52, 211, 153);
        var roseBg = System.Drawing.Color.FromArgb(254, 242, 242);
        var roseText = System.Drawing.Color.FromArgb(185, 28, 28);

        var fontRegular = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        var fontSmall = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular);
        var fontLabel = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        var fontButton = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        var fontTitle = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        var fontBrand = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
        var fontIcon = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);

        // Centered split card
        this.pnlCard = new System.Windows.Forms.Panel
        {
            Size = new System.Drawing.Size(760, 452),
            Location = new System.Drawing.Point(50, 44),
            BackColor = System.Drawing.Color.White,
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        };

        // Left branding side (Dark Slate + Emerald accent)
        this.pnlBrand = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Left,
            Width = 310,
            BackColor = slate900,
            Padding = new System.Windows.Forms.Padding(28)
        };

        this.pnlAccentBar = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Top,
            Height = 6,
            BackColor = emerald500
        };

        this.lblBrandIcon = new System.Windows.Forms.Label
        {
            Text = "PD",
            Font = fontIcon,
            ForeColor = slate900,
            BackColor = emerald500,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(28, 42),
            Size = new System.Drawing.Size(64, 64)
        };

        this.lblBrandTitle = new System.Windows.Forms.Label
        {
            Text = "Perpustakaan\nDesktop",
            Font = fontBrand,
            ForeColor = System.Drawing.Color.White,
            Location = new System.Drawing.Point(28, 124),
            Size = new System.Drawing.Size(254, 68)
        };

        this.lblBrandTagline = new System.Windows.Forms.Label
        {
            Text = "Panel administrasi khusus petugas untuk mengelola layanan perpustakaan.",
            Font = fontSmall,
            ForeColor = slate300,
            Location = new System.Drawing.Point(28, 198),
            Size = new System.Drawing.Size(254, 48)
        };

        this.lblFeatureList = new System.Windows.Forms.Label
        {
            Text = "✓  Kelola katalog & stok buku\n✓  Verifikasi peminjaman & denda\n✓  Ekspor laporan ke CSV\n✓  Pantau data pengguna & member",
            Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular),
            ForeColor = emerald400,
            Location = new System.Drawing.Point(28, 268),
            Size = new System.Drawing.Size(254, 108)
        };

        this.lblApiInfo = new System.Windows.Forms.Label
        {
            Text = "API: http://localhost:3000/api",
            Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular),
            ForeColor = slate500,
            Location = new System.Drawing.Point(28, 408),
            Size = new System.Drawing.Size(254, 20)
        };

        this.pnlBrand.Controls.Add(this.lblBrandIcon);
        this.pnlBrand.Controls.Add(this.lblBrandTitle);
        this.pnlBrand.Controls.Add(this.lblBrandTagline);
        this.pnlBrand.Controls.Add(this.lblFeatureList);
        this.pnlBrand.Controls.Add(this.lblApiInfo);
        this.pnlBrand.Controls.Add(this.pnlAccentBar);

        // Right login form side
        this.pnlFormSide = new System.Windows.Forms.Panel
        {
            Dock = System.Windows.Forms.DockStyle.Fill,
            BackColor = System.Drawing.Color.White,
            Padding = new System.Windows.Forms.Padding(36)
        };

        this.lblHeading = new System.Windows.Forms.Label
        {
            Text = "Masuk Admin",
            Font = fontTitle,
            ForeColor = slate900,
            Location = new System.Drawing.Point(40, 42),
            Size = new System.Drawing.Size(368, 36)
        };

        this.lblSubheading = new System.Windows.Forms.Label
        {
            Text = "Silakan masuk menggunakan akun Administrator untuk membuka dashboard.",
            Font = fontSmall,
            ForeColor = slate500,
            Location = new System.Drawing.Point(40, 82),
            Size = new System.Drawing.Size(368, 36)
        };

        this.lblUsername = new System.Windows.Forms.Label
        {
            Text = "Username atau Email",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(40, 134),
            Size = new System.Drawing.Size(368, 20)
        };

        this.txtUsername = new System.Windows.Forms.TextBox
        {
            Font = fontRegular,
            Location = new System.Drawing.Point(40, 158),
            Size = new System.Drawing.Size(368, 30),
            PlaceholderText = "admin"
        };

        this.lblPassword = new System.Windows.Forms.Label
        {
            Text = "Password",
            Font = fontLabel,
            ForeColor = slate700,
            Location = new System.Drawing.Point(40, 202),
            Size = new System.Drawing.Size(368, 20)
        };

        this.txtPassword = new System.Windows.Forms.TextBox
        {
            Font = fontRegular,
            Location = new System.Drawing.Point(40, 226),
            Size = new System.Drawing.Size(368, 30),
            UseSystemPasswordChar = true,
            PlaceholderText = "Masukkan password admin"
        };

        this.chkShowPassword = new System.Windows.Forms.CheckBox
        {
            Text = "Tampilkan password",
            Font = fontSmall,
            ForeColor = slate500,
            Location = new System.Drawing.Point(40, 262),
            Size = new System.Drawing.Size(180, 22),
            Cursor = System.Windows.Forms.Cursors.Hand
        };

        this.lblError = new System.Windows.Forms.Label
        {
            Text = string.Empty,
            Font = fontSmall,
            ForeColor = roseText,
            BackColor = roseBg,
            Padding = new System.Windows.Forms.Padding(8, 6, 8, 6),
            Location = new System.Drawing.Point(40, 294),
            Size = new System.Drawing.Size(368, 42),
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
            Visible = false
        };

        this.btnLogin = new System.Windows.Forms.Button
        {
            Text = "Masuk ke Dashboard",
            Font = fontButton,
            BackColor = emerald500,
            ForeColor = slate900,
            FlatStyle = System.Windows.Forms.FlatStyle.Flat,
            Location = new System.Drawing.Point(40, 348),
            Size = new System.Drawing.Size(368, 42),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        this.btnLogin.FlatAppearance.BorderSize = 0;

        this.lblHint = new System.Windows.Forms.Label
        {
            Text = "Akun Member tidak dapat masuk di aplikasi Desktop.",
            Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular),
            ForeColor = slate500,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Location = new System.Drawing.Point(40, 402),
            Size = new System.Drawing.Size(368, 22)
        };

        this.pnlFormSide.Controls.Add(this.lblHeading);
        this.pnlFormSide.Controls.Add(this.lblSubheading);
        this.pnlFormSide.Controls.Add(this.lblUsername);
        this.pnlFormSide.Controls.Add(this.txtUsername);
        this.pnlFormSide.Controls.Add(this.lblPassword);
        this.pnlFormSide.Controls.Add(this.txtPassword);
        this.pnlFormSide.Controls.Add(this.chkShowPassword);
        this.pnlFormSide.Controls.Add(this.lblError);
        this.pnlFormSide.Controls.Add(this.btnLogin);
        this.pnlFormSide.Controls.Add(this.lblHint);

        this.pnlCard.Controls.Add(this.pnlFormSide);
        this.pnlCard.Controls.Add(this.pnlBrand);

        // Form shell (clean dark slate backdrop)
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = slate950;
        this.ClientSize = new System.Drawing.Size(860, 540);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Login Admin — Perpustakaan Desktop";
        this.AcceptButton = this.btnLogin;

        this.Controls.Add(this.pnlCard);
    }

    #endregion
}
