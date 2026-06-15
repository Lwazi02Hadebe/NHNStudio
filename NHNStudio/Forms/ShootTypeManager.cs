using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using NHNStudio.Services;

namespace NHNStudio.Forms
{
    public partial class ShootTypeManager : Form
    {
        private readonly DatabaseService dbService;
        private DataGridView dgvShootTypes;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClose;

        public ShootTypeManager()
        {
            dbService = new DatabaseService();
            InitializeComponent();
            SetupForm();
            LoadShootTypes();
        }

        private void SetupForm()
        {
            this.Text = "Manage Photo Shoot Types - NHN Studio";
            this.Size = new Size(750, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Title
            var lblTitle = new Label
            {
                Text = "📋 Photo Shoot Types Management",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 20),
                Size = new Size(500, 40)
            };

            var lblSubtitle = new Label
            {
                Text = "Manage the categories of photography services offered",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(20, 60),
                AutoSize = true
            };

            // DataGridView for Shoot Types
            dgvShootTypes = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(690, 280),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };

            // Style the DataGridView
            dgvShootTypes.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            dgvShootTypes.EnableHeadersVisualStyles = false;
            dgvShootTypes.RowHeadersVisible = false;
            dgvShootTypes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 241);
            dgvShootTypes.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dgvShootTypes.RowTemplate.Height = 30;

