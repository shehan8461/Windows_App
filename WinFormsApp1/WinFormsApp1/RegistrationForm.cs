using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class RegistrationForm : Form
    {
        private readonly LoginForm _loginForm;

        public RegistrationForm(LoginForm loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;
            LoadRegNos();
        }

        // ── Load registration numbers into ComboBox ───────────────────────────
        private void LoadRegNos()
        {
            cmbRegNo.Items.Clear();
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT regNo FROM Registration ORDER BY regNo";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string? val = dr["regNo"].ToString();
                            if (val != null) cmbRegNo.Items.Add(val);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error loading Reg Nos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── ComboBox selection changed → fill all fields ─────────────────────
        private void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRegNo.SelectedItem == null) return;
            SearchRecord(cmbRegNo.SelectedItem.ToString()!);
        }

        private void SearchRecord(string regNo)
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Registration WHERE regNo=@r";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@r", regNo);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtFirstName.Text   = dr["firstName"].ToString();
                                txtLastName.Text    = dr["lastName"].ToString();
                                dtpDOB.Value        = Convert.ToDateTime(dr["dateOfBirth"]);
                                string gender = dr["gender"].ToString() ?? string.Empty;
                                rbMale.Checked   = (gender == "Male");
                                rbFemale.Checked = (gender == "Female");
                                txtAddress.Text     = dr["address"].ToString();
                                txtEmail.Text       = dr["email"].ToString();
                                txtMobilePhone.Text = dr["mobilePhone"].ToString();
                                txtHomePhone.Text   = dr["homePhone"].ToString();
                                txtParentName.Text  = dr["parentName"].ToString();
                                txtNIC.Text         = dr["nic"].ToString();
                                txtContactNo.Text   = dr["contactNo"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading record: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Validate helper ───────────────────────────────────────────────────
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text)  ||
                string.IsNullOrWhiteSpace(txtLastName.Text)   ||
                string.IsNullOrWhiteSpace(txtAddress.Text)    ||
                string.IsNullOrWhiteSpace(txtEmail.Text)      ||
                string.IsNullOrWhiteSpace(txtMobilePhone.Text)||
                string.IsNullOrWhiteSpace(txtParentName.Text) ||
                string.IsNullOrWhiteSpace(txtNIC.Text)        ||
                string.IsNullOrWhiteSpace(txtContactNo.Text))
            {
                MessageBox.Show("Please fill in all required fields.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Please select a Gender.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!long.TryParse(txtMobilePhone.Text, out _))
            {
                MessageBox.Show("Mobile Phone must be a number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtHomePhone.Text) && !long.TryParse(txtHomePhone.Text, out _))
            {
                MessageBox.Show("Home Phone must be a number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!long.TryParse(txtContactNo.Text, out _))
            {
                MessageBox.Show("Contact No must be a number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ── Register Button ───────────────────────────────────────────────────
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Registration
                        (firstName, lastName, dateOfBirth, gender, address,
                         email, mobilePhone, homePhone, parentName, nic, contactNo)
                        VALUES
                        (@fn, @ln, @dob, @gen, @addr,
                         @em, @mob, @hp, @pn, @nic, @cn)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn",  txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln",  txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@dob", dtpDOB.Value.Date);
                        cmd.Parameters.AddWithValue("@gen", rbMale.Checked ? "Male" : "Female");
                        cmd.Parameters.AddWithValue("@addr",txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@em",  txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@mob", long.Parse(txtMobilePhone.Text.Trim()));
                        cmd.Parameters.AddWithValue("@hp",  string.IsNullOrWhiteSpace(txtHomePhone.Text) ? (object)DBNull.Value : long.Parse(txtHomePhone.Text.Trim()));
                        cmd.Parameters.AddWithValue("@pn",  txtParentName.Text.Trim());
                        cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim());
                        cmd.Parameters.AddWithValue("@cn",  long.Parse(txtContactNo.Text.Trim()));
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Student registered successfully!",
                    "Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadRegNos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error registering student: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Update Button ─────────────────────────────────────────────────────
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbRegNo.SelectedItem == null)
            {
                MessageBox.Show("Please select a Registration Number to update.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateFields()) return;

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Registration SET
                        firstName=@fn, lastName=@ln, dateOfBirth=@dob, gender=@gen,
                        address=@addr, email=@em, mobilePhone=@mob, homePhone=@hp,
                        parentName=@pn, nic=@nic, contactNo=@cn
                        WHERE regNo=@r";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn",  txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln",  txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@dob", dtpDOB.Value.Date);
                        cmd.Parameters.AddWithValue("@gen", rbMale.Checked ? "Male" : "Female");
                        cmd.Parameters.AddWithValue("@addr",txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@em",  txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@mob", long.Parse(txtMobilePhone.Text.Trim()));
                        cmd.Parameters.AddWithValue("@hp",  string.IsNullOrWhiteSpace(txtHomePhone.Text) ? (object)DBNull.Value : long.Parse(txtHomePhone.Text.Trim()));
                        cmd.Parameters.AddWithValue("@pn",  txtParentName.Text.Trim());
                        cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim());
                        cmd.Parameters.AddWithValue("@cn",  long.Parse(txtContactNo.Text.Trim()));
                        cmd.Parameters.AddWithValue("@r",   cmbRegNo.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record updated successfully!",
                    "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadRegNos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Delete Button ─────────────────────────────────────────────────────
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbRegNo.SelectedItem == null)
            {
                MessageBox.Show("Please select a Registration Number to delete.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this record?\nThis action cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Registration WHERE regNo=@r";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@r", cmbRegNo.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record deleted successfully!",
                    "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadRegNos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Clear Button ──────────────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            cmbRegNo.SelectedIndex = -1;
            txtFirstName.Clear();
            txtLastName.Clear();
            dtpDOB.Value = DateTime.Today;
            rbMale.Checked = false;
            rbFemale.Checked = false;
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobilePhone.Clear();
            txtHomePhone.Clear();
            txtParentName.Clear();
            txtNIC.Clear();
            txtContactNo.Clear();
        }

        // ── Logout Link ───────────────────────────────────────────────────────
        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            _loginForm.Show();
        }

        // ── Exit Link ─────────────────────────────────────────────────────────
        private void lnkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the system?",
                "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }
    }
}
