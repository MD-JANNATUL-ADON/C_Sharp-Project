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
    public partial class FormAdminEmployess : Form
    {
        private DataAccess Da { get; set; }

        private FormAdminHome Home { get; set; }
        public FormAdminEmployess()
        {
            InitializeComponent();
            this.Da = new DataAccess();
             this.PopulateGridView();
        }
        public FormAdminEmployess(FormAdminHome home)
        {
      
            InitializeComponent();
            this.Da = new DataAccess();
            this.Home = home;
        }
        private void PopulateGridView(string sql = "select * from employee ;")
        {
            var ds = Da.ExecuteQuery(sql);
            {

                this.dgvEmp.DataSource = ds.Tables[0];
            }
        }
        private void btnback_Click(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();
        }

        private void FormAdminEmployess_Load(object sender, EventArgs e)
        {
            this.dgvEmp.ClearSelection();
            //  this.AutoIdGenerate();
        }


        private void btnREFRESH_Click(object sender, EventArgs e)
        {
            this.dgvEmp.ClearSelection();
            this.ClearAll();
            //  this.AutoIdGenerate();
        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSaveEmployee())
                {
                    MessageBox.Show("Empty fields are not allowed. Please, fill all the information.");
                    return;
                }

                // Exclude the ID from the INSERT statement
                var sql = $"insert into employee (name, position, salary) values('{this.textName.Text}', '{this.cmbPosition.Text}', '{this.txtSalary.Text}');";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Employee Added!");
                else
                    MessageBox.Show("Failed to add employee! Try again.");

                PopulateGridView();
                ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred due to invalid input.\nError Info:" + exc.Message);
            }
        }


        private void btnUPDATE_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    MessageBox.Show("Please select an employee to edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to update this employee's information?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                string id = txtID.Text;
                string newName = textName.Text;
                string newPosition = cmbPosition.Text;
                string newSalary = txtSalary.Text;

                string sql = $"UPDATE employee SET name = '{newName}', position = '{newPosition}', salary = '{newSalary}' WHERE employee_id = '{id}'";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Employee information updated successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to update employee information. Please try again.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred. Error Info: " + exc.Message);
            }
        }


        private void btnDELETE_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    MessageBox.Show("Please select an employee to delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this employee?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                string id = txtID.Text;

                string sql = $"DELETE FROM employee WHERE employee_id = '{id}'";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Employee deleted successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to delete employee. Please try again.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred. Error Info: " + exc.Message);
            }
        }
        private void ClearAll()
        {
            this.txtID.Clear();
            this.textName.Clear();
            this.cmbPosition.SelectedIndex = -1;
            this.txtSalary.Clear();
            this.dgvEmp.ClearSelection();
        }

        private bool IsValidToSaveEmployee()
        {
            if (String.IsNullOrEmpty(this.txtID.Text) || String.IsNullOrEmpty(this.textName.Text) || String.IsNullOrEmpty(this.cmbPosition.Text) || String.IsNullOrEmpty(this.txtSalary.Text))
            {
                return false;
            }
            else
            {
                
                return true;
            }
        }

        private void btnSHOW_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void dgvEmp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtID.Text = this.dgvEmp.CurrentRow.Cells[0].Value.ToString();
            this.textName.Text = this.dgvEmp.CurrentRow.Cells[1].Value.ToString();
            this.txtSalary.Text = this.dgvEmp.CurrentRow.Cells[3].Value.ToString();
            this.cmbPosition.Text = this.dgvEmp.CurrentRow.Cells[2].Value.ToString();
        }



    }
}
