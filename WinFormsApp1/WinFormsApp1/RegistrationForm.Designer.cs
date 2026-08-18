namespace WinFormsApp1
{
    partial class RegistrationForm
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
            // ── Controls declaration ──────────────────────────────────────────
            this.grpStudentReg   = new System.Windows.Forms.GroupBox();
            this.lblMainTitle    = new System.Windows.Forms.Label();
            this.lblRegNo        = new System.Windows.Forms.Label();
            this.cmbRegNo        = new System.Windows.Forms.ComboBox();

            this.grpBasic        = new System.Windows.Forms.GroupBox();
            this.lblFirstName    = new System.Windows.Forms.Label();
            this.txtFirstName    = new System.Windows.Forms.TextBox();
            this.lblLastName     = new System.Windows.Forms.Label();
            this.txtLastName     = new System.Windows.Forms.TextBox();
            this.lblDOB          = new System.Windows.Forms.Label();
            this.dtpDOB          = new System.Windows.Forms.DateTimePicker();
            this.lblGender       = new System.Windows.Forms.Label();
            this.rbMale          = new System.Windows.Forms.RadioButton();
            this.rbFemale        = new System.Windows.Forms.RadioButton();
            this.lblAddress      = new System.Windows.Forms.Label();
            this.txtAddress      = new System.Windows.Forms.TextBox();

            this.grpContact      = new System.Windows.Forms.GroupBox();
            this.lblEmail        = new System.Windows.Forms.Label();
            this.txtEmail        = new System.Windows.Forms.TextBox();
            this.lblMobile       = new System.Windows.Forms.Label();
            this.txtMobilePhone  = new System.Windows.Forms.TextBox();
            this.lblHomePhone    = new System.Windows.Forms.Label();
            this.txtHomePhone    = new System.Windows.Forms.TextBox();

            this.grpParent       = new System.Windows.Forms.GroupBox();
            this.lblParentName   = new System.Windows.Forms.Label();
            this.txtParentName   = new System.Windows.Forms.TextBox();
            this.lblNIC          = new System.Windows.Forms.Label();
            this.txtNIC          = new System.Windows.Forms.TextBox();
            this.lblContactNo    = new System.Windows.Forms.Label();
            this.txtContactNo    = new System.Windows.Forms.TextBox();

            this.btnRegister     = new System.Windows.Forms.Button();
            this.btnUpdate       = new System.Windows.Forms.Button();
            this.btnClear        = new System.Windows.Forms.Button();
            this.btnDelete       = new System.Windows.Forms.Button();
            this.lnkLogout       = new System.Windows.Forms.LinkLabel();
            this.lnkExit         = new System.Windows.Forms.LinkLabel();

            this.grpStudentReg.SuspendLayout();
            this.grpBasic.SuspendLayout();
            this.grpContact.SuspendLayout();
            this.grpParent.SuspendLayout();
            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Campus One Digital Academy – Student Registration";
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            // ── grpStudentReg ─────────────────────────────────────────────────
            this.grpStudentReg.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.grpStudentReg.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.grpStudentReg.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpStudentReg.Location = new System.Drawing.Point(20, 16);
            this.grpStudentReg.Size = new System.Drawing.Size(858, 100);
            this.grpStudentReg.Text = "Student Registration";
            this.grpStudentReg.Controls.Add(this.lblMainTitle);
            this.grpStudentReg.Controls.Add(this.lblRegNo);
            this.grpStudentReg.Controls.Add(this.cmbRegNo);

            // lblMainTitle
            this.lblMainTitle.AutoSize = false;
            this.lblMainTitle.Text = "Campus One Digital Academy";
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.ForeColor = System.Drawing.Color.FromArgb(99, 179, 237);
            this.lblMainTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMainTitle.Location = new System.Drawing.Point(16, 22);
            this.lblMainTitle.Size = new System.Drawing.Size(400, 34);

            // lblRegNo
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.Text = "Reg No";
            this.lblRegNo.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblRegNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRegNo.Location = new System.Drawing.Point(500, 30);

            // cmbRegNo
            this.cmbRegNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegNo.Location = new System.Drawing.Point(560, 27);
            this.cmbRegNo.Size = new System.Drawing.Size(280, 28);
            this.cmbRegNo.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cmbRegNo.ForeColor = System.Drawing.Color.White;
            this.cmbRegNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRegNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRegNo.SelectedIndexChanged += new System.EventHandler(this.cmbRegNo_SelectedIndexChanged);

            // ── grpBasic ──────────────────────────────────────────────────────
            this.grpBasic.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.grpBasic.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.grpBasic.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBasic.Location = new System.Drawing.Point(20, 126);
            this.grpBasic.Size = new System.Drawing.Size(858, 210);
            this.grpBasic.Text = "Basic Details";
            this.grpBasic.Controls.Add(this.lblFirstName);
            this.grpBasic.Controls.Add(this.txtFirstName);
            this.grpBasic.Controls.Add(this.lblLastName);
            this.grpBasic.Controls.Add(this.txtLastName);
            this.grpBasic.Controls.Add(this.lblDOB);
            this.grpBasic.Controls.Add(this.dtpDOB);
            this.grpBasic.Controls.Add(this.lblGender);
            this.grpBasic.Controls.Add(this.rbMale);
            this.grpBasic.Controls.Add(this.rbFemale);
            this.grpBasic.Controls.Add(this.lblAddress);
            this.grpBasic.Controls.Add(this.txtAddress);

            // lblFirstName
            MakeLabel(this.lblFirstName, "First Name", 16, 30);
            // txtFirstName
            MakeTextBox(this.txtFirstName, 130, 27, 280, 28);
            // lblLastName
            MakeLabel(this.lblLastName, "Last Name", 450, 30);
            // txtLastName
            MakeTextBox(this.txtLastName, 560, 27, 280, 28);
            // lblDOB
            MakeLabel(this.lblDOB, "Date of Birth", 16, 76);
            // dtpDOB
            this.dtpDOB.Location = new System.Drawing.Point(130, 73);
            this.dtpDOB.Size = new System.Drawing.Size(280, 28);
            this.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDOB.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDOB.CalendarMonthBackground = System.Drawing.Color.FromArgb(30, 41, 59);
            // lblGender
            MakeLabel(this.lblGender, "Gender", 450, 76);
            // rbMale
            this.rbMale.Text = "Male";
            this.rbMale.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.rbMale.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbMale.Location = new System.Drawing.Point(560, 73);
            this.rbMale.Size = new System.Drawing.Size(80, 28);
            // rbFemale
            this.rbFemale.Text = "Female";
            this.rbFemale.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.rbFemale.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbFemale.Location = new System.Drawing.Point(650, 73);
            this.rbFemale.Size = new System.Drawing.Size(90, 28);
            // lblAddress
            MakeLabel(this.lblAddress, "Address", 16, 122);
            // txtAddress (multiline)
            this.txtAddress.Location = new System.Drawing.Point(130, 119);
            this.txtAddress.Size = new System.Drawing.Size(710, 70);
            this.txtAddress.Multiline = true;
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.txtAddress.ForeColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            // ── grpContact ────────────────────────────────────────────────────
            this.grpContact.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.grpContact.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.grpContact.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpContact.Location = new System.Drawing.Point(20, 346);
            this.grpContact.Size = new System.Drawing.Size(858, 120);
            this.grpContact.Text = "Contact Details";
            this.grpContact.Controls.Add(this.lblEmail);
            this.grpContact.Controls.Add(this.txtEmail);
            this.grpContact.Controls.Add(this.lblMobile);
            this.grpContact.Controls.Add(this.txtMobilePhone);
            this.grpContact.Controls.Add(this.lblHomePhone);
            this.grpContact.Controls.Add(this.txtHomePhone);

            MakeLabel(this.lblEmail, "Email", 16, 36);
            MakeTextBox(this.txtEmail, 130, 33, 280, 28);
            MakeLabel(this.lblMobile, "Mobile Phone", 450, 36);
            MakeTextBox(this.txtMobilePhone, 580, 33, 260, 28);
            MakeLabel(this.lblHomePhone, "Home Phone", 16, 80);
            MakeTextBox(this.txtHomePhone, 130, 77, 280, 28);

            // ── grpParent ─────────────────────────────────────────────────────
            this.grpParent.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.grpParent.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.grpParent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpParent.Location = new System.Drawing.Point(20, 476);
            this.grpParent.Size = new System.Drawing.Size(858, 120);
            this.grpParent.Text = "Parent Details";
            this.grpParent.Controls.Add(this.lblParentName);
            this.grpParent.Controls.Add(this.txtParentName);
            this.grpParent.Controls.Add(this.lblNIC);
            this.grpParent.Controls.Add(this.txtNIC);
            this.grpParent.Controls.Add(this.lblContactNo);
            this.grpParent.Controls.Add(this.txtContactNo);

            MakeLabel(this.lblParentName, "Parent Name", 16, 36);
            MakeTextBox(this.txtParentName, 130, 33, 280, 28);
            MakeLabel(this.lblNIC, "NIC", 450, 36);
            MakeTextBox(this.txtNIC, 580, 33, 260, 28);
            MakeLabel(this.lblContactNo, "Contact No", 16, 80);
            MakeTextBox(this.txtContactNo, 130, 77, 280, 28);

            // ── Buttons ───────────────────────────────────────────────────────
            MakeButton(this.btnRegister, "Register", 20,  614, System.Drawing.Color.FromArgb(34, 197, 94));
            MakeButton(this.btnUpdate,   "Update",   160, 614, System.Drawing.Color.FromArgb(59, 130, 246));
            MakeButton(this.btnClear,    "Clear",    300, 614, System.Drawing.Color.FromArgb(100, 116, 139));
            MakeButton(this.btnDelete,   "Delete",   440, 614, System.Drawing.Color.FromArgb(220, 38, 38));

            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnUpdate.Click   += new System.EventHandler(this.btnUpdate_Click);
            this.btnClear.Click    += new System.EventHandler(this.btnClear_Click);
            this.btnDelete.Click   += new System.EventHandler(this.btnDelete_Click);

            // ── Link Labels ───────────────────────────────────────────────────
            this.lnkLogout.Text = "Logout";
            this.lnkLogout.Location = new System.Drawing.Point(720, 620);
            this.lnkLogout.AutoSize = true;
            this.lnkLogout.LinkColor = System.Drawing.Color.FromArgb(99, 179, 237);
            this.lnkLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Underline);
            this.lnkLogout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogout_LinkClicked);

            this.lnkExit.Text = "Exit";
            this.lnkExit.Location = new System.Drawing.Point(800, 620);
            this.lnkExit.AutoSize = true;
            this.lnkExit.LinkColor = System.Drawing.Color.FromArgb(252, 165, 165);
            this.lnkExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Underline);
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExit_LinkClicked);

            // ── Add to form ───────────────────────────────────────────────────
            this.Controls.Add(this.grpStudentReg);
            this.Controls.Add(this.grpBasic);
            this.Controls.Add(this.grpContact);
            this.Controls.Add(this.grpParent);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lnkLogout);
            this.Controls.Add(this.lnkExit);

            this.grpStudentReg.ResumeLayout(false);
            this.grpStudentReg.PerformLayout();
            this.grpBasic.ResumeLayout(false);
            this.grpBasic.PerformLayout();
            this.grpContact.ResumeLayout(false);
            this.grpContact.PerformLayout();
            this.grpParent.ResumeLayout(false);
            this.grpParent.PerformLayout();
            this.ResumeLayout(false);
        }

        // ── Private helper methods for creating controls ──────────────────────
        private static void MakeLabel(System.Windows.Forms.Label lbl, string text, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Text = text;
            lbl.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lbl.Location = new System.Drawing.Point(x, y);
        }

        private static void MakeTextBox(System.Windows.Forms.TextBox tb, int x, int y, int w, int h)
        {
            tb.Location = new System.Drawing.Point(x, y);
            tb.Size = new System.Drawing.Size(w, h);
            tb.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            tb.ForeColor = System.Drawing.Color.White;
            tb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        }

        private static void MakeButton(System.Windows.Forms.Button btn, string text, int x, int y, System.Drawing.Color color)
        {
            btn.Text = text;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(120, 38);
            btn.BackColor = color;
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        #endregion

        // ── Control declarations ──────────────────────────────────────────────
        private System.Windows.Forms.GroupBox grpStudentReg;
        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.ComboBox cmbRegNo;

        private System.Windows.Forms.GroupBox grpBasic;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;

        private System.Windows.Forms.GroupBox grpContact;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.TextBox txtMobilePhone;
        private System.Windows.Forms.Label lblHomePhone;
        private System.Windows.Forms.TextBox txtHomePhone;

        private System.Windows.Forms.GroupBox grpParent;
        private System.Windows.Forms.Label lblParentName;
        private System.Windows.Forms.TextBox txtParentName;
        private System.Windows.Forms.Label lblNIC;
        private System.Windows.Forms.TextBox txtNIC;
        private System.Windows.Forms.Label lblContactNo;
        private System.Windows.Forms.TextBox txtContactNo;

        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.LinkLabel lnkLogout;
        private System.Windows.Forms.LinkLabel lnkExit;
    }
}
