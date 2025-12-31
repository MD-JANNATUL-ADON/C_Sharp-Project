using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurent_Management_Systam
{
    public partial class FormAdminHome : Form
    {
      
        private FormLogin Login { get; set; }
        public FormAdminHome()
        {
            InitializeComponent();
        }
        public FormAdminHome(FormLogin login) : this()
        {
            this.Login = login;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Login.Show();
            this.Hide();
        }

        private void Btndashboard_Click(object sender, EventArgs e)
        {
            new FormAdminDashboard(this).Show();
            this.Hide();
        }

        private void Btncustomer_Click(object sender, EventArgs e)
        {
            new FormAdminVIPCustomer(this).Show();
            this.Hide();
        }

        private void Btnmenu_Click(object sender, EventArgs e)
        {
            new FormAdminMenu(this).Show();
            this.Hide();
        }

        private void btnEMP_Click(object sender, EventArgs e)
        {
            new FormAdminEmployess(this).Show();
            this.Hide(); 

        }

        

        private void btnMANAGER_Click(object sender, EventArgs e)
        {
            new FormAdminManager(this).Show();
            this.Hide();
        }

        private void BtnORDERS_Click(object sender, EventArgs e)
        {
            new FormAdminOrders(this).Show();
            this.Hide();
        }
    }
}
