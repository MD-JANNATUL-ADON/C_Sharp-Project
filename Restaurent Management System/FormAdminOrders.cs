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
    public partial class FormAdminOrders : Form
    {
        private DataAccess Da { get; set; }
        private FormAdminHome Home { get; set; }
        public FormAdminOrders()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        public FormAdminOrders(FormAdminHome home)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Home = home;
        }
        private void PopulateGridView(string sql = "select * from orders;")
        {
            var ds = Da.ExecuteQuery(sql);
            {

                this.dgvORDERS.DataSource = ds.Tables[0];
            }
        }


        


        private void btnrREFRESH_Click(object sender, EventArgs e)
        {
            this.dgvORDERS.ClearSelection();
        }

        private void btnSHOW_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void btnBACK_Click(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();
        }

        private void txtSEARCH_TextChanged(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM orders WHERE order_id LIKE '%" + this.txtSEARCH.Text + "%';";

            this.PopulateGridView(sql);
        }
    }
}
