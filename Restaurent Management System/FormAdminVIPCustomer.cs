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
    public partial class FormAdminVIPCustomer : Form
    {  

         private FormAdminHome Home { get; set; }

        private DataAccess Da { get; set; }
        public FormAdminVIPCustomer()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        private void PopulateGridView(string sql = "select * from customers ;")   
        {
            var ds = Da.ExecuteQuery(sql);
            {

                this.dgvCustomers.DataSource = ds.Tables[0];
            }
        }
        public FormAdminVIPCustomer(FormAdminHome home)
        {
            InitializeComponent();
           this.Da = new DataAccess();
            this.Home = home;
        }

        private void btnBACK_Click(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();
        }

        private void dgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM customers WHERE customer_id LIKE '%" + this.txtSearch.Text + "%';";

            this.PopulateGridView(sql);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.dgvCustomers.ClearSelection();
        } 

        private void btnShow_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        
    }
}
