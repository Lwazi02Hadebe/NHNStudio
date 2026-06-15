using System;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Models;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class ClientDashboard : Form
    {
        private readonly User currentUser;
        private readonly BookingService bookingService;
        private readonly DatabaseService dbService;
        private DataGridView dgvBookings;
        private Button btnNewBooking;
        private Button btnViewReceipt;
        private Button btnRefresh;
        private Button btnLogout;
        private Label lblWelcome;
        private Label lblMyBookings;
        private Panel panelHeader;
        private Panel panelButtons;

        public ClientDashboard(User user)
        {
            InitializeComponent();
            currentUser = user;
            bookingService = new BookingService();
            dbService = new DatabaseService();
            SetupForm();
            LoadBookings();
        }

        private void SetupForm()
        {
            this.Text = $"NHN Studio - Client Dashboard - {currentUser.FullName}";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // ===== HEADER PANEL =====
            panelHeader = new Panel
            {
                Size = new Size(1000, 80),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            lblWelcome = new Label
            {
                Text = $"👋 Welcome, {currentUser.FullName}!",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            panelHeader.Controls.Add(lblWelcome);

            // ===== BUTTONS PANEL =====
            panelButtons = new Panel
            {
                Size = new Size(1000, 60),
                Location = new Point(0, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // New Booking Button
            btnNewBooking = new Button
            {
                Text = "📸 New Booking",
                Size = new Size(150, 42),
                Location = new Point(30, 9),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnNewBooking.Click += BtnNewBooking_Click;
            btnNewBooking.MouseEnter += (s, e) => btnNewBooking.BackColor = Color.FromArgb(39, 174, 96);
            btnNewBooking.MouseLeave += (s, e) => btnNewBooking.BackColor = Color.FromArgb(46, 204, 113);

            // View Receipt Button
            btnViewReceipt = new Button
            {
                Text = "📄 View Receipt",
                Size = new Size(150, 42),
                Location = new Point(200, 9),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnViewReceipt.Click += BtnViewReceipt_Click;
            btnViewReceipt.MouseEnter += (s, e) => btnViewReceipt.BackColor = Color.FromArgb(41, 128, 185);
            btnViewReceipt.MouseLeave += (s, e) => btnViewReceipt.BackColor = Color.FromArgb(52, 152, 219);

            // Refresh Button
            btnRefresh = new Button
            {
                Text = "🔄 Refresh",
                Size = new Size(120, 42),
                Location = new Point(370, 9),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnRefresh.Click += (s, e) => LoadBookings();
            btnRefresh.MouseEnter += (s, e) => btnRefresh.BackColor = Color.FromArgb(142, 68, 173);
            btnRefresh.MouseLeave += (s, e) => btnRefresh.BackColor = Color.FromArgb(155, 89, 182);

            // Logout Button
            btnLogout = new Button
            {
                Text = "🚪 Logout",
                Size = new Size(120, 42),
                Location = new Point(850, 9),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnLogout.Click += BtnLogout_Click;
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(231, 76, 60);

            panelButtons.Controls.AddRange(new Control[] {
                btnNewBooking, btnViewReceipt, btnRefresh, btnLogout
            });

            // ===== MY BOOKINGS LABEL =====
            lblMyBookings = new Label
            {
                Text = "📋 My Bookings",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 155),
                Size = new Size(300, 35),
                BackColor = Color.Transparent
            };

            var lblSubtitle = new Label
            {
                Text = "View and manage all your photography bookings",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(30, 190),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // ===== BOOKINGS DATAGRIDVIEW =====
            dgvBookings = new DataGridView
            {
                Location = new Point(30, 220),
                Size = new Size(940, 390),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10),
                RowHeadersVisible = false
            };

            // Style the DataGridView
            dgvBookings.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            dgvBookings.EnableHeadersVisualStyles = false;
            dgvBookings.ColumnHeadersHeight = 40;
            dgvBookings.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 241);
            dgvBookings.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dgvBookings.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvBookings.RowTemplate.Height = 40;
            dgvBookings.GridColor = Color.FromArgb(236, 240, 241);

            // ===== ADD ALL CONTROLS TO FORM =====
            this.Controls.AddRange(new Control[] {
                panelHeader,
                panelButtons,
                lblMyBookings,
                lblSubtitle,
                dgvBookings
            });

            // Ensure the label is on top
            lblMyBookings.BringToFront();
        }

        private void LoadBookings()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var bookings = bookingService.GetClientBookings(currentUser.UserID);

                if (bookings != null && bookings.Count > 0)
                {
                    dgvBookings.DataSource = bookings;
                    dgvBookings.Visible = true;

                    // Hide unnecessary columns
                    if (dgvBookings.Columns.Contains("BookingID"))
                        dgvBookings.Columns["BookingID"].Visible = false;
                    if (dgvBookings.Columns.Contains("UserID"))
                        dgvBookings.Columns["UserID"].Visible = false;
                    if (dgvBookings.Columns.Contains("PackageID"))
                        dgvBookings.Columns["PackageID"].Visible = false;
                    if (dgvBookings.Columns.Contains("ClientName"))
                        dgvBookings.Columns["ClientName"].Visible = false;

                    // Format columns
                    if (dgvBookings.Columns.Contains("PackageName"))
                        dgvBookings.Columns["PackageName"].HeaderText = "Package";

                    if (dgvBookings.Columns.Contains("ShootType"))
                        dgvBookings.Columns["ShootType"].HeaderText = "Shoot Type";

                    if (dgvBookings.Columns.Contains("ShootDate"))
                    {
                        dgvBookings.Columns["ShootDate"].HeaderText = "Shoot Date";
                        dgvBookings.Columns["ShootDate"].DefaultCellStyle.Format = "dd MMMM yyyy";
                    }

                    if (dgvBookings.Columns.Contains("BookingDate"))
                    {
                        dgvBookings.Columns["BookingDate"].HeaderText = "Booked On";
                        dgvBookings.Columns["BookingDate"].DefaultCellStyle.Format = "dd MMM yyyy";
                    }

                    if (dgvBookings.Columns.Contains("TotalAmount"))
                    {
                        dgvBookings.Columns["TotalAmount"].HeaderText = "Amount (ZAR)";
                        dgvBookings.Columns["TotalAmount"].DefaultCellStyle.Format = "R #,##0.00";
                        dgvBookings.Columns["TotalAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (dgvBookings.Columns.Contains("Status"))
                    {
                        dgvBookings.Columns["Status"].HeaderText = "Status";
                        dgvBookings.Columns["Status"].Width = 100;
                    }

                    if (dgvBookings.Columns.Contains("Location"))
                        dgvBookings.Columns["Location"].HeaderText = "Location";

                    // Color code status
                    dgvBookings.CellFormatting += (s, e) =>
                    {
                        if (e.ColumnIndex >= 0 && dgvBookings.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
                        {
                            string status = e.Value.ToString();
                            switch (status)
                            {
                                case "Approved":
                                    e.CellStyle.ForeColor = Color.FromArgb(46, 204, 113);
                                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                                    break;
                                case "Pending":
                                    e.CellStyle.ForeColor = Color.FromArgb(241, 196, 15);
                                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                                    break;
                                case "Rejected":
                                    e.CellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                                    break;
                                case "Completed":
                                    e.CellStyle.ForeColor = Color.FromArgb(52, 152, 219);
                                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                                    break;
                            }
                        }
                    };
                }
                else
                {
                    dgvBookings.DataSource = null;
                    dgvBookings.Visible = false;

                    // Show a message that there are no bookings
                    var lblNoBookings = new Label
                    {
                        Text = "🎉 You don't have any bookings yet!\n\nClick 'New Booking' to create your first photography session.",
                        Font = new Font("Segoe UI", 12),
                        ForeColor = Color.FromArgb(127, 140, 141),
                        Location = new Point(200, 350),
                        Size = new Size(600, 80),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Name = "lblNoBookings"
                    };

                    // Remove old "no bookings" label if exists
                    var existingLabel = this.Controls.Find("lblNoBookings", true);
                    foreach (var ctrl in existingLabel)
                        this.Controls.Remove(ctrl);

                    this.Controls.Add(lblNoBookings);
                    lblNoBookings.BringToFront();
                }

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Error loading bookings: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNewBooking_Click(object sender, EventArgs e)
        {
            var bookingForm = new BookingForm(currentUser);
            if (bookingForm.ShowDialog() == DialogResult.OK)
            {
                LoadBookings();
                MessageBox.Show("✅ Booking created successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnViewReceipt_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                var row = dgvBookings.SelectedRows[0];
                int bookingId = Convert.ToInt32(row.Cells["BookingID"].Value);

                string query = "SELECT PaymentID FROM Payments WHERE BookingID = @BookingID AND Status = 'Completed'";
                var parameters = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@BookingID", bookingId)
                };
                var result = dbService.ExecuteScalar(query, parameters);

                if (result != null)
                {
                    int paymentId = Convert.ToInt32(result);
                    var pdfService = new PDFService();
                    string filePath = pdfService.GenerateReceiptPDF(paymentId);

                    if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                    {
                        System.Diagnostics.Process.Start(filePath);
                        MessageBox.Show("Receipt opened successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No payment found for this booking.\nPlease complete the payment first.",
                        "No Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("⚠️ Please select a booking first to view its receipt.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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