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
    public partial class FormManagerMenu : Form
    {
        private FormManagerHome Home { get; set; }
        private DataAccess Da { get; set; }
        public FormManagerMenu()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        public FormManagerMenu(FormManagerHome home)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Home = home;

        }
        private void PopulateGridView(string sql = "select * from menu_items;")
        {
            var ds = Da.ExecuteQuery(sql);
            {

                this.dgvMENU.DataSource = ds.Tables[0];
            }
        }





        private void btnBACK_Click(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();
        }

        private void btnSHOW_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void dgvMENU_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            this.txtITEMID.Text = this.dgvMENU.CurrentRow.Cells[0].Value.ToString();
            this.txtITEMNAME.Text = this.dgvMENU.CurrentRow.Cells[1].Value.ToString();
            this.cmbCATEGORY.Text = this.dgvMENU.CurrentRow.Cells[2].Value.ToString();
            this.txtPRICE.Text = this.dgvMENU.CurrentRow.Cells[3].Value.ToString();
        }

        private void txtSEARCH_TextChanged(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM menu_item WHERE item_id LIKE '%" + this.txtSEARCH.Text + "%';";

            this.PopulateGridView(sql);
        }

        private void btnREFRESH_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }
        private void ClearAll()
        {
            this.txtITEMID.Clear();
            this.txtITEMNAME.Clear();
            this.txtPRICE.Clear();
            this.cmbCATEGORY.SelectedIndex = -1;
            this.dgvMENU.ClearSelection();
        }

     

        private void FormManagerMenu_Load(object sender, EventArgs e)
        {
            this.dgvMENU.ClearSelection();
        }
        private bool IsValidToSaveMenu()
        {
            if (String.IsNullOrEmpty(this.txtITEMID.Text) || String.IsNullOrEmpty(this.txtITEMNAME.Text) || String.IsNullOrEmpty(this.cmbCATEGORY.Text) || String.IsNullOrEmpty(this.txtPRICE.Text))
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

                var sql = $"insert into menu_items (item_name, category, price) values('{this.txtITEMNAME.Text}', '{this.cmbCATEGORY.Text}', {Convert.ToDecimal(this.txtPRICE.Text)}); ";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Menu item Added!");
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
                if (string.IsNullOrWhiteSpace(txtITEMID.Text))
                {
                    MessageBox.Show("Please select a menu item to edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to update this menu item's information?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                int id = Convert.ToInt32(txtITEMID.Text);
                string newName = txtITEMNAME.Text;
                string newCategory = cmbCATEGORY.Text;
                decimal newPrice = Convert.ToDecimal(txtPRICE.Text);

                string sql = $"UPDATE menu_items SET item_name = '{newName}', category = '{newCategory}', price = {newPrice} WHERE item_id = {id}";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Menu item information updated successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to update menu item information. Please try again.");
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
                if (string.IsNullOrWhiteSpace(txtITEMID.Text))
                {
                    MessageBox.Show("Please select a menu item to delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this menu item?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                int id = Convert.ToInt32(txtITEMID.Text);

                string sql = $"DELETE FROM menu_items WHERE item_id = {id}";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Menu item deleted successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to delete menu item. Please try again.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred. Error Info: " + exc.Message);
            }
        }

        
    }
}
