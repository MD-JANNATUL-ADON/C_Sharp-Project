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
    public partial class FormManagerOrders : Form
    {
        private FormManagerHome Home { get; set; }
        private DataTable CartDataTable { get; set; }

        private DataAccess Da { get; set; }
        public FormManagerOrders()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            PopulateGridView();
            

        }
        private void InitializeCartDataTable()
        {
            CartDataTable = new DataTable();
            CartDataTable.Columns.Add("order_item_id", typeof(int));
            CartDataTable.Columns.Add("order_id", typeof(int));
            CartDataTable.Columns.Add("item_id", typeof(int));
            CartDataTable.Columns.Add("quantity", typeof(int));
            CartDataTable.Columns.Add("subtotal", typeof(decimal));
        }
        private void PopulateGridView(string sql = "SELECT * FROM order_items;")
        {
            var ds = Da.ExecuteQuery(sql);
            dgvORDERS.DataSource = ds.Tables[0];
        }
        public FormManagerOrders(FormManagerHome home)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Home = home;
            PopulateGridView();

        }

        private void ClearOrderItemFields()
        {
            txtORDERITEMID.Clear();
            txtORDEREDID.Clear();
            txtQUANTITY.Clear();
            txtSUBTOTAL.Clear();
        }
        private void btnBACK_Click_1(object sender, EventArgs e)
        {
            this.Home.Show();
            this.Hide();
        }
        private decimal CalculateSubtotal(int itemId, int quantity)
        {
            try
            {
                
                string sql = $"SELECT price FROM menu_items WHERE item_id = {itemId}";
                var ds = Da.ExecuteQuery(sql);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    decimal itemPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["price"]);
                    return itemPrice * itemPrice;
                }
                else
                {
                    MessageBox.Show($"Item with ID {itemId} not found in the menu.");
                    return 0;
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show($"An error occurred while calculating subtotal. Error Info: {exc.Message}");
                return 0;
            }
        }
        private void btnSHOW_Click(object sender, EventArgs e)
        {
            PopulateGridView();
        }

        private void ClearAll()
        {
            
            dgvORDERS.Rows.Clear();
            ClearOrderItemFields();
        }

        private void txtORDERID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToAddOrderItem())
                {
                    MessageBox.Show("Please fill all required fields to add an order item.");
                    return;
                }

                int orderId = int.Parse(txtORDERITEMID.Text);
                int itemId = int.Parse(txtORDEREDID.Text);

                if (!IsValidItemId(itemId))
                {
                    MessageBox.Show($"Invalid Item ID: {itemId}");
                    return;
                }

                int quantity = int.Parse(txtQUANTITY.Text);
                decimal subtotal = CalculateSubtotal(itemId, quantity);

              
                CartDataTable.Rows.Add(0, orderId, itemId, quantity, subtotal);

                MessageBox.Show("Order item added to cart successfully.");

                ClearOrderItemFields();
                PopulateGridView();
            }
            catch (Exception exc)
            {
                MessageBox.Show($"An error occurred while adding the order item.\nError Info: {exc.Message}");
            }

        }
    

        private void btnPLACEORDER_Click(object sender, EventArgs e)
        {
            try
            {
                if (CartDataTable.Rows.Count == 0)
                {
                    MessageBox.Show("Cart is empty. Add items to the cart before placing an order.");
                    return;
                }

           
                foreach (DataRow row in CartDataTable.Rows)
                {
                    int orderId = Convert.ToInt32(row["order_id"]);
                    int itemId = Convert.ToInt32(row["item_id"]);
                    int quantity = Convert.ToInt32(row["quantity"]);
                    decimal subtotal = Convert.ToDecimal(row["subtotal"]);

                   
                    InsertOrderItemIntoDatabase(orderId, itemId, quantity, subtotal);
                }

                MessageBox.Show("Order placed successfully.");

             
                CartDataTable.Rows.Clear();
                PopulateGridView();
            }
            catch (Exception exc)
            {
                MessageBox.Show($"An error occurred while placing the order.\nError Info: {exc.Message}");
            }
        }

        private void InsertOrderItemIntoDatabase(int orderId, int itemId, int quantity, decimal subtotal)
        {
            try
            {
 
                string sql = $"INSERT INTO order_items (order_id, item_id, quantity, subtotal) VALUES ({orderId}, {itemId}, {quantity}, {subtotal})";


                Da.ExecuteQuery(sql);


                MessageBox.Show("Order item inserted into the database successfully.");
            }
            catch (Exception exc)
            {
                MessageBox.Show($"An error occurred while inserting the order item into the database.\nError Info: {exc.Message}");
            }
        }

       
        private bool IsValidToAddOrderItem()
        {

            return !string.IsNullOrEmpty(txtORDERITEMID.Text) &&
                     !string.IsNullOrEmpty(txtORDEREDID.Text) &&
                     !string.IsNullOrEmpty(txtitemid.Text) &&
                     !string.IsNullOrEmpty(txtQUANTITY.Text) &&
                     !string.IsNullOrEmpty(txtSUBTOTAL.Text);
        }

        private void dgvORDERS_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow selectedRow = dgvORDERS.Rows[e.RowIndex];
                    txtORDERITEMID.Text = selectedRow.Cells["order_item_id"].Value.ToString();
                    txtORDEREDID.Text = selectedRow.Cells["order_id"].Value.ToString();
                    txtitemid.Text = selectedRow.Cells["item_id"].Value.ToString();
                    txtQUANTITY.Text = selectedRow.Cells["quantity"].Value.ToString();
                    txtSUBTOTAL.Text = selectedRow.Cells["subtotal"].Value.ToString();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show($"An error occurred while handling double-click event. Error Info: {exc.Message}");
            }
        }
        private bool IsValidItemId(int itemId)
        {
            try
            {
                string sql = $"SELECT COUNT(*) FROM menu_items WHERE item_id = {itemId}";
                var ds = Da.ExecuteQuery(sql);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int itemCount = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                    return itemCount > 0;
                }

                return false;
            }
            catch (Exception exc)
            {
                MessageBox.Show($"An error occurred while validating the item ID. Error Info: {exc.Message}");
                return false;
            }
        }
    }
}
