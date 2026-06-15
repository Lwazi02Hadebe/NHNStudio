using System;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Models;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class ChangePasswordForm : Form
    {
        private readonly User currentUser;
        private readonly AuthenticationService authService;

        public ChangePasswordForm(User user)
        {
            currentUser = user;
            authService = new AuthenticationService();
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Change Password";
            this.Size = new Size(400, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Change Password",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(120, 20),
                AutoSize = true
            };

            var lblOld = new Label { Text = "Current Password:", Location = new Point(50, 70), AutoSize = true };
            var txtOld = new TextBox { Location = new Point(50, 95), Size = new Size(280, 30), PasswordChar = '•' };

            var lblNew = new Label { Text = "New Password:", Location = new Point(50, 135), AutoSize = true };
            var txtNew = new TextBox { Location = new Point(50, 160), Size = new Size(280, 30), PasswordChar = '•' };

            var lblConfirm = new Label { Text = "Confirm Password:", Location = new Point(50, 200), AutoSize = true };
            var txtConfirm = new TextBox { Location = new Point(50, 225), Size = new Size(280, 30), PasswordChar = '•' };

            var btnChange = new Button
            {
                Text = "Change Password",
                Size = new Size(280, 35),
                Location = new Point(50, 270),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnChange.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtOld.Text) ||
                    string.IsNullOrWhiteSpace(txtNew.Text))
                {
                    MessageBox.Show("Please fill all fields.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtNew.Text != txtConfirm.Text)
                {
                    MessageBox.Show("New passwords do not match.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (authService.ChangePassword(currentUser.UserID, txtOld.Text, txtNew.Text))
                {
                    MessageBox.Show("Password changed successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Current password is incorrect.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            this.Controls.AddRange(new Control[] {
                lblTitle, lblOld, txtOld, lblNew, txtNew,
                lblConfirm, txtConfirm, btnChange
            });
        }
    }
}
