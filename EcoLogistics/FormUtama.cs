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
    public partial class FormUtama : Form
    {
        public FormUtama()
        {
            InitializeComponent();
        }

        private void FormUtama_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Current Role: " + (Session.Role ?? "Empty"));

            truckManagementToolStripMenuItem.Enabled = false;
            dashboardToolStripMenuItem.Enabled = false;
            shipmentEntryToolStripMenuItem.Enabled = false;

            if (Session.Role == "Staff")
            {
                truckManagementToolStripMenuItem.Enabled = true;
                shipmentEntryToolStripMenuItem.Enabled = true;
                dashboardToolStripMenuItem.Enabled = false;
            }

            if (Session.Role == "Manager")
            {
                truckManagementToolStripMenuItem.Enabled = true;
                shipmentEntryToolStripMenuItem.Enabled= true;
                dashboardToolStripMenuItem.Enabled = true;
            }
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Session.Role == "Manager")
            {
                FormDashboard frm = new FormDashboard();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                MessageBox.Show("Access denied! Dashboard menu is Manager-only.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void truckManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Session.Role == "Staff" || Session.Role == "Manager")
            {
                FormTruckManagment frm = new FormTruckManagment();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                MessageBox.Show("Access denied! this menu for Manager and Staff.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void shipmentEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Session.Role == "Manager" || Session.Role == "Staff")
            {
                FormShipmentEntry frm = new FormShipmentEntry();
                frm.MdiParent = this;
                frm.Show();
            }
        }
    }
}
