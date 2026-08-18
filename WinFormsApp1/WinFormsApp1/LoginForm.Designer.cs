namespace WinFormsApp1
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.grpLogin = new System.Windows.Forms.GroupBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.grpLogin.SuspendLayout();
            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(520, 420);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Campus One Digital Academy – Login";
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            // ── picLogo ───────────────────────────────────────────────────────
            this.picLogo.Location = new System.Drawing.Point(190, 20);
            this.picLogo.Size = new System.Drawing.Size(140, 70);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.BackColor = System.Drawing.Color.Transparent;

            // ── grpLogin ──────────────────────────────────────────────────────
            this.grpLogin.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.grpLogin.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.grpLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpLogin.Location = new System.Drawing.Point(60, 100);
            this.grpLogin.Size = new System.Drawing.Size(400, 270);
            this.grpLogin.Text = "Login";
            this.grpLogin.Controls.Add(this.lblTitle);
            this.grpLogin.Controls.Add(this.lblUsername);
            this.grpLogin.Controls.Add(this.lblPassword);
            this.grpLogin.Controls.Add(this.txtUsername);
            this.grpLogin.Controls.Add(this.txtPassword);
            this.grpLogin.Controls.Add(this.btnLogin);
            this.grpLogin.Controls.Add(this.btnClear);
            this.grpLogin.Controls.Add(this.btnExit);

            // ── lblTitle ─────────────────────────────────────────────────────
            this.lblTitle.AutoSize = false;
            this.lblTitle.Text = "Campus One Digital Academy";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(99, 179, 237);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Location = new System.Drawing.Point(10, 20);
            this.lblTitle.Size = new System.Drawing.Size(378, 36);

            // ── lblUsername ───────────────────────────────────────────────────
            this.lblUsername.AutoSize = true;
            this.lblUsername.Text = "Username";
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblUsername.Location = new System.Drawing.Point(20, 72);
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F);

            // ── txtUsername ───────────────────────────────────────────────────
            this.txtUsername.Location = new System.Drawing.Point(20, 96);
            this.txtUsername.Size = new System.Drawing.Size(358, 28);
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);

            // ── lblPassword ───────────────────────────────────────────────────
            this.lblPassword.AutoSize = true;
            this.lblPassword.Text = "Password";
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblPassword.Location = new System.Drawing.Point(20, 136);
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F);

            // ── txtPassword ───────────────────────────────────────────────────
            this.txtPassword.Location = new System.Drawing.Point(20, 160);
            this.txtPassword.Size = new System.Drawing.Size(358, 28);
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);

            // ── btnLogin ──────────────────────────────────────────────────────
            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(20, 210);
            this.btnLogin.Size = new System.Drawing.Size(110, 36);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // ── btnClear ──────────────────────────────────────────────────────
            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(144, 210);
            this.btnClear.Size = new System.Drawing.Size(110, 36);
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // ── btnExit ───────────────────────────────────────────────────────
            this.btnExit.Text = "Exit";
            this.btnExit.Location = new System.Drawing.Point(268, 210);
            this.btnExit.Size = new System.Drawing.Size(110, 36);
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // ── Add controls to form ─────────────────────────────────────────
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.grpLogin);

            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.grpLogin.ResumeLayout(false);
            this.grpLogin.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
    }
}
