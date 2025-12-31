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
    public partial class FormManagerVIPCustomer : Form
    {
        private FormManagerHome Home { get; set; }
        private DataAccess Da { get; set; }
        public FormManagerVIPCustomer()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        public FormManagerVIPCustomer(FormManagerHome home)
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
        private void PopulateGridView(string sql = "select * from customers;")
        {
            var ds = Da.ExecuteQuery(sql);
            {

                this.dgvcustomer.DataSource = ds.Tables[0];
            }
        }

        private void dgvcustomer_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtcustomerID.Text = this.dgvcustomer.CurrentRow.Cells[0].Value.ToString();
            this.txtfirstName.Text = this.dgvcustomer.CurrentRow.Cells[1].Value.ToString();
            this.txtLastName.Text = this.dgvcustomer.CurrentRow.Cells[2].Value.ToString();
            this.txtemail.Text = this.dgvcustomer.CurrentRow.Cells[3].Value.ToString();
            this.txtPhone.Text = this.dgvcustomer.CurrentRow.Cells[4].Value.ToString();
        }

        private void btnREFRESH_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }
        private void ClearAll()
        {
            this.txtcustomerID.Clear();
            this.txtemail.Clear();
            this.txtLastName.Clear();
            this.txtfirstName.Clear();
            this.txtPhone.Clear();
            this.dgvcustomer.ClearSelection();
        }
        private void btnSHOW_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }
        private bool IsValidToSaveMenu()
        {
            if (String.IsNullOrEmpty(this.txtcustomerID.Text) || String.IsNullOrEmpty(this.txtemail.Text) || String.IsNullOrEmpty(this.txtfirstName.Text) || String.IsNullOrEmpty(this.txtLastName.Text)|| String.IsNullOrEmpty(this.txtPhone.Text))
            {
                return false;
            }
            else
                return true;
        }
        private void btnADD_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSaveMenu())
                {
                    MessageBox.Show("Empty fields are not allowed. Please, fill all the information.");
                    return;
                }

                var sql = $"INSERT INTO customers (first_name, last_name, email, phone_number) " +
                           $"VALUES ('{this.txtfirstName.Text}', '{this.txtLastName.Text}', '{this.txtemail.Text}', '{this.txtPhone.Text}')";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Customer Added!");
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

        private void btnUPDATE_Click(object sender, EventArgs e)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(txtcustomerID.Text))
                {
                    MessageBox.Show("Please select a customer to edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to update this customer's information?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                int id = Convert.ToInt32(txtcustomerID.Text);
                string firstName = txtfirstName.Text;
                string lastname = txtLastName.Text;
                string phone = txtPhone.Text;
                string email = txtemail.Text;



                string sql = $"UPDATE customers SET first_name = '{firstName}', last_name = '{lastname}', email = '{email}', phone_number = '{phone}' WHERE customer_id = {id}";


                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("customer information updated successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to update customer information. Please try again.");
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
                if (string.IsNullOrWhiteSpace(txtcustomerID.Text))
                {
                    MessageBox.Show("Please select a customer to delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                int id = Convert.ToInt32(txtcustomerID.Text);

                string sql = $"DELETE FROM customers WHERE customer_id = {id}";


                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("customer deleted successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to delete customer. Please try again.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred. Error Info: " + exc.Message);
            }
        }
    

       
        private void FormManagerVIPCustomer_Load(object sender, EventArgs e)
        {
           this.dgvcustomer.ClearSelection();
        }
    }
}
