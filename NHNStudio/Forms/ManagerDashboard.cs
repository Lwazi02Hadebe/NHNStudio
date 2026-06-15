using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Models;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class ManagerDashboard : Form
    {
        private readonly User currentUser;
        private readonly BookingService bookingService;
        private readonly DatabaseService dbService;
        private TabControl tabControl;
        private DataGridView dgvBookings;
        private DataGridView dgvClients;
        private Button btnApprove;
        private Button btnReject;
        private Button btnReport;
        private Button btnManagePrices;
        private Button btnChangePassword;
        private Button btnRefresh;
        private Button btnLogout;
        private Label lblStats;
        private Panel panelButtons;

        public ManagerDashboard(User user)
        {
            currentUser = user;
            bookingService = new BookingService();
            dbService = new DatabaseService();
            InitializeComponent();
            SetupForm();
            LoadBookings();
            LoadStatistics();
        }

        private void SetupForm()
        {
            this.Text = $"NHN Studio - Manager Dashboard - {currentUser.FullName}";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Header
            var panelHeader = new Panel
            {
                Size = new Size(1200, 80),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            var lblTitle = new Label
            {
                Text = "🎯 NHN Studio - Management Dashboard",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 18)
            };
            panelHeader.Controls.Add(lblTitle);

            // Statistics Panel
            lblStats = new Label
            {
                Size = new Size(1140, 60),
                Location = new Point(30, 95),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(236, 240, 241),
                BorderStyle = BorderStyle.None,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            // Tab Control
            tabControl = new TabControl
            {
                Size = new Size(1140, 450),
                Location = new Point(30, 170),
                Font = new Font("Segoe UI", 10)
            };

            // Bookings Tab
            var tabBookings = new TabPage("📋 Bookings Management");
            SetupBookingsTab(tabBookings);
            tabControl.TabPages.Add(tabBookings);

            // Clients Tab
            var tabClients = new TabPage("👥 Client Profiles");
            SetupClientsTab(tabClients);
            tabControl.TabPages.Add(tabClients);

            // Price List Tab
            var tabPrices = new TabPage("📦 Price Management");
            SetupPricesTab(tabPrices);
            tabControl.TabPages.Add(tabPrices);

            // Financial Tab
            var tabFinancial = new TabPage("💰 Financial Overview");
            SetupFinancialTab(tabFinancial);
            tabControl.TabPages.Add(tabFinancial);

            // Buttons Panel
            panelButtons = new Panel
            {
                Size = new Size(1140, 60),
                Location = new Point(30, 635),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            // Approve Button
            btnApprove = new Button
            {
                Text = "✅ Approve Booking",
                Size = new Size(160, 42),
                Location = new Point(10, 9),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnApprove.Click += BtnApprove_Click;
            btnApprove.MouseEnter += (s, e) => btnApprove.BackColor = Color.FromArgb(39, 174, 96);
            btnApprove.MouseLeave += (s, e) => btnApprove.BackColor = Color.FromArgb(46, 204, 113);

            // Reject Button
            btnReject = new Button
            {
                Text = "❌ Reject Booking",
                Size = new Size(160, 42),
                Location = new Point(185, 9),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnReject.Click += BtnReject_Click;
            btnReject.MouseEnter += (s, e) => btnReject.BackColor = Color.FromArgb(192, 57, 43);
            btnReject.MouseLeave += (s, e) => btnReject.BackColor = Color.FromArgb(231, 76, 60);

            // Generate Report Button
            btnReport = new Button
            {
                Text = "📊 Financial Report",
                Size = new Size(160, 42),
                Location = new Point(360, 9),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnReport.Click += BtnReport_Click;
            btnReport.MouseEnter += (s, e) => btnReport.BackColor = Color.FromArgb(41, 128, 185);
            btnReport.MouseLeave += (s, e) => btnReport.BackColor = Color.FromArgb(52, 152, 219);

            // Manage Prices Button
            btnManagePrices = new Button
            {
                Text = "📦 Manage Prices",
                Size = new Size(160, 42),
                Location = new Point(535, 9),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnManagePrices.Click += BtnManagePrices_Click;
            btnManagePrices.MouseEnter += (s, e) => btnManagePrices.BackColor = Color.FromArgb(142, 68, 173);
            btnManagePrices.MouseLeave += (s, e) => btnManagePrices.BackColor = Color.FromArgb(155, 89, 182);

            // Change Password Button
            btnChangePassword = new Button
            {
                Text = "🔒 Password",
                Size = new Size(160, 42),
                Location = new Point(710, 9),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnChangePassword.Click += BtnChangePassword_Click;
            btnChangePassword.MouseEnter += (s, e) => btnChangePassword.BackColor = Color.FromArgb(243, 156, 18);
            btnChangePassword.MouseLeave += (s, e) => btnChangePassword.BackColor = Color.FromArgb(241, 196, 15);

            // Refresh Button
            btnRefresh = new Button
            {
                Text = "🔄 Refresh",
                Size = new Size(140, 42),
                Location = new Point(885, 9),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnRefresh.Click += BtnRefresh_Click;

            // Logout Button
            btnLogout = new Button
            {
                Text = "🚪 Logout",
                Size = new Size(100, 42),
                Location = new Point(1030, 9),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnLogout.Click += BtnLogout_Click;
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(127, 140, 141);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(149, 165, 166);

            // Add buttons to panel
            panelButtons.Controls.AddRange(new Control[] {
                btnApprove, btnReject, btnReport, btnManagePrices,
                btnChangePassword, btnRefresh, btnLogout
            });

            // Add all controls to form
            this.Controls.Add(panelHeader);
            this.Controls.Add(lblStats);
            this.Controls.Add(tabControl);
            this.Controls.Add(panelButtons);

            // Setup keyboard shortcuts
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.R)
                    BtnRefresh_Click(s, e);
                if (e.Control && e.KeyCode == Keys.P)
                    BtnManagePrices_Click(s, e);
            };
        }

        private void SetupBookingsTab(TabPage tab)
        {
            dgvBookings = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.None
            };

            // Style the DataGridView
            dgvBookings.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            dgvBookings.EnableHeadersVisualStyles = false;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 241);
            dgvBookings.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dgvBookings.RowTemplate.Height = 30;

            tab.Controls.Add(dgvBookings);
        }

        private void SetupClientsTab(TabPage tab)
        {
            dgvClients = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.None
            };

            // Style the DataGridView
            dgvClients.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            dgvClients.EnableHeadersVisualStyles = false;
            dgvClients.RowHeadersVisible = false;
            dgvClients.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 241);
            dgvClients.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dgvClients.RowTemplate.Height = 30;

            tab.Controls.Add(dgvClients);
            LoadClients();
        }

        private void SetupPricesTab(TabPage tab)
        {
            tab.BackColor = Color.White;

            // Info Panel
            var infoPanel = new Panel
            {
                Size = new Size(1100, 100),
                Location = new Point(20, 20),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            var lblPriceTitle = new Label
            {
                Text = "📦 Price Package Management",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 15),
                AutoSize = true
            };

            var lblPriceDesc = new Label
            {
                Text = "Add, edit, or remove photography packages and pricing. All prices are in South African Rand (ZAR).",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(20, 55),
                Size = new Size(800, 30)
            };

            infoPanel.Controls.AddRange(new Control[] { lblPriceTitle, lblPriceDesc });

            // Price Management Buttons
            var btnOpenPriceManager = new Button
            {
                Text = "📦 Open Price Package Manager",
                Size = new Size(280, 50),
                Location = new Point(20, 150),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnOpenPriceManager.Click += (s, e) =>
            {
                var priceListManager = new PriceListManager();
                priceListManager.ShowDialog();
                LoadStatistics();
            };
            btnOpenPriceManager.MouseEnter += (s, e) => btnOpenPriceManager.BackColor = Color.FromArgb(142, 68, 173);
            btnOpenPriceManager.MouseLeave += (s, e) => btnOpenPriceManager.BackColor = Color.FromArgb(155, 89, 182);

            var btnQuickAdd = new Button
            {
                Text = "➕ Quick Add Package",
                Size = new Size(220, 50),
                Location = new Point(320, 150),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnQuickAdd.Click += (s, e) =>
            {
                var addForm = new AddEditPackageForm();
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadStatistics();
                    MessageBox.Show("Package added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            btnQuickAdd.MouseEnter += (s, e) => btnQuickAdd.BackColor = Color.FromArgb(39, 174, 96);
            btnQuickAdd.MouseLeave += (s, e) => btnQuickAdd.BackColor = Color.FromArgb(46, 204, 113);

            var btnManageShootTypes = new Button
            {
                Text = "📋 Manage Shoot Types",
                Size = new Size(220, 50),
                Location = new Point(560, 150),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnManageShootTypes.Click += (s, e) =>
            {
                var shootTypeManager = new ShootTypeManager();
                shootTypeManager.ShowDialog();
            };
            btnManageShootTypes.MouseEnter += (s, e) => btnManageShootTypes.BackColor = Color.FromArgb(41, 128, 185);
            btnManageShootTypes.MouseLeave += (s, e) => btnManageShootTypes.BackColor = Color.FromArgb(52, 152, 219);

            // Quick Stats Panel
            var statsPanel = new Panel
            {
                Size = new Size(1100, 150),
                Location = new Point(20, 230),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            var lblQuickStats = new Label
            {
                Text = "Package Statistics",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 15),
                AutoSize = true
            };

            // Load quick stats
            try
            {
                string query = @"SELECT 
                    COUNT(*) as TotalPackages,
                    COUNT(CASE WHEN IsActive = 1 THEN 1 END) as ActivePackages,
                    MIN(Price) as MinPrice,
                    MAX(Price) as MaxPrice,
                    AVG(Price) as AvgPrice
                FROM PricePackages";

                var stats = dbService.ExecuteQuery(query);
                if (stats.Rows.Count > 0)
                {
                    var row = stats.Rows[0];
                    var lblStatsDetail = new Label
                    {
                        Text = $"Total Packages: {row["TotalPackages"]}  |  " +
                               $"Active: {row["ActivePackages"]}  |  " +
                               $"Price Range: R {Convert.ToDecimal(row["MinPrice"]):N2} - R {Convert.ToDecimal(row["MaxPrice"]):N2}  |  " +
                               $"Average: R {Convert.ToDecimal(row["AvgPrice"]):N2}",
                        Font = new Font("Segoe UI", 11),
                        ForeColor = Color.FromArgb(52, 73, 94),
                        Location = new Point(20, 60),
                        Size = new Size(1060, 30)
                    };
                    statsPanel.Controls.Add(lblStatsDetail);
                }
            }
            catch { }

            statsPanel.Controls.Add(lblQuickStats);

            // Add all controls to the tab
            tab.Controls.AddRange(new Control[] {
                infoPanel, btnOpenPriceManager, btnQuickAdd,
                btnManageShootTypes, statsPanel
            });
        }

        private void SetupFinancialTab(TabPage tab)
        {
            tab.BackColor = Color.White;

            var lblFinancialTitle = new Label
            {
                Text = "💰 Financial Overview",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 20),
                AutoSize = true
            };

            var btnGenerateFinancialReport = new Button
            {
                Text = "📊 Generate Full Financial Report",
                Size = new Size(300, 50),
                Location = new Point(20, 80),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnGenerateFinancialReport.Click += BtnReport_Click;

            var btnViewReports = new Button
            {
                Text = "📄 View Saved Reports",
                Size = new Size(300, 50),
                Location = new Point(340, 80),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnViewReports.Click += (s, e) =>
            {
                var reportViewer = new ReportViewer();
                reportViewer.ShowDialog();
            };

            tab.Controls.AddRange(new Control[] {
                lblFinancialTitle, btnGenerateFinancialReport, btnViewReports
            });
        }

        private void LoadBookings()
        {
            var bookings = bookingService.GetAllBookings();
            dgvBookings.DataSource = bookings;

            // Format columns
            if (dgvBookings.Columns.Contains("TotalAmount"))
            {
                dgvBookings.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                dgvBookings.Columns["TotalAmount"].HeaderText = "Amount (ZAR)";
            }
        }

        private void LoadClients()
        {
            string query = @"SELECT u.UserID, u.FullName, u.Email, u.Phone, 
                           cp.Address, cp.DateOfBirth, cp.Preferences,
                           (SELECT COUNT(*) FROM Bookings WHERE UserID = u.UserID) as TotalBookings
                           FROM Users u
                           LEFT JOIN ClientProfiles cp ON u.UserID = cp.UserID
                           WHERE u.Role = 'Client' AND u.IsActive = 1";

            var clients = dbService.ExecuteQuery(query);
            dgvClients.DataSource = clients;
        }

        private void LoadStatistics()
        {
            try
            {
                string query = @"SELECT 
                    (SELECT COUNT(*) FROM Bookings WHERE Status = 'Pending') as PendingBookings,
                    (SELECT COUNT(*) FROM Bookings WHERE Status = 'Approved') as ApprovedBookings,
                    (SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE Status = 'Completed') as TotalRevenue,
                    (SELECT COUNT(*) FROM Users WHERE Role = 'Client') as TotalClients";

                var stats = dbService.ExecuteQuery(query);

                if (stats.Rows.Count > 0)
                {
                    var row = stats.Rows[0];
                    decimal revenue = Convert.ToDecimal(row["TotalRevenue"]);
                    lblStats.Text = $"  📊 Pending Bookings: {row["PendingBookings"]}  |  " +
                                   $"✅ Approved: {row["ApprovedBookings"]}  |  " +
                                   $"💰 Total Revenue: R {revenue:N2}  |  " +
                                   $"👥 Total Clients: {row["TotalClients"]}";
                }
            }
            catch (Exception ex)
            {
                lblStats.Text = "Statistics temporarily unavailable";
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            UpdateBookingStatus("Approved");
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            UpdateBookingStatus("Rejected");
        }

        private void UpdateBookingStatus(string status)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                var row = dgvBookings.SelectedRows[0];
                int bookingId = Convert.ToInt32(row.Cells["BookingID"].Value);

                var result = MessageBox.Show(
                    $"Are you sure you want to {status.ToLower()} this booking?",
                    "Confirm Action",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (bookingService.UpdateBookingStatus(bookingId, status))
                    {
                        MessageBox.Show($"Booking {status.ToLower()} successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBookings();
                        LoadStatistics();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a booking first.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnManagePrices_Click(object sender, EventArgs e)
        {
            var priceListManager = new PriceListManager();
            priceListManager.ShowDialog();
            LoadStatistics();
        }

        private void BtnReport_Click(object sender, EventArgs e)
        {
            try
            {
                var pdfService = new PDFService();
                string reportPath = pdfService.GenerateFinancialReport(
                    DateTime.Now.AddMonths(-1), DateTime.Now);

                if (!string.IsNullOrEmpty(reportPath) && System.IO.File.Exists(reportPath))
                {
                    MessageBox.Show("Financial report generated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(reportPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadBookings();
            LoadClients();
            LoadStatistics();
            MessageBox.Show("Dashboard refreshed successfully!", "Refresh",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            var changePasswordForm = new ChangePasswordForm(currentUser);
            changePasswordForm.ShowDialog();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                var loginForm = new LoginForm();
                loginForm.FormClosed += (s, args) => this.Close();
                loginForm.Show();
            }
        }
    }
}