using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Services;
using NHNStudio.Models;

namespace NHNStudio.Forms
{
    public partial class BookingForm : Form
    {
        private readonly User currentUser;
        private readonly BookingService bookingService;
        private readonly DatabaseService dbService;
        private ComboBox cmbPackage;
        private DateTimePicker dtpShootDate;
        private TextBox txtLocation;
        private TextBox txtSpecialRequests;
        private Label lblTotalAmount;
        private Button btnSubmit;
        private Button btnCancel;
        private DataTable packages;
        private int packageId;
        private decimal totalAmount;

        public BookingForm(User user)
        {
            currentUser = user;
            bookingService = new BookingService();
            dbService = new DatabaseService();
            InitializeComponent();
            SetupForm();
            LoadPackages();
        }

        private void SetupForm()
        {
            this.Text = "New Booking - NHN Studio";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Create New Booking",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 20),
                Size = new Size(300, 30)
            };

            // Package
            var lblPackage = new Label
            {
                Text = "Select Package:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 70),
                AutoSize = true
            };

            cmbPackage = new ComboBox
            {
                Size = new Size(300, 30),
                Location = new Point(30, 95),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPackage.SelectedIndexChanged += CmbPackage_SelectedIndexChanged;

            // Shoot Date
            var lblShootDate = new Label
            {
                Text = "Shoot Date:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 140),
                AutoSize = true
            };

            dtpShootDate = new DateTimePicker
            {
                Size = new Size(300, 30),
                Location = new Point(30, 165),
                Font = new Font("Segoe UI", 10),
                MinDate = DateTime.Now.AddDays(1)
            };

            // Location
            var lblLocation = new Label
            {
                Text = "Location:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 210),
                AutoSize = true
            };

            txtLocation = new TextBox
            {
                Size = new Size(300, 30),
                Location = new Point(30, 235),
                Font = new Font("Segoe UI", 10)
            };

            // Special Requests
            var lblSpecialRequests = new Label
            {
                Text = "Special Requests:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 280),
                AutoSize = true
            };

            txtSpecialRequests = new TextBox
            {
                Size = new Size(300, 60),
                Location = new Point(30, 305),
                Font = new Font("Segoe UI", 10),
                Multiline = true
            };

            // Total Amount
            var lblTotal = new Label
            {
                Text = "Total Amount:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(350, 140),
                AutoSize = true
            };

            lblTotalAmount = new Label
            {
                Text = "R0.00",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                Location = new Point(350, 170),
                AutoSize = true
            };

            // Buttons
            btnSubmit = new Button
            {
                Text = "Proceed to Payment",
                Size = new Size(200, 45),
                Location = new Point(30, 390),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += BtnSubmit_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(100, 45),
                Location = new Point(250, 390),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblPackage, cmbPackage, lblShootDate, dtpShootDate,
                lblLocation, txtLocation, lblSpecialRequests, txtSpecialRequests,
                lblTotal, lblTotalAmount, btnSubmit, btnCancel
            });
        }

        private void LoadPackages()
        {
            packages = dbService.ExecuteQuery(
                @"SELECT p.PackageID, p.PackageName + ' - ' + pt.TypeName + ' ($' + CAST(p.Price AS VARCHAR) + ')' as DisplayText, p.Price 
                  FROM PricePackages p 
                  INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID 
                  WHERE p.IsActive = 1");

            cmbPackage.DisplayMember = "DisplayText";
            cmbPackage.ValueMember = "PackageID";
            cmbPackage.DataSource = packages;

            // Ensure backing fields reflect current selection (preselect first if available)
            if (packages != null && packages.Rows.Count > 0)
            {
                cmbPackage.SelectedIndex = 0;
                UpdateSelectionFields();
            }
            else
            {
                packageId = 0;
                totalAmount = 0m;
                lblTotalAmount.Text = totalAmount.ToString("C2");
            }
        }

        private void CmbPackage_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSelectionFields();
        }

        private void UpdateSelectionFields()
        {
            if (cmbPackage.SelectedItem is DataRowView row)
            {
                // Safely parse values from the bound DataRowView
                if (row["PackageID"] != DBNull.Value)
                {
                    int parsedId;
                    if (int.TryParse(row["PackageID"].ToString(), out parsedId))
                    {
                        packageId = parsedId;
                    }
                    else
                    {
                        packageId = 0;
                    }
                }
                else
                {
                    packageId = 0;
                }

                if (row["Price"] != DBNull.Value)
                {
                    decimal parsedPrice;
                    if (decimal.TryParse(row["Price"].ToString(), out parsedPrice))
                    {
                        totalAmount = parsedPrice;
                    }
                    else
                    {
                        totalAmount = 0m;
                    }
                }
                else
                {
                    totalAmount = 0m;
                }

                lblTotalAmount.Text = totalAmount.ToString("C2");
            }
            else
            {
                packageId = 0;
                totalAmount = 0m;
                lblTotalAmount.Text = totalAmount.ToString("C2");
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbPackage.SelectedIndex < 0 || cmbPackage.SelectedValue == null)
            {
                MessageBox.Show("Please select a package.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpShootDate.Value <= DateTime.Now)
            {
                MessageBox.Show("Please select a future date.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ensure we use the combo's selected value (defensive) and ensure totalAmount is up-to-date
            int selectedPackageId = packageId;
            if (cmbPackage.SelectedValue != null)
            {
                int.TryParse(cmbPackage.SelectedValue.ToString(), out selectedPackageId);
            }

            // If for any reason totalAmount is zero, try to read from selected row
            if (totalAmount <= 0m && cmbPackage.SelectedItem is DataRowView drv && drv["Price"] != DBNull.Value)
            {
                decimal.TryParse(drv["Price"].ToString(), out totalAmount);
            }

            var booking = new Booking
            {
                UserID = currentUser.UserID,
                PackageID = selectedPackageId,
                ShootDate = dtpShootDate.Value,
                Location = string.IsNullOrWhiteSpace(txtLocation.Text) ? null : txtLocation.Text,
                SpecialRequests = string.IsNullOrWhiteSpace(txtSpecialRequests.Text) ? null : txtSpecialRequests.Text,
                TotalAmount = totalAmount
            };

            try
            {
                int bookingId = bookingService.CreateBooking(booking);

                if (bookingId > 0)
                {
                    MessageBox.Show($"Booking created successfully! Booking ID: {bookingId}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var paymentForm = new PaymentForm(bookingId, booking.TotalAmount);
                    paymentForm.ShowDialog();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to create booking.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Surface a clear error message for debugging; in production consider logging instead
                MessageBox.Show("An error occurred while creating the booking: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
