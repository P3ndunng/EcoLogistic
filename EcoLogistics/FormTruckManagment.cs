using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EcoLogistics
{
    public partial class FormTruckManagment : Form
    {
        DataClasses1DataContext db = new DataClasses1DataContext();
        int selectedTruckId = 0;
        public FormTruckManagment()
        {
            InitializeComponent();
        }

        private void FormTruckManagment_Load(object sender, EventArgs e)
        {
            LoadCategory();
            LoadStatus();
            LoadTrucks();
        }

        private void LoadCategory()
        {
            try
            {
                var tc = db.Categories
                    .Select(c => new {c.CategoryId, c.CategoryName})
                    .ToList();
                var allList = new[] { new { CategoryId = 0, CategoryName = "--All Actegories--" }}
                    .Concat(tc)
                    .ToList();

                cbFilterCategory.DataSource= allList;
                cbFilterCategory.DisplayMember = "CategoryName";
                cbFilterCategory.ValueMember = "CategoryId";

                cbCategory.DataSource = tc.ToList();
                cbCategory.DisplayMember = "CategoryName";
                cbCategory.ValueMember = "CategoryId";
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatus()
        {
            try
            {
                var statusList = db.TruckStatus
                    .Select(s => new { s.StatusId, s.StatusName })
                    .ToList();

                cbStatus.DataSource= statusList;
                cbStatus.DisplayMember = "StatusName";
                cbStatus.ValueMember = "StatusId";
            }catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTrucks(string licencePlate = "", string driverName = "", int categoryId = 0)
        {
            try
            {
                var query = db.Trucks
                    .Join(db.Categories,
                          t => t.CategoryId,
                          c => c.CategoryId,
                          (t , c) => new {t , c})
                    .Join(db.TruckStatus,
                          tc => tc.t.StatusId,
                          s => s.StatusId,
                          (tc, s)  => new {tc.t, tc.c, s });

                if (string.IsNullOrEmpty(licencePlate))
                {
                    query = query.Where(x => x.t.LicensePlate.Contains(licencePlate));
                }
                if (string.IsNullOrEmpty(driverName))
                {
                    query = query.Where(x => x.t.DriverName.Contains(driverName));
                }

                if (categoryId != 0)
                {
                    query = query.Where(x => x.t.CategoryId == categoryId);
                }

                var result = query.Select(x => new
                {
                   x.t.TruckId,
                   x.t.LicensePlate,
                   x.t.DriverName,
                   CategoryName = x.c.CategoryName,
                   Status = x.s.StatusName,
                   TaxtExpiryDate = x.t.TaxExpiryDate
                }).ToList();

                dgvTruck.DataSource = result;

                dgvTruck.Columns["TruckId"].Visible= false;

                HighlightTax();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HighlightTax()
        {
            foreach (DataGridViewRow row in dgvTruck.Rows)
            {
                if (row.Cells["TaxtExpiryDate"].Value != null)
                {
                    DateTime taxDate = Convert.ToDateTime(row.Cells["TaxExpiryDate"].Value);
                    int remainingDays = (taxDate - DateTime.Today).Days;

                    if (remainingDays < 30)
                    {
                        row.DefaultCellStyle.BackColor = Color.Yellow;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtDriverName.Text) || string.IsNullOrEmpty(txtLicencePlate.Text))
                {
                    MessageBox.Show("Driver Name and Licence Plate cannot be blank!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to add this truck?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.No) return;

                var newTruck = new Truck
                {
                    LicensePlate = txtLicencePlate.Text,
                    DriverName = txtDriverName.Text,
                    CategoryId = Convert.ToInt32(cbCategory.SelectedValue),
                    StatusId = Convert.ToInt32(cbStatus.SelectedValue),
                    TaxExpiryDate = dtpTax.Value.Date
                };

                db.Trucks.InsertOnSubmit(newTruck);
                db.SubmitChanges();

                MessageBox.Show("Truck add Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInput();
                LoadTrucks();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedTruckId == 0)
                {
                    MessageBox.Show("Please select a truck first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtDriverName.Text) || string.IsNullOrEmpty(txtLicencePlate.Text))
                {
                    MessageBox.Show("Licence plate and driver name cannot be blank!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return ;
                }

                var confirm = MessageBox.Show("Are your sure you want to change this truck?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.No) return;

                var truck =  db.Trucks.FirstOrDefault(t => t.TruckId == selectedTruckId);

                if (truck == null) return;

                truck.LicensePlate = txtLicencePlate.Text;
                truck.DriverName = txtDriverName.Text;
                truck.CategoryId = Convert.ToInt32(cbCategory.SelectedValue);
                truck.StatusId = Convert.ToInt32(cbStatus.SelectedValue);
                truck.TaxExpiryDate = dtpTax.Value.Date;

                db.SubmitChanges();

                MessageBox.Show("Truck update Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInput();
                LoadTrucks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedTruckId == 0)
                {
                    MessageBox.Show("Please select the truck first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to delete this truck?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.No) return;
                
                var truck = db.Trucks.FirstOrDefault(t => t.TruckId == selectedTruckId);

                if (truck == null) return;

                db.Trucks.DeleteOnSubmit(truck);
                db.SubmitChanges();

                MessageBox.Show("Delete Truck Successfully!", "Information", MessageBoxButtons.OK,MessageBoxIcon.Information);

                ClearInput();
                LoadTrucks();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTruck_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dgvTruck.Rows[e.RowIndex];

                selectedTruckId = Convert.ToInt32(row.Cells["TruckId"].Value);

                txtLicencePlate.Text = row.Cells["LicencePlate"].Value.ToString();
                txtDriverName.Text = row.Cells["DriverName"].Value.ToString();
                dtpTax.Value = Convert.ToDateTime(row.Cells["TaxExpiryDate"].Value);

                var truck = db.Trucks.FirstOrDefault(t => t.TruckId == selectedTruckId);

                if (truck != null)
                {
                    cbCategory.SelectedValue = truck.Category;
                    cbStatus.SelectedValue = truck.StatusId;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int categoryId = Convert.ToInt32(cbFilterCategory.SelectedIndex);

            LoadTrucks(
                licencePlate: txtLicenceFilter.Text.Trim(),
                driverName: txtNameFilter.Text.Trim(),
                categoryId: categoryId
            );
        }

        private void ClearInput()
        {
            selectedTruckId = 0;
            txtLicencePlate.Text = "";
            txtDriverName.Text = "";
            dtpTax.Value = DateTime.Today;
            cbCategory.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;
        }

        private void FormTruckManagment_FormClosed(object sender, FormClosedEventArgs e)
        {
            db.Connection.Close();
        }

        private void btnCleaar_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
    }
}
