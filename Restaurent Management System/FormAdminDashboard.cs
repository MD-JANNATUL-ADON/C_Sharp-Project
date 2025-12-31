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
    public partial class FormAdminDashboard : Form
    {
        private FormAdminHome Home { get; set; }
        private DataAccess Da { get; set; }

        public FormAdminDashboard()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            UpdateDashboardCounts();
        }
        public FormAdminDashboard(FormAdminHome home)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Home = home;

        }

        private void btnHOME_Click(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();
        }

        private void waitercount_Click(object sender, EventArgs e)
        {

        }

        private void FormAdminDashboard_Load(object sender, EventArgs e)
        {
            UpdateDashboardCounts();
        }
        private void UpdateDashboardCounts()
        {
            try
            {
                string[] queries = new string[]
                {
            "SELECT * FROM employee WHERE position = 'chef';",
            "SELECT * FROM employee WHERE position = 'waiter';",
            "SELECT * FROM employee WHERE position = 'cleaner';",
            "SELECT * FROM customers;",
            "SELECT * FROM orders;",
            "SELECT * FROM menu_items;",
           "SELECT * FROM login WHERE position = 'Manager';",
            "SELECT * FROM reservations;",
            
                };



                int[] counts = new int[queries.Length];
                int j = 0;

                while (j < queries.Length)
                {
                    DataTable dt = Da.ExecuteQueryTable(queries[j]);
                    counts[j] = dt.Rows.Count;
                    j++;
                }

                lblcountchef.Text = counts[0].ToString();
                lablewaitercount.Text = counts[1].ToString();
                labalecleaner.Text = counts[2].ToString();
                lblecustomercount.Text = counts[3].ToString();
                lbleorderscount.Text = counts[4].ToString();
                lbleitemscount.Text = counts[5].ToString();
                lblemanagerscount.Text = counts[6].ToString();
                lblereservationscount.Text = counts[7].ToString();
               
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error occurred while updating dashboard counts.\nError Info: " + exc.Message);
            }
        }

        private void btnHOME_Click_1(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();

        }

       
    }
}