            // Add Button
            btnAdd = new Button
            {
                Text = "➕ Add New Type",
                Size = new Size(150, 40),
                Location = new Point(20, 400),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnAdd.Click += BtnAdd_Click;
            btnAdd.MouseEnter += (s, e) => btnAdd.BackColor = Color.FromArgb(39, 174, 96);
            btnAdd.MouseLeave += (s, e) => btnAdd.BackColor = Color.FromArgb(46, 204, 113);

            // Edit Button
            btnEdit = new Button
            {
                Text = "✏️ Edit Selected",
                Size = new Size(150, 40),
                Location = new Point(185, 400),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnEdit.Click += BtnEdit_Click;
            btnEdit.MouseEnter += (s, e) => btnEdit.BackColor = Color.FromArgb(41, 128, 185);
            btnEdit.MouseLeave += (s, e) => btnEdit.BackColor = Color.FromArgb(52, 152, 219);

            // Delete Button
            btnDelete = new Button
            {
                Text = "🗑️ Delete",
                Size = new Size(150, 40),
                Location = new Point(350, 400),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnDelete.Click += BtnDelete_Click;
            btnDelete.MouseEnter += (s, e) => btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.MouseLeave += (s, e) => btnDelete.BackColor = Color.FromArgb(231, 76, 60);

            // Close Button
            btnClose = new Button
            {
                Text = "Close",
                Size = new Size(150, 40),
                Location = new Point(560, 400),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblSubtitle, dgvShootTypes,
                btnAdd, btnEdit, btnDelete, btnClose
            });
        }

        private void LoadShootTypes()
        {
            try
            {
                string query = @"SELECT ShootTypeID, 
                                       TypeName as 'Type Name', 
                                       Description, 
                                       BasePrice as 'Base Price (R)', 
                                       Duration as 'Duration (min)',
                                       CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END as Status
                                FROM PhotoShootTypes 
                                ORDER BY TypeName";

                var dataTable = dbService.ExecuteQuery(query);
                dgvShootTypes.DataSource = dataTable;

                // Hide ID column
                if (dgvShootTypes.Columns["ShootTypeID"] != null)
                    dgvShootTypes.Columns["ShootTypeID"].Visible = false;

                // Format price column
                if (dgvShootTypes.Columns["Base Price (R)"] != null)
                {
                    dgvShootTypes.Columns["Base Price (R)"].DefaultCellStyle.Format = "N2";
                    dgvShootTypes.Columns["Base Price (R)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading shoot types: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Create a simple form for adding new shoot type
            Form inputForm = new Form
            {
                Text = "Add New Shoot Type",
                Size = new Size(450, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.White
            };

            var lblName = new Label
            {
                Text = "Type Name:",
                Location = new Point(30, 30),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };

            var txtName = new TextBox
            {
                Location = new Point(30, 55),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 11)
            };

            var lblDesc = new Label
            {
                Text = "Description:",
                Location = new Point(30, 100),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };

            var txtDesc = new TextBox
            {
                Location = new Point(30, 125),
                Size = new Size(370, 60),
                Font = new Font("Segoe UI", 10),
                Multiline = true
            };

            var lblPrice = new Label
            {
                Text = "Base Price (R):",
                Location = new Point(30, 200),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };

            var txtPrice = new TextBox
            {
                Location = new Point(30, 225),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 11),
                Text = "0.00"
            };

            var lblDuration = new Label
            {
                Text = "Duration (minutes):",
                Location = new Point(30, 270),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };

            var txtDuration = new TextBox
            {
                Location = new Point(30, 295),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 11),
                Text = "60"
            };

            var btnOK = new Button
            {
                Text = "Add Shoot Type",
                Location = new Point(30, 340),
                Size = new Size(370, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnOK.Click += (s2, e2) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter a type name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Please enter a valid price.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
                {
                    MessageBox.Show("Please enter a valid duration.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string query = @"INSERT INTO PhotoShootTypes 
                                   (TypeName, Description, BasePrice, Duration, IsActive) 
                                   VALUES (@Name, @Desc, @Price, @Duration, 1)";

                    var parameters = new System.Data.SqlClient.SqlParameter[]
                    {
                        new System.Data.SqlClient.SqlParameter("@Name", txtName.Text.Trim()),
                        new System.Data.SqlClient.SqlParameter("@Desc", txtDesc.Text.Trim()),
                        new System.Data.SqlClient.SqlParameter("@Price", price),
                        new System.Data.SqlClient.SqlParameter("@Duration", duration)
                    };

                    dbService.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Shoot type added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    inputForm.Close();
                    LoadShootTypes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding shoot type: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            inputForm.Controls.AddRange(new Control[] {
                lblName, txtName, lblDesc, txtDesc, lblPrice, txtPrice,
                lblDuration, txtDuration, btnOK
            });

            inputForm.ShowDialog();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvShootTypes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a shoot type to edit.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int shootTypeId = Convert.ToInt32(dgvShootTypes.SelectedRows[0].Cells["ShootTypeID"].Value);
            string currentName = dgvShootTypes.SelectedRows[0].Cells["Type Name"].Value.ToString();

            // Create edit form similar to add form but pre-filled
            Form editForm = new Form
            {
                Text = "Edit Shoot Type",
                Size = new Size(450, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.White
            };

            var lblName = new Label
            {
                Text = "Type Name:",
                Location = new Point(30, 30),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };

            var txtName = new TextBox
            {
                Location = new Point(30, 55),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 11),
                Text = currentName
            };

            var btnUpdate = new Button
            {
                Text = "Update Shoot Type",
                Location = new Point(30, 100),
                Size = new Size(370, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnUpdate.Click += (s2, e2) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter a type name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string query = "UPDATE PhotoShootTypes SET TypeName = @Name WHERE ShootTypeID = @ID";
                    var parameters = new System.Data.SqlClient.SqlParameter[]
                    {
                        new System.Data.SqlClient.SqlParameter("@Name", txtName.Text.Trim()),
                        new System.Data.SqlClient.SqlParameter("@ID", shootTypeId)
                    };

                    dbService.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Shoot type updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    editForm.Close();
                    LoadShootTypes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating shoot type: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(30, 150),
                Size = new Size(370, 35),
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnCancel.Click += (s2, e2) => editForm.Close();

            editForm.Controls.AddRange(new Control[] { lblName, txtName, btnUpdate, btnCancel });
            editForm.ShowDialog();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvShootTypes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a shoot type to delete.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int shootTypeId = Convert.ToInt32(dgvShootTypes.SelectedRows[0].Cells["ShootTypeID"].Value);
            string typeName = dgvShootTypes.SelectedRows[0].Cells["Type Name"].Value.ToString();

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{typeName}'?\n\nThis will also affect all packages under this type.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Check if type has packages
                    string checkQuery = "SELECT COUNT(*) FROM PricePackages WHERE ShootTypeID = @ID";
                    var checkParam = new System.Data.SqlClient.SqlParameter("@ID", shootTypeId);
                    int packageCount = Convert.ToInt32(dbService.ExecuteScalar(checkQuery, new[] { checkParam }));

                    if (packageCount > 0)
                    {
                        MessageBox.Show(
                            $"Cannot delete '{typeName}' because it has {packageCount} package(s) associated with it.\n\nPlease delete or reassign the packages first.",
                            "Cannot Delete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        string deleteQuery = "DELETE FROM PhotoShootTypes WHERE ShootTypeID = @ID";
                        dbService.ExecuteNonQuery(deleteQuery, new[] { checkParam });

                        MessageBox.Show("Shoot type deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadShootTypes();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting shoot type: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}