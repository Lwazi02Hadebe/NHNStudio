using System;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Models;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class PaymentForm : Form
    {
        private readonly int bookingId;
        private readonly decimal amount;
        private readonly PaymentService paymentService;
        private RadioButton rbVisa;
        private RadioButton rbCash;
        private TextBox txtCardNumber;
        private TextBox txtCardName;
        private TextBox txtExpiry;
        private TextBox txtCVV;
        private Button btnPay;
        private Label lblAmount;
        private Panel panelCardDetails;

        public PaymentForm(int bookingId, decimal amount)
        {
            this.bookingId = bookingId;
            this.amount = amount;
            paymentService = new PaymentService();
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Payment - NHN Studio";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Payment Details",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 20),
                AutoSize = true
            };

            lblAmount = new Label
            {
                Text = $"Amount to Pay: {amount:C2}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                Location = new Point(30, 60),
                AutoSize = true
            };

            // Payment Method
            var lblMethod = new Label
            {
                Text = "Payment Method:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(30, 100),
                AutoSize = true
            };

            rbVisa = new RadioButton
            {
                Text = "Visa Card",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 130),
                Size = new Size(100, 25),
                Checked = true
            };
            rbVisa.CheckedChanged += (s, e) => ToggleCardDetails();

            rbCash = new RadioButton
            {
                Text = "Cash",
                Font = new Font("Segoe UI", 10),
                Location = new Point(150, 130),
                Size = new Size(80, 25)
            };
            rbCash.CheckedChanged += (s, e) => ToggleCardDetails();

            // Card Details Panel
            panelCardDetails = new Panel
            {
                Size = new Size(420, 180),
                Location = new Point(30, 170)
            };

            var lblCardNumber = new Label
            {
                Text = "Card Number:",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 10),
                AutoSize = true
            };

            txtCardNumber = new TextBox
            {
                Size = new Size(250, 25),
                Location = new Point(10, 30),
                Font = new Font("Segoe UI", 10),
                MaxLength = 19
            };

            var lblCardName = new Label
            {
                Text = "Cardholder Name:",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 65),
                AutoSize = true
            };

            txtCardName = new TextBox
            {
                Size = new Size(250, 25),
                Location = new Point(10, 85),
                Font = new Font("Segoe UI", 10)
            };

            var lblExpiry = new Label
            {
                Text = "Expiry (MM/YY):",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 120),
                AutoSize = true
            };

            txtExpiry = new TextBox
            {
                Size = new Size(120, 25),
                Location = new Point(10, 140),
                Font = new Font("Segoe UI", 10),
                MaxLength = 5
            };

            var lblCVV = new Label
            {
                Text = "CVV:",
                Font = new Font("Segoe UI", 9),
                Location = new Point(150, 120),
                AutoSize = true
            };

            txtCVV = new TextBox
            {
                Size = new Size(80, 25),
                Location = new Point(150, 140),
                Font = new Font("Segoe UI", 10),
                MaxLength = 3,
                PasswordChar = '•'
            };

            panelCardDetails.Controls.AddRange(new Control[] {
                lblCardNumber, txtCardNumber, lblCardName, txtCardName,
                lblExpiry, txtExpiry, lblCVV, txtCVV
            });

            // Pay Button
            btnPay = new Button
            {
                Text = "Complete Payment",
                Size = new Size(200, 45),
                Location = new Point(30, 360),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.Click += BtnPay_Click;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblAmount, lblMethod, rbVisa, rbCash,
                panelCardDetails, btnPay
            });
        }

        private void ToggleCardDetails()
        {
            panelCardDetails.Visible = rbVisa.Checked;
            btnPay.Location = new Point(30, rbVisa.Checked ? 360 : 200);
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (rbVisa.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtCardNumber.Text) || txtCardNumber.Text.Replace(" ", "").Length < 16)
                {
                    MessageBox.Show("Please enter a valid card number.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCardName.Text))
                {
                    MessageBox.Show("Please enter cardholder name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtExpiry.Text) || txtExpiry.Text.Length < 5)
                {
                    MessageBox.Show("Please enter a valid expiry date.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCVV.Text) || txtCVV.Text.Length < 3)
                {
                    MessageBox.Show("Please enter a valid CVV.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var payment = new Payment
            {
                BookingID = bookingId,
                Amount = amount,
                PaymentMethod = rbVisa.Checked ? "Visa" : "Cash",
                CardLastFour = rbVisa.Checked ? txtCardNumber.Text.Replace(" ", "").Substring(12) : null
            };

            try
            {
                var (paymentId, transactionId) = paymentService.ProcessPayment(payment);

                MessageBox.Show($"Payment successful!\nTransaction ID: {transactionId}",
                    "Payment Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Generate and download receipt
                var pdfService = new PDFService();
                string receiptPath = pdfService.GenerateReceiptPDF(paymentId);

                if (!string.IsNullOrEmpty(receiptPath) && System.IO.File.Exists(receiptPath))
                {
                    var result = MessageBox.Show("Would you like to download your receipt?",
                        "Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(receiptPath);
                    }
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Payment failed: {ex.Message}", "Payment Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
