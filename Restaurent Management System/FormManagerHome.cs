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
    public partial class FormManagerHome : Form
    {

        private FormLogin Login { get; set; }
        public FormManagerHome()
        {
            InitializeComponent();
        }

        public FormManagerHome(FormLogin login) : this()
        {
            this.Login = login;
        }

        
        private void btnBACK_Click(object sender, EventArgs e)
        {
            this.Login.Show();
            this.Hide();
        }

        private void Btnmenu1_Click(object sender, EventArgs e)
        {
            new FormManagerMenu(this).Show();
            this.Hide();
        }

        private void Btncustomer1_Click(object sender, EventArgs e)
        {
            new FormManagerVIPCustomer(this).Show();
            this.Hide();
        }

        private void btnreservation_Click(object sender, EventArgs e)
        {
            new FormManagerReservation(this).Show();
            this.Hide();
        }

        

        private void Btndashboard1_Click(object sender, EventArgs e)
        {
            new FormManagerDashboard(this).Show();
            this.Hide();
        }

        private void btnORDERS_Click(object sender, EventArgs e)
        {
            new FormManagerOrders(this).Show();
            this.Hide();
        }
    }
}
