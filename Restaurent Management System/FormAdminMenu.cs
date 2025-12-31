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
    public partial class FormAdminMenu : Form
    {

    private FormAdminHome Home { get; set; }

    private DataAccess Da { get; set; }

    public FormAdminMenu()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        public FormAdminMenu(FormAdminHome home)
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


        private void PopulateGridView(string sql = "select * from menu_items;")
        {
            var ds = Da.ExecuteQuery(sql);
            {

                this.dgvMenu.DataSource = ds.Tables[0];
            }
        }


        private void txtseach_TextChanged(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM menu_item WHERE item_id LIKE '%" +this.txtseach.Text+"%';";

            this.PopulateGridView(sql);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.dgvMenu.ClearSelection();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void dgvBook_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
