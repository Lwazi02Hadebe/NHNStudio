using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using NHNStudio.Models;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthenticationService authService;
        private Panel panelLeft;
        private Panel panelRight;
        private PictureBox pictureBox;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblRegisterLink;

        public LoginForm()
        {
            InitializeComponent();
            authService = new AuthenticationService();
            SetupModernForm();
        }

        private void SetupModernForm()
        {
            this.Text = "NHN Studio - Photography Management";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            // Add shadow effect
            this.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid);
            };

            // Left Panel - Brand/Image Side
            panelLeft = new Panel
            {
                Size = new Size(400, 550),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            // Decorative gradient in left panel
            panelLeft.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    panelLeft.ClientRectangle,
                    Color.FromArgb(52, 73, 94),
                    Color.FromArgb(44, 62, 80),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, panelLeft.ClientRectangle);
                }
            };

            // Company Logo/Icon
            var lblIcon = new Label
            {
                Text = "📸",
                Font = new Font("Segoe UI", 48, FontStyle.Regular),
                ForeColor = Color.White,
                Size = new Size(100, 80),
                Location = new Point(150, 100),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblBrand = new Label
            {
                Text = "NHN STUDIO",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(350, 50),
                Location = new Point(25, 200),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblBrandDesc = new Label
            {
                Text = "Professional Photography",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(189, 195, 199),
                Size = new Size(350, 60),
                Location = new Point(25, 260),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblCopyright = new Label
            {
                Text = "© 2026 NHN Studio. All rights reserved.",
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = Color.FromArgb(149, 165, 166),
                Size = new Size(350, 30),
                Location = new Point(25, 480),
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelLeft.Controls.AddRange(new Control[] { lblIcon, lblBrand, lblBrandDesc, lblCopyright });

            // Right Panel - Login Form
            panelRight = new Panel
            {
                Size = new Size(500, 550),
                Location = new Point(400, 0),
                BackColor = Color.White
            };

            // Welcome Text
            var lblWelcome = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(400, 40),
                Location = new Point(50, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblSignIn = new Label
            {
                Text = "Sign in to your account to continue",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                Size = new Size(400, 25),
                Location = new Point(50, 100),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Username Field with Icon
            var panelUsername = new Panel
            {
                Size = new Size(400, 50),
                Location = new Point(50, 160),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblUserIcon = new Label
            {
                Text = "👤",
                Font = new Font("Segoe UI", 14),
                Size = new Size(40, 48),
                Location = new Point(5, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(52, 152, 219)
            };

            txtUsername = new TextBox
            {
                Size = new Size(340, 48),
                Location = new Point(50, 0),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(248, 249, 250),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            txtUsername.TextChanged += (s, e) => txtUsername.ForeColor = Color.FromArgb(44, 62, 80);

            panelUsername.Controls.AddRange(new Control[] { lblUserIcon, txtUsername });

            // Password Field with Icon
            var panelPassword = new Panel
            {
                Size = new Size(400, 50),
                Location = new Point(50, 230),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblPassIcon = new Label
            {
                Text = "🔒",
                Font = new Font("Segoe UI", 14),
                Size = new Size(40, 48),
                Location = new Point(5, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(52, 152, 219)
            };

            txtPassword = new TextBox
            {
                Size = new Size(340, 48),
                Location = new Point(50, 0),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●',
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(248, 249, 250),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            panelPassword.Controls.AddRange(new Control[] { lblPassIcon, txtPassword });

            // Login Button
            btnLogin = new Button
            {
                Text = "SIGN IN",
                Size = new Size(400, 48),
                Location = new Point(50, 320),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(41, 128, 185);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(52, 152, 219);

            // Separator
            var separator = new Label
            {
                Text = "━━━━━━━━━━━━  OR  ━━━━━━━━━━━━",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(189, 195, 199),
                Size = new Size(400, 30),
                Location = new Point(50, 390),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Register Button
            btnRegister = new Button
            {
                Text = "CREATE NEW ACCOUNT",
                Size = new Size(400, 48),
                Location = new Point(50, 430),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 152, 219),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 2, BorderColor = Color.FromArgb(52, 152, 219) }
            };
            btnRegister.Click += BtnRegister_Click;
            btnRegister.MouseEnter += (s, e) =>
            {
                btnRegister.BackColor = Color.FromArgb(52, 152, 219);
                btnRegister.ForeColor = Color.White;
            };
            btnRegister.MouseLeave += (s, e) =>
            {
                btnRegister.BackColor = Color.White;
                btnRegister.ForeColor = Color.FromArgb(52, 152, 219);
            };

            // Add controls to right panel
            panelRight.Controls.AddRange(new Control[] {
                lblWelcome, lblSignIn, panelUsername, panelPassword,
                btnLogin, separator, btnRegister
            });

            // Add panels to form
            this.Controls.Add(panelLeft);
            this.Controls.Add(panelRight);

            // Allow form dragging (since border is none)
            bool dragging = false;
            Point dragStart = Point.Empty;

            this.MouseDown += (s, e) => { dragging = true; dragStart = e.Location; };
            this.MouseMove += (s, e) => { if (dragging) this.Location = new Point(this.Location.X + e.X - dragStart.X, this.Location.Y + e.Y - dragStart.Y); };
            this.MouseUp += (s, e) => dragging = false;

            panelLeft.MouseDown += (s, e) => { dragging = true; dragStart = e.Location; };
            panelLeft.MouseMove += (s, e) => { if (dragging) this.Location = new Point(this.Location.X + e.X - dragStart.X, this.Location.Y + e.Y - dragStart.Y); };
            panelLeft.MouseUp += (s, e) => dragging = false;

            panelRight.MouseDown += (s, e) => { dragging = true; dragStart = e.Location; };
            panelRight.MouseMove += (s, e) => { if (dragging) this.Location = new Point(this.Location.X + e.X - dragStart.X, this.Location.Y + e.Y - dragStart.Y); };
            panelRight.MouseUp += (s, e) => dragging = false;

            // Set tab order
            txtUsername.TabIndex = 0;
            txtPassword.TabIndex = 1;
            btnLogin.TabIndex = 2;
            btnRegister.TabIndex = 3;

            // Add close button
            var btnClose = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(149, 165, 166),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Location = new Point(460, 0),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnClose.Click += (s, e) => Application.Exit();
            btnClose.MouseEnter += (s, e) => { btnClose.ForeColor = Color.FromArgb(231, 76, 60); btnClose.BackColor = Color.FromArgb(236, 240, 241); };
            btnClose.MouseLeave += (s, e) => { btnClose.ForeColor = Color.FromArgb(149, 165, 166); btnClose.BackColor = Color.Transparent; };

            panelRight.Controls.Add(btnClose);
            btnClose.BringToFront();

            // Enter key to login
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    BtnLogin_Click(this, EventArgs.Empty);
            };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowError("Please enter both username and password.");
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                User user = authService.Authenticate(txtUsername.Text.Trim(), txtPassword.Text);
                Cursor = Cursors.Default;

                if (user != null)
                {
                    this.Hide();
                    if (user.Role == "Manager")
                    {
                        var managerDashboard = new ManagerDashboard(user);
                        managerDashboard.FormClosed += (s, args) => this.Close();
                        managerDashboard.Show();
                    }
                    else
                    {
                        var clientDashboard = new ClientDashboard(user);
                        clientDashboard.FormClosed += (s, args) => this.Close();
                        clientDashboard.Show();
                    }
                }
                else
                {
                    ShowError("Invalid username or password.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                ShowError($"Connection error: {ex.Message}");
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var registrationForm = new RegistrationForm();
            registrationForm.ShowDialog();
        }

        private void ShowError(string message)
        {
            var errorForm = new Form
            {
                Size = new Size(350, 120),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                BackColor = Color.White
            };

            var lblError = new Label
            {
                Text = message,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(20, 20),
                Size = new Size(310, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnOK = new Button
            {
                Text = "OK",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Size = new Size(100, 30),
                Location = new Point(125, 70),
                FlatAppearance = { BorderSize = 0 }
            };
            btnOK.Click += (s, e) => errorForm.Close();

            errorForm.Controls.AddRange(new Control[] { lblError, btnOK });
            errorForm.ShowDialog();
        }
    }
}