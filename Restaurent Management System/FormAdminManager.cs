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
    public partial class FormAdminManager : Form
    {
       

        private DataAccess Da { get; set; }
        private FormAdminHome Home { get; set; }

        public FormAdminManager()
            {
                InitializeComponent();
            this.Da = new DataAccess();
             this.PopulateGridView();
        }


        private void PopulateGridView(string sql = "select user_id, name, password,position from login where position='Manager';")
        {
            var ds = Da.ExecuteQuery(sql);
            {
             
                this.dgvManager.DataSource = ds.Tables[0];
            }
        }
        public FormAdminManager(FormAdminHome home)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Home = home;
        }

        
        private void btnBACK_Click_1(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();
        }

        private void txtSearchManager_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from login where user_id like '" + this.txtSearchManager.Text + "%' AND position='Manager';";
            this.PopulateGridView(sql);
        }




        private bool IsValidToSaveManager()
        {
            if (String.IsNullOrEmpty(this.txtUserID.Text) || String.IsNullOrEmpty(this.txtName.Text) || String.IsNullOrEmpty(this.txtPass.Text) || String.IsNullOrEmpty(this.cmbposition.Text))
            {
                return false;
            }
            else
                return true;
        }
       

     
        private void btnDELETE_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUserID.Text))
                {
                    MessageBox.Show("Please select a manager to delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this manager?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                string id = txtUserID.Text;

                string sql = $"DELETE FROM login WHERE user_id = '{id}'";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Manager deleted successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to delete manager. Please try again.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred. Error Info: " + exc.Message);
            }
        }

        private void btnSHOW_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }
        private void ClearAll()
        {
            this.txtName.Clear();
            this.txtPass.Clear();
            this.txtUserID.Clear();
            this.cmbposition.SelectedIndex = -1;
            this.dgvManager.ClearSelection();
        }
        private void btnREFRESH_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        
        private void FormAdminManager_Load(object sender, EventArgs e)
        {
            //this.PopulateGridView();
            this.dgvManager.ClearSelection();
          //  this.AutoIdGenerate();
        }

       
       

        

        private void dgvManager_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtUserID.Text = this.dgvManager.CurrentRow.Cells[0].Value.ToString();
            this.txtName.Text = this.dgvManager.CurrentRow.Cells[1].Value.ToString();
            this.txtPass.Text = this.dgvManager.CurrentRow.Cells[2].Value.ToString();
            this.cmbposition.Text = this.dgvManager.CurrentRow.Cells[3].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSaveManager())
                {
                    MessageBox.Show("Empty fields are not allowed. Please, fill all the information.");
                    return;
                }

                var sql = "insert into login values('" + this.txtUserID.Text + "', '" + this.txtName.Text + "', '" + this.txtPass.Text + "', '" + this.cmbposition.Text + "'); ";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Manager Added!");
                else
                    MessageBox.Show("Failed to add! Try again.");

                PopulateGridView();
                ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred due to invalid input.\nError Info:" + exc.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUserID.Text))
                {
                    MessageBox.Show("Please select a manager to edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to update this manager's information?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                string id = txtUserID.Text;
                string newName = txtName.Text;
                string newPassword = txtPass.Text;
                string newPosition = cmbposition.Text;

                string sql = $"UPDATE login SET name = '{newName}', password = '{newPassword}', position = '{newPosition}' WHERE user_id = '{id}'";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Manager information updated successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to update manager information. Please try again.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred. Error Info: " + exc.Message);
            }
        }
    }
    }
