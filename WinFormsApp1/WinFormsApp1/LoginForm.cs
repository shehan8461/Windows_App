using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // ── Login Button ──────────────────────────────────────────────────────
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hardcoded admin credentials (as required by the project spec)
            bool isValid = (username == "Admin" && password == "Campusone@123");

            // Optional: also check DB if Logins table exists
            if (!isValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
                    {
                        conn.Open();
                        string query = "SELECT COUNT(*) FROM Logins WHERE username=@u AND password=@p";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@u", username);
                            cmd.Parameters.AddWithValue("@p", password);
                            int count = (int)cmd.ExecuteScalar();
                            isValid = count > 0;
                        }
                    }
                }
                catch { /* Table may not exist – fall through */ }
            }

            if (isValid)
            {
                RegistrationForm regForm = new RegistrationForm(this);
                this.Hide();
                regForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!\nPlease try again.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
            }
        }

        // ── Clear Button ──────────────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        // ── Exit Button ───────────────────────────────────────────────────────
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the system?",
                "Exit Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        // ── Enter key on password field triggers login ─────────────────────
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(sender, e);
        }
    }
}
