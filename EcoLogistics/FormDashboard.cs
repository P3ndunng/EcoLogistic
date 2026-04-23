using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace EcoLogistics
{
    public partial class FormDashboard : Form
    {
        DataClasses1DataContext db = new DataClasses1DataContext();
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            LoadKategori();
            LoadDashboard(0);
        }

        private void LoadKategori()
        {
            try
            {
                var KategoriList = db.Categories
                    .Select(c => new { c.CategoryId, c.CategoryName })
                    .ToList();

                var allList = new[] {new {CategoryId = 0, CategoryName = "--Semua Kategori--"}}
                    .Concat(KategoriList)
                    .ToList();

                cbKategori.DataSource = allList;
                cbKategori.DisplayMember = "CategoryName";
                cbKategori.ValueMember = "CategoryId";

            }catch (Exception ex)
            {
                MessageBox.Show("Error Load Categori: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboard(int CategoryId)
        {
            LoadTotalRevenue();
            LoadActiveAmount();
            LoadChartBulanan(CategoryId);
        }

        private void LoadTotalRevenue()
        {
            try
            {
                DateTime today = DateTime.Now;

                decimal total = db.Shipments
                    .Where(s => s.ShipmentDate.HasValue &&
                                s.ShipmentDate.Value.Year == today.Year &&
                                s.ShipmentDate.Value.Month == today.Month &&
                                 s.ShipmentDate.Value.Day == today.Day)
                    .Sum(s => (decimal?)s.Cost) ?? 0;

                lblPendapatan.Text = "Rp: " + total.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Load Revenue" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActiveAmount()
        {
            try
            {
                var smStatus = db.ShipmentStatus.FirstOrDefault(a => a.StatusName == "Active");

                if (smStatus == null) return;

                decimal amount = db.Shipments
                    .Where(s => s.StatusId == smStatus.StatusId)
                    .Count();

                decimal totalCost = db.Shipments
                                       .Where(s => s.StatusId == smStatus.StatusId)
                                       .Sum(s => (decimal?)s.Cost) ?? 0;

                lblPAktif.Text = amount.ToString() + "Pengiriman";
                lblPendapatan.Text = "Rp" + totalCost.ToString("N0");
            }catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChartBulanan(int CategoryId)
        {
            try
            {
                var query = db.Shipments
                    .Where(s => s.ShipmentDate.HasValue &&
                                s.ShipmentDate.Value.Year == 2026)
                    .Join(db.Trucks,
                        s => s.TruckId,
                        t => t.TruckId,
                        (s, t) => new { s, t })
                    .Join(db.Categories,
                        st => st.t.CategoryId,
                        c => c.CategoryId,
                        (st, c) => new { st.s, st.t, c });

                if (CategoryId != 0)
                {
                    query = query.Where(x => x.c.CategoryId == CategoryId);
                }

                var result = query
                    .GroupBy(x => x.s.ShipmentDate.Value.Month)
                    .Select(g => new
                    {
                        Mount = g.Key,
                        Amount = g.Count()
                    })
                    .OrderBy(x => x.Mount)
                    .ToList();

                ChartPengiriman.Series.Clear();
                ChartPengiriman.ChartAreas.Clear();

                ChartArea area = new ChartArea("Main Area");
                area.AxisX.Title = "Month";
                area.AxisX.Title = "Amount Deliveries";
                area.AxisX.Minimum = 0;
                ChartPengiriman.ChartAreas.Add(area);

                Series series = new Series("Deliveries");
                series.ChartType = SeriesChartType.Column;
                series.Color = Color.SteelBlue;
                series.IsValueShownAsLabel = true;

                string[] monthName = { "", "Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des"};

                var dictMonth = result.ToDictionary(x => x.Mount, x => x.Amount);

                for (int i = 1; i <= 12; i++)
                {
                    int amount = dictMonth.ContainsKey(i) ? dictMonth[i] : 0;
                    series.Points.AddXY(monthName[i], amount);
                }

                ChartPengiriman.Series.Add(series);
                ChartPengiriman.Titles.Clear();
                ChartPengiriman.Titles.Add("Monthly Shipments - 2026");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFIlter_Click(object sender, EventArgs e)
        {
            int CategoryId = Convert.ToInt32(cbKategori.SelectedValue);
            LoadDashboard(CategoryId);
        }

        private void FormDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            db.Dispose();
        }
    }
}
