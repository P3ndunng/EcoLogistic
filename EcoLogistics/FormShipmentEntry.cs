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
    public partial class FormShipmentEntry : Form
    {
        DataClasses1DataContext db = new DataClasses1DataContext();
        int selectedTruckId = 0;
        public FormShipmentEntry()
        {
            InitializeComponent();
        }

        private void FormShipmentEntry_Load(object sender, EventArgs e)
        {
            LoadCategory();
            LoadTruck();
            LoadShipment();
        }

        public void LoadCategory()
        {
            try
            {
                var category = db.Categories
                    .Select(c => new { c.CategoryId, c.CategoryName })
                    .ToList();

                cbCategory.DataSource = category;
                cbCategory.DisplayMember = "CategoryName";
                cbCategory.ValueMember = "CategoryId";
            }catch (Exception ex)
            {
                MessageBox.Show("Error: " +  ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTruck()
        {
            try
            {
                var truck = db.Trucks
                    .Select(t => new
                    {
                        t.TruckId,
                        TruckDisplay = t.LicensePlate + "-" + t.DriverName
                    })
                    .ToList();

                cbTruck.DataSource = truck;
                cbTruck.DisplayMember = "TruckDisplay";
                cbTruck.ValueMember = "TruckId";
            }catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadShipment()
        {
            try
            {
                var querySS = db.Shipments
                    .Join(db.ShipmentStatus,
                          s => s.StatusId,
                          ss => ss.StatusId,
                          (s, ss) => new { s, ss});


                var queryT = db.Trucks
                    .Join(db.Categories,
                          t => t.CategoryId,
                          c => c.CategoryId,
                          (t , c) => new {t, c})
                    .Join(db.TruckStatus,
                          tc => tc.t.StatusId,
                          ts => ts.StatusId,
                          (tc, ts) => new {tc.t, tc.c, ts});

                var result = querySS
                    .Join(queryT,
                          ss => ss.s.TruckId,
                          t => t.t.TruckId,
                          (ss, t) => new
                          {
                              ss.s.ShipmentId,
                              ss.s.ShipmentDate,
                              ss.s.Distance,
                              ss.s.Weight,
                              ss.s.Cost,
                              StatusName = ss.ss.StatusName,
                              LicencePlate = t.t.LicensePlate,
                              DriverName = t.t.DriverName,
                              CategoryName = t.c
                          }).ToList();

                dgvShipment.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                var categoryId = Convert.ToInt32(cbCategory.SelectedValue);

                var category = db.Categories.FirstOrDefault(c => c.CategoryId == categoryId);

                if (category == null) return;

                decimal distance = numDistance.Value;
                decimal cost = distance * category.RatePerKM;

                lblCost.Text = cost.ToString("N0");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void brnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (numWeight.Value < 0)
                {
                    MessageBox.Show("Weight must be greaten than 0!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbTruck.SelectedValue == null)
                {
                    MessageBox.Show("Chose the truck first!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(lblCost.Text))
                {
                    MessageBox.Show("Click Count for calculate Cost!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want add this Shipment?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.No) return;

                var status = db.ShipmentStatus.FirstOrDefault(s => s.StatusName == "Active");

                var newShipment = new Shipment
                {
                    TruckId = Convert.ToInt32(cbCategory.SelectedValue),
                    StatusId = status.StatusId,
                    ShipmentDate = dtpShipment.Value.Date,
                    Weight = Convert.ToInt32(numWeight.Value),
                    Distance = Convert.ToInt32(numDistance.Value),
                    Cost = Convert.ToInt32(lblCost.Text.Replace(",", ""))

                };

                db.Shipments.InsertOnSubmit(newShipment);
                db.SubmitChanges();

                MessageBox.Show("Shipment add successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInput();
                LoadShipment();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInput()
        {
            cbTruck.SelectedIndex = 0;
            cbCategory.SelectedIndex = 0;
            numWeight.Value = 0;
            numDistance.Value = 0;
            lblCost.Text = "";
            dtpShipment.Value = DateTime.Today;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
    }
}
