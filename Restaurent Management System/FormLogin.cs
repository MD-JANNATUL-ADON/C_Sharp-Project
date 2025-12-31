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
    public partial class FormLogin : Form
    {
        private FormStart Start { get; set; }
        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            
    }
        private DataAccess Da { get; set; }
        public FormLogin(FormStart start) : this()
        {
            this.Start = start;
        }


        private void Btnlgn_Click(object sender, EventArgs e)
        {
            var sql = "select * from login where user_id = '" + this.txtID.Text.ToLower() + "' and password = '" + this.txtpass.Text + "';";
            var ds = this.Da.ExecuteQuery(sql);
            if (String.IsNullOrEmpty(this.txtID.Text))
            {
                MessageBox.Show("Empty employee Id!");
                return;
            }

            if (String.IsNullOrEmpty(this.txtpass.Text))
            {
                MessageBox.Show("Enter Password!");
                return;
            }

            if (ds.Tables[0].Rows.Count == 1)
            {
                if (ds.Tables[0].Rows[0][3].ToString() == "Admin")
                {
                    new FormAdminHome(this).Show();
                    this.Hide();
                }
                else if (ds.Tables[0].Rows[0][3].ToString() == "Manager")
                {
                    new FormManagerHome(this).Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Sorry! Invalid User!");
            }
            this.txtID.Text = "";
            this.txtpass.Text = "";
        }

    

    private void Btnback_Click(object sender, EventArgs e)
        {
            this.Start.Show();
            this.Hide();
        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}