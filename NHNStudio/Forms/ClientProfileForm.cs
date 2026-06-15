using System;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Models;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class ClientProfileForm : Form
    {
        private readonly User currentUser;
        private readonly DatabaseService dbService;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private DateTimePicker dtpDateOfBirth;
        private TextBox txtPreferences;
        private Button btnSave;
        private Button btnCancel;

        public ClientProfileForm(User user)
        {
            currentUser = user;
            dbService = new DatabaseService();
            InitializeComponent();
            SetupForm();
            LoadProfile();
        }

        private void SetupForm()
        {
            this.Text = "Edit Profile - NHN Studio";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Client Profile",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(180, 20),
                AutoSize = true
            };

            // Full Name
            var lblFullName = new Label { Text = "Full Name:", Location = new Point(50, 70), AutoSize = true };
            txtFullName = new TextBox { Location = new Point(50, 95), Size = new Size(380, 30), Font = new Font("Segoe UI", 10) };

            // Email
            var lblEmail = new Label { Text = "Email:", Location = new Point(50, 135), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(50, 160), Size = new Size(380, 30), Font = new Font("Segoe UI", 10), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241) };

            // Phone
            var lblPhone = new Label { Text = "Phone:", Location = new Point(50, 200), AutoSize = true };
            txtPhone = new TextBox { Location = new Point(50, 225), Size = new Size(380, 30), Font = new Font("Segoe UI", 10) };

            // Address
            var lblAddress = new Label { Text = "Address:", Location = new Point(50, 265), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(50, 290), Size = new Size(380, 30), Font = new Font("Segoe UI", 10) };

            // Date of Birth
            var lblDOB = new Label { Text = "Date of Birth:", Location = new Point(50, 330), AutoSize = true };
            dtpDateOfBirth = new DateTimePicker { Location = new Point(50, 355), Size = new Size(380, 30), Font = new Font("Segoe UI", 10) };

            // Preferences
            var lblPreferences = new Label { Text = "Photography Preferences:", Location = new Point(50, 395), AutoSize = true };
            txtPreferences = new TextBox { Location = new Point(50, 420), Size = new Size(380, 60), Font = new Font("Segoe UI", 10), Multiline = true };

            // Buttons
            btnSave = new Button
            {
                Text = "Save Profile",
                Size = new Size(180, 40),
                Location = new Point(50, 500),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(100, 40),
                Location = new Point(330, 500),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblFullName, txtFullName, lblEmail, txtEmail,
                lblPhone, txtPhone, lblAddress, txtAddress, lblDOB, dtpDateOfBirth,
                lblPreferences, txtPreferences, btnSave, btnCancel
            });
        }

        private void LoadProfile()
        {
            string query = @"SELECT u.FullName, u.Email, u.Phone, cp.Address, cp.DateOfBirth, cp.Preferences
                           FROM Users u
                           LEFT JOIN ClientProfiles cp ON u.UserID = cp.UserID
                           WHERE u.UserID = @UserID";

            var parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@UserID", currentUser.UserID)
            };

            var dataTable = dbService.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                txtFullName.Text = row["FullName"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtPhone.Text = row["Phone"]?.ToString();
                txtAddress.Text = row["Address"]?.ToString();

                if (row["DateOfBirth"] != DBNull.Value)
                    dtpDateOfBirth.Value = Convert.ToDateTime(row["DateOfBirth"]);

                txtPreferences.Text = row["Preferences"]?.ToString();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full name is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Update Users table
                string updateUser = @"UPDATE Users SET FullName = @FullName, Phone = @Phone 
                                    WHERE UserID = @UserID";

                var userParams = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@FullName", txtFullName.Text),
                    new System.Data.SqlClient.SqlParameter("@Phone", txtPhone.Text),
                    new System.Data.SqlClient.SqlParameter("@UserID", currentUser.UserID)
                };

                dbService.ExecuteNonQuery(updateUser, userParams);

                // Update ClientProfiles table
                string updateProfile = @"UPDATE ClientProfiles SET Address = @Address, 
                                       DateOfBirth = @DateOfBirth, Preferences = @Preferences 
                                       WHERE UserID = @UserID";

                var profileParams = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@Address", txtAddress.Text ?? (object)DBNull.Value),
                    new System.Data.SqlClient.SqlParameter("@DateOfBirth", dtpDateOfBirth.Value),
                    new System.Data.SqlClient.SqlParameter("@Preferences", txtPreferences.Text ?? (object)DBNull.Value),
                    new System.Data.SqlClient.SqlParameter("@UserID", currentUser.UserID)
                };

                dbService.ExecuteNonQuery(updateProfile, profileParams);

                MessageBox.Show("Profile updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
