using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class AddEditPackageForm : Form
    {
        private readonly DatabaseService dbService;
        private readonly int? packageId;
        private ComboBox cmbShootType;
        private TextBox txtPackageName;
        private TextBox txtDescription;
        private TextBox txtPrice;
        private TextBox txtIncludes;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTitle;

        public AddEditPackageForm(int? packageId = null)
        {
            this.packageId = packageId;
            dbService = new DatabaseService();
            InitializeComponent();
            SetupForm();

            if (packageId.HasValue)
            {
                LoadPackageData(packageId.Value);
            }
        }

        private void SetupForm()
        {
            this.Text = packageId.HasValue ? "Edit Package" : "Add New Package";
            this.Size = new Size(550, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Title
            lblTitle = new Label
            {
                Text = packageId.HasValue ? "📦 Edit Package" : "📦 Add New Package",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 20),
                Size = new Size(400, 40)
            };

            // Shoot Type
            var lblShootType = new Label
            {
                Text = "Photo Shoot Type:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 80),
                AutoSize = true
            };

            cmbShootType = new ComboBox
            {
                Size = new Size(470, 35),
                Location = new Point(30, 105),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(248, 249, 250)
            };

            // Package Name
            var lblPackageName = new Label
            {
                Text = "Package Name:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 145),
                AutoSize = true
            };

            txtPackageName = new TextBox
            {
                Size = new Size(470, 30),
                Location = new Point(30, 170),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(248, 249, 250)
            };
            // Set placeholder text using ForeColor trick
            SetPlaceholder(txtPackageName, "e.g., Basic Wedding Package");

            // Description
            var lblDescription = new Label
            {
                Text = "Description:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 210),
                AutoSize = true
            };

            txtDescription = new TextBox
            {
                Size = new Size(470, 60),
                Location = new Point(30, 235),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                BackColor = Color.FromArgb(248, 249, 250)
            };
            SetPlaceholder(txtDescription, "Describe what this package includes...");

            // Price
            var lblPrice = new Label
            {
                Text = "Price (R):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 305),
                AutoSize = true
            };

            txtPrice = new TextBox
            {
                Size = new Size(200, 30),
                Location = new Point(30, 330),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(248, 249, 250),
                Text = "0.00"
            };
            txtPrice.KeyPress += TxtPrice_KeyPress;

            var lblPriceHint = new Label
            {
                Text = "Enter amount in South African Rand (ZAR)",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(240, 340),
                AutoSize = true
            };

            // Includes
            var lblIncludes = new Label
            {
                Text = "Package Includes:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 375),
                AutoSize = true
            };

            txtIncludes = new TextBox
            {
                Size = new Size(470, 60),
                Location = new Point(30, 400),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                BackColor = Color.FromArgb(248, 249, 250)
            };
            SetPlaceholder(txtIncludes, "e.g., 6 hours coverage, 200 edited photos, online gallery");

            // Active Checkbox
            chkIsActive = new CheckBox
            {
                Text = "Active (Available for booking)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 470),
                Size = new Size(250, 25),
                Checked = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            // Buttons
            btnSave = new Button
            {
                Text = packageId.HasValue ? "💾 Update Package" : "💾 Save Package",
                Size = new Size(220, 45),
                Location = new Point(30, 505),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnSave.Click += BtnSave_Click;
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(39, 174, 96);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = Color.FromArgb(46, 204, 113);

            btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(220, 45),
                Location = new Point(280, 505),
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblShootType, cmbShootType,
                lblPackageName, txtPackageName,
                lblDescription, txtDescription,
                lblPrice, txtPrice, lblPriceHint,
                lblIncludes, txtIncludes,
                chkIsActive, btnSave, btnCancel
            });

            LoadShootTypes();
        }

        // Custom placeholder method
        private void SetPlaceholder(TextBox textBox, string placeholderText)
        {
            textBox.Text = placeholderText;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (sender, e) =>
            {
                if (textBox.Text == placeholderText && textBox.ForeColor == Color.Gray)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholderText;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private void TxtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numbers, decimal point, and control keys
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Allow only one decimal point
            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void LoadShootTypes()
        {
            try
            {
                string query = @"SELECT ShootTypeID, TypeName 
                               FROM PhotoShootTypes 
                               WHERE IsActive = 1 
                               ORDER BY TypeName";

                var dataTable = dbService.ExecuteQuery(query);
                cmbShootType.DisplayMember = "TypeName";
                cmbShootType.ValueMember = "ShootTypeID";
                cmbShootType.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading shoot types: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPackageData(int pkgId)
        {
            try
            {
                string query = @"SELECT p.PackageName, p.Description, p.Price, 
                               p.ShootTypeID, p.Includes, p.IsActive
                               FROM PricePackages p
                               WHERE p.PackageID = @PackageID";

                var parameters = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@PackageID", pkgId)
                };

                var dataTable = dbService.ExecuteQuery(query, parameters);

                if (dataTable.Rows.Count > 0)
                {
                    var row = dataTable.Rows[0];
                    txtPackageName.Text = row["PackageName"].ToString();
                    txtPackageName.ForeColor = Color.Black;

                    txtDescription.Text = row["Description"].ToString();
                    txtDescription.ForeColor = Color.Black;

                    txtPrice.Text = Convert.ToDecimal(row["Price"]).ToString("F2");

                    cmbShootType.SelectedValue = Convert.ToInt32(row["ShootTypeID"]);

                    txtIncludes.Text = row["Includes"].ToString();
                    txtIncludes.ForeColor = Color.Black;

                    chkIsActive.Checked = Convert.ToBoolean(row["IsActive"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading package data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Reset placeholder texts to empty before validation
            string packageName = txtPackageName.ForeColor == Color.Gray ? "" : txtPackageName.Text;
            string description = txtDescription.ForeColor == Color.Gray ? "" : txtDescription.Text;
            string includes = txtIncludes.ForeColor == Color.Gray ? "" : txtIncludes.Text;

            // Validate inputs
            if (cmbShootType.SelectedIndex < 0)
            {
                MessageBox.Show("⚠️ Please select a photo shoot type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbShootType.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(packageName))
            {
                MessageBox.Show("⚠️ Please enter a package name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPackageName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("⚠️ Please enter a valid price greater than R 0.00.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;

                if (packageId.HasValue)
                {
                    // Update existing package
                    string updateQuery = @"UPDATE PricePackages 
                                         SET PackageName = @PackageName,
                                             Description = @Description,
                                             Price = @Price,
                                             ShootTypeID = @ShootTypeID,
                                             Includes = @Includes,
                                             IsActive = @IsActive
                                         WHERE PackageID = @PackageID";

                    var parameters = new System.Data.SqlClient.SqlParameter[]
                    {
                        new System.Data.SqlClient.SqlParameter("@PackageName", packageName.Trim()),
                        new System.Data.SqlClient.SqlParameter("@Description", description.Trim()),
                        new System.Data.SqlClient.SqlParameter("@Price", price),
                        new System.Data.SqlClient.SqlParameter("@ShootTypeID", cmbShootType.SelectedValue),
                        new System.Data.SqlClient.SqlParameter("@Includes", includes.Trim()),
                        new System.Data.SqlClient.SqlParameter("@IsActive", chkIsActive.Checked),
                        new System.Data.SqlClient.SqlParameter("@PackageID", packageId.Value)
                    };

                    dbService.ExecuteNonQuery(updateQuery, parameters);

                    Cursor = Cursors.Default;
                    MessageBox.Show("✅ Package updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Insert new package
                    string insertQuery = @"INSERT INTO PricePackages 
                                         (PackageName, Description, Price, ShootTypeID, Includes, IsActive, CreatedDate)
                                         VALUES 
                                         (@PackageName, @Description, @Price, @ShootTypeID, @Includes, @IsActive, GETDATE())";

                    var parameters = new System.Data.SqlClient.SqlParameter[]
                    {
                        new System.Data.SqlClient.SqlParameter("@PackageName", packageName.Trim()),
                        new System.Data.SqlClient.SqlParameter("@Description", description.Trim()),
                        new System.Data.SqlClient.SqlParameter("@Price", price),
                        new System.Data.SqlClient.SqlParameter("@ShootTypeID", cmbShootType.SelectedValue),
                        new System.Data.SqlClient.SqlParameter("@Includes", includes.Trim()),
                        new System.Data.SqlClient.SqlParameter("@IsActive", chkIsActive.Checked)
                    };

                    dbService.ExecuteNonQuery(insertQuery, parameters);

                    Cursor = Cursors.Default;
                    MessageBox.Show($"✅ Package added successfully!\n\nPackage: {packageName}\nPrice: R {price:N2}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"❌ Error saving package: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}