using System;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Models;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class RegistrationForm : Form
    {
        private readonly AuthenticationService authService;

        public RegistrationForm()
        {
            authService = new AuthenticationService();
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Register - NHN Studio";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Client Registration",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(150, 20),
                AutoSize = true
            };

            // Username
            var lblUsername = new Label { Text = "Username:", Location = new Point(80, 70), AutoSize = true };
            var txtUsername = new TextBox { Location = new Point(80, 95), Size = new Size(320, 30) };

            // Password
            var lblPassword = new Label { Text = "Password:", Location = new Point(80, 135), AutoSize = true };
            var txtPassword = new TextBox { Location = new Point(80, 160), Size = new Size(320, 30), PasswordChar = '•' };

            // Confirm Password
            var lblConfirm = new Label { Text = "Confirm Password:", Location = new Point(80, 200), AutoSize = true };
            var txtConfirm = new TextBox { Location = new Point(80, 225), Size = new Size(320, 30), PasswordChar = '•' };

            // Full Name
            var lblName = new Label { Text = "Full Name:", Location = new Point(80, 265), AutoSize = true };
            var txtName = new TextBox { Location = new Point(80, 290), Size = new Size(320, 30) };

            // Email
            var lblEmail = new Label { Text = "Email:", Location = new Point(80, 330), AutoSize = true };
            var txtEmail = new TextBox { Location = new Point(80, 355), Size = new Size(320, 30) };

            // Phone
            var lblPhone = new Label { Text = "Phone:", Location = new Point(80, 395), AutoSize = true };
            var txtPhone = new TextBox { Location = new Point(80, 420), Size = new Size(320, 30) };

            var btnRegister = new Button
            {
                Text = "Register",
                Size = new Size(320, 40),
                Location = new Point(80, 465),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtPassword.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtPassword.Text.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = new User
                {
                    Username = txtUsername.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    FullName = txtName.Text.Trim(),
                    Phone = txtPhone.Text.Trim()
                };

                if (authService.RegisterClient(user, txtPassword.Text))
                {
                    MessageBox.Show("Registration successful! You can now login.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username or email already exists.", "Registration Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            this.Controls.AddRange(new Control[] {
                lblTitle, lblUsername, txtUsername, lblPassword, txtPassword,
                lblConfirm, txtConfirm, lblName, txtName, lblEmail, txtEmail,
                lblPhone, txtPhone, btnRegister
            });
        }
    }
}
