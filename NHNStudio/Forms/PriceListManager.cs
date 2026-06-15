using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class PriceListManager : Form
    {
        private readonly DatabaseService dbService;
        private DataGridView dgvPackages;
        private Button btnAddPackage;
        private Button btnEditPackage;
        private Button btnDeletePackage;
        private Button btnRefresh;
        private Button btnClose;
        private Button btnManageTypes;
        private Label lblTitle;
        private Label lblStats;

        public PriceListManager()
        {
            dbService = new DatabaseService();
            InitializeComponent();
            SetupForm();
            LoadPackages();
            LoadStatistics();
        }

        private void SetupForm()
        {
            this.Text = "Price List Manager - NHN Studio South Africa";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            // Title
            lblTitle = new Label
            {
                Text = "📦 Price Package Management",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 20),
                Size = new Size(500, 40)
            };

            // Statistics
            lblStats = new Label
            {
                Text = "Loading statistics...",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(30, 65),
                Size = new Size(500, 25)
            };

            // DataGridView
            dgvPackages = new DataGridView
            {
                Location = new Point(30, 100),
                Size = new Size(920, 420),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F)
            };

            // Style the DataGridView
            dgvPackages.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            dgvPackages.EnableHeadersVisualStyles = false;
            dgvPackages.RowHeadersVisible = false;
            dgvPackages.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 241);
            dgvPackages.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dgvPackages.RowTemplate.Height = 30;

            // Buttons Panel
            var buttonPanel = new Panel
            {
                Size = new Size(920, 60),
                Location = new Point(30, 535),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            // Add Package Button
            btnAddPackage = new Button
            {
                Text = "➕ Add Package",
                Size = new Size(160, 40),
                Location = new Point(15, 10),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnAddPackage.Click += BtnAddPackage_Click;
            btnAddPackage.MouseEnter += (s, e) => btnAddPackage.BackColor = Color.FromArgb(39, 174, 96);
            btnAddPackage.MouseLeave += (s, e) => btnAddPackage.BackColor = Color.FromArgb(46, 204, 113);

            // Edit Package Button
            btnEditPackage = new Button
            {
                Text = "✏️ Edit Package",
                Size = new Size(160, 40),
                Location = new Point(190, 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnEditPackage.Click += BtnEditPackage_Click;
            btnEditPackage.MouseEnter += (s, e) => btnEditPackage.BackColor = Color.FromArgb(41, 128, 185);
            btnEditPackage.MouseLeave += (s, e) => btnEditPackage.BackColor = Color.FromArgb(52, 152, 219);

            // Delete Package Button
            btnDeletePackage = new Button
            {
                Text = "🗑️ Delete Package",
                Size = new Size(160, 40),
                Location = new Point(365, 10),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnDeletePackage.Click += BtnDeletePackage_Click;
            btnDeletePackage.MouseEnter += (s, e) => btnDeletePackage.BackColor = Color.FromArgb(192, 57, 43);
            btnDeletePackage.MouseLeave += (s, e) => btnDeletePackage.BackColor = Color.FromArgb(231, 76, 60);

            // Manage Types Button
            btnManageTypes = new Button
            {
                Text = "📋 Manage Shoot Types",
                Size = new Size(180, 40),
                Location = new Point(540, 10),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnManageTypes.Click += BtnManageTypes_Click;
            btnManageTypes.MouseEnter += (s, e) => btnManageTypes.BackColor = Color.FromArgb(142, 68, 173);
            btnManageTypes.MouseLeave += (s, e) => btnManageTypes.BackColor = Color.FromArgb(155, 89, 182);

            // Close Button
            btnClose = new Button
            {
                Text = "Close",
                Size = new Size(100, 40),
                Location = new Point(805, 10),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnClose.Click += (s, e) => this.Close();

            buttonPanel.Controls.AddRange(new Control[] {
                btnAddPackage, btnEditPackage, btnDeletePackage,
                btnManageTypes, btnClose
            });

            // Add all controls to form
            this.Controls.AddRange(new Control[] {
                lblTitle, lblStats, dgvPackages, buttonPanel
            });
        }

        private void LoadPackages()
        {
            try
            {
                string query = @"SELECT 
                    p.PackageID,
                    p.PackageName as 'Package Name',
                    pt.TypeName as 'Shoot Type',
                    p.Description,
                    p.Price,
                    p.Includes as 'Package Includes',
                    CASE WHEN p.IsActive = 1 THEN 'Active' ELSE 'Inactive' END as Status,
                    p.CreatedDate as 'Created Date'
                FROM PricePackages p
                INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID
                ORDER BY pt.TypeName, p.Price";
                var dataTable = dbService.ExecuteQuery(query) ?? new System.Data.DataTable();

                // Defensive: ensure the DataGridView was created before accessing it
                if (dgvPackages == null)
                {
                    MessageBox.Show("Internal error: data grid not initialized.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                dgvPackages.DataSource = dataTable;

                // Defer column formatting until after data binding is complete
                dgvPackages.DataBindingComplete -= DgvPackages_DataBindingComplete;
                dgvPackages.DataBindingComplete += DgvPackages_DataBindingComplete;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading packages: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPackages_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var dgv = (DataGridView)sender;

            // Format the Price column
            if (dgv.Columns.Contains("Price"))
            {
                var priceCol = dgv.Columns["Price"];
                if (priceCol != null)
                {
                    priceCol.DefaultCellStyle.Format = "C2";
                    priceCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    priceCol.Width = 100;
                }
            }

            // Hide PackageID column
            if (dgv.Columns.Contains("PackageID"))
            {
                var idCol = dgv.Columns["PackageID"];
                if (idCol != null)
                    idCol.Visible = false;
            }

            // Set column widths with null checks
            if (dgv.Columns.Contains("Package Name"))
            {
                var nameCol = dgv.Columns["Package Name"];
                if (nameCol != null)
                    nameCol.Width = 200;
            }

            if (dgv.Columns.Contains("Shoot Type"))
            {
                var typeCol = dgv.Columns["Shoot Type"];
                if (typeCol != null)
                    typeCol.Width = 120;
            }

            if (dgv.Columns.Contains("Status"))
            {
                var statusCol = dgv.Columns["Status"];
                if (statusCol != null)
                    statusCol.Width = 80;
            }
        }

        private void LoadStatistics()
        {
            try
            {
                string query = @"SELECT 
                    COUNT(*) as TotalPackages,
                    COUNT(CASE WHEN IsActive = 1 THEN 1 END) as ActivePackages,
                    MIN(Price) as MinPrice,
                    MAX(Price) as MaxPrice
                FROM PricePackages";

                var dataTable = dbService.ExecuteQuery(query);

                if (dataTable.Rows.Count > 0)
                {
                    var row = dataTable.Rows[0];
                    int total = Convert.ToInt32(row["TotalPackages"]);
                    int active = Convert.ToInt32(row["ActivePackages"]);
                    decimal minPrice = Convert.ToDecimal(row["MinPrice"]);
                    decimal maxPrice = Convert.ToDecimal(row["MaxPrice"]);

                    lblStats.Text = $"Total Packages: {total} | Active: {active} | Price Range: R {minPrice:N2} - R {maxPrice:N2}";
                }
            }
            catch (Exception ex)
            {
                lblStats.Text = "Statistics unavailable";
            }
        }

        private void BtnAddPackage_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditPackageForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadPackages();
                LoadStatistics();
            }
        }

        private void BtnEditPackage_Click(object sender, EventArgs e)
        {
            if (dgvPackages.SelectedRows.Count > 0)
            {
                int packageId = Convert.ToInt32(dgvPackages.SelectedRows[0].Cells["PackageID"].Value);
                var editForm = new AddEditPackageForm(packageId);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadPackages();
                    LoadStatistics();
                }
            }
            else
            {
                MessageBox.Show("⚠️ Please select a package to edit.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeletePackage_Click(object sender, EventArgs e)
        {
            if (dgvPackages.SelectedRows.Count > 0)
            {
                int packageId = Convert.ToInt32(dgvPackages.SelectedRows[0].Cells["PackageID"].Value);
                string packageName = dgvPackages.SelectedRows[0].Cells["Package Name"].Value.ToString();

                var result = MessageBox.Show(
                    $"Are you sure you want to delete this package?\n\nPackage: {packageName}\n\nThis action cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Check if package is in use
                        string checkQuery = "SELECT COUNT(*) FROM Bookings WHERE PackageID = @PackageID";
                        var checkParams = new System.Data.SqlClient.SqlParameter[]
                        {
                            new System.Data.SqlClient.SqlParameter("@PackageID", packageId)
                        };
                        int bookingsCount = Convert.ToInt32(dbService.ExecuteScalar(checkQuery, checkParams));

                        if (bookingsCount > 0)
                        {
                            // Soft delete - just deactivate
                            string updateQuery = "UPDATE PricePackages SET IsActive = 0 WHERE PackageID = @PackageID";
                            dbService.ExecuteNonQuery(updateQuery, checkParams);

                            MessageBox.Show(
                                $"Package has {bookingsCount} existing bookings.\nPackage has been deactivated instead of deleted.",
                                "Package Deactivated",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Hard delete
                            string deleteQuery = "DELETE FROM PricePackages WHERE PackageID = @PackageID";
                            dbService.ExecuteNonQuery(deleteQuery, checkParams);

                            MessageBox.Show("Package deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        LoadPackages();
                        LoadStatistics();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting package: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Please select a package to delete.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnManageTypes_Click(object sender, EventArgs e)
        {
            var shootTypeManager = new ShootTypeManager();
            shootTypeManager.ShowDialog();
            LoadPackages();
            LoadStatistics();
        }
    }
}