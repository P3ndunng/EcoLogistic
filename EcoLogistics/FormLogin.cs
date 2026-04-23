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
    public partial class FormLogin : Form
    {
        DataClasses1DataContext db = new DataClasses1DataContext();
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = db.Users.FirstOrDefault(u => u.Username == txtUsername.Text && u.Password == txtPassword.Text);
            if (user != null )
            {
                Session.Role = user.Role;
                Session.Username = user.Username;
                MessageBox.Show("Login Success");
                FormUtama frm = new FormUtama();
                frm.MdiParent = this.MdiParent;
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Incorrect Username and password!");
            }
        }
    }
}
