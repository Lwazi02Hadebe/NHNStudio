using System;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class ReportViewer : Form
    {
        private readonly PDFService pdfService;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Button btnGenerate;
        private Button btnViewLastReport;
        private ListBox lstReports;

        public ReportViewer()
        {
            pdfService = new PDFService();
            InitializeComponent();
            SetupForm();
            LoadExistingReports();
        }

        private void SetupForm()
        {
            this.Text = "Financial Reports - NHN Studio";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Title
            var lblTitle = new Label
            {
                Text = "Generate Financial Report",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 20),
                AutoSize = true
            };

            // Start Date
            var lblStartDate = new Label
            {
                Text = "Start Date:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 80),
                AutoSize = true
            };

            dtpStartDate = new DateTimePicker
            {
                Size = new Size(250, 30),
                Location = new Point(150, 75),
                Font = new Font("Segoe UI", 10),
                Value = DateTime.Now.AddMonths(-1)
            };

            // End Date
            var lblEndDate = new Label
            {
                Text = "End Date:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 120),
                AutoSize = true
            };

            dtpEndDate = new DateTimePicker
            {
                Size = new Size(250, 30),
                Location = new Point(150, 115),
                Font = new Font("Segoe UI", 10)
            };

            // Generate Button
            btnGenerate = new Button
            {
                Text = "Generate Report",
                Size = new Size(200, 45),
                Location = new Point(30, 170),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += BtnGenerate_Click;

            // Existing Reports
            var lblExisting = new Label
            {
                Text = "Previous Reports:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 240),
                AutoSize = true
            };

            lstReports = new ListBox
            {
                Size = new Size(620, 150),
                Location = new Point(30, 270),
                Font = new Font("Segoe UI", 10)
            };

            btnViewLastReport = new Button
            {
                Text = "Open Selected Report",
                Size = new Size(200, 35),
                Location = new Point(30, 430),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnViewLastReport.FlatAppearance.BorderSize = 0;
            btnViewLastReport.Click += BtnViewLastReport_Click;

            var btnClose = new Button
            {
                Text = "Close",
                Size = new Size(100, 35),
                Location = new Point(550, 430),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblStartDate, dtpStartDate, lblEndDate, dtpEndDate,
                btnGenerate, lblExisting, lstReports, btnViewLastReport, btnClose
            });
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpStartDate.Value >= dtpEndDate.Value)
            {
                MessageBox.Show("Start date must be before end date.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string reportPath = pdfService.GenerateFinancialReport(
                    dtpStartDate.Value, dtpEndDate.Value);

                if (!string.IsNullOrEmpty(reportPath) && System.IO.File.Exists(reportPath))
                {
                    MessageBox.Show("Report generated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(reportPath);
                    LoadExistingReports();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewLastReport_Click(object sender, EventArgs e)
        {
            if (lstReports.SelectedItem != null)
            {
                string filePath = lstReports.SelectedItem.ToString();
                if (System.IO.File.Exists(filePath))
                {
                    System.Diagnostics.Process.Start(filePath);
                }
                else
                {
                    MessageBox.Show("File not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a report.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadExistingReports()
        {
            lstReports.Items.Clear();
            string reportPath = System.Configuration.ConfigurationManager.AppSettings["ReportPath"];

            if (System.IO.Directory.Exists(reportPath))
            {
                var files = System.IO.Directory.GetFiles(reportPath, "*.pdf");
                foreach (var file in files)
                {
                    lstReports.Items.Add(file);
                }
            }
        }
    }
}
