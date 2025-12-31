using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Restaurent_Management_Systam
{
    public partial class FormManagerReservation : Form
    {
        private FormManagerHome Home { get; set; }
        private DataAccess Da { get; set; }
        public FormManagerReservation()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        private void PopulateGridView(string sql = "select * from reservations;")
        {
            var ds = Da.ExecuteQuery(sql);
            {
                this.dgvRESERVATION.DataSource = ds.Tables[0];
            }
        }
        public FormManagerReservation(FormManagerHome home)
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



        private void FormManagerReservation_Load(object sender, EventArgs e)
        {
            //this.PopulateGridView();
            this.dgvRESERVATION.ClearSelection();
          //  DateTime dNow = DateTime.Now;
            //txtRESERVATIONDATE.Text = (dNow.ToString("MM/dd/yyyy"));
            //  this.AutoIdGenerate();
        }

        private void btnSHOW_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }
        private void ClearAll()
        {
            this.txtRESERVATIONID.Clear();
            this.txtCUSTOMER.Clear();
            this.txtRESERVATIONDATE.Clear();
            this.cmbGUESTNUMBER.SelectedIndex = -1;
            this.dgvRESERVATION.ClearSelection();
        }

        private void btnREFRESH_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRESERVATIONID.Text))
                {
                    MessageBox.Show("Please select a reservation to delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this reservation?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                int reservationId = Convert.ToInt32(txtRESERVATIONID.Text);

                string sql = $"DELETE FROM reservations WHERE reservation_id = {reservationId}";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Reservation deleted successfully.");
                    PopulateGridView();
                    ClearAll();
                }
                else
                {
                    MessageBox.Show("Failed to delete reservation. Please try again.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred. Error Info: " + exc.Message);
            }
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRESERVATIONID.Text))
                {
                    MessageBox.Show("Please select a reservation_id to edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to update this manager's information?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                string id = txtRESERVATIONID.Text;
                string customer = txtCUSTOMER.Text;
                string reservation_date = txtRESERVATIONDATE.Text;
                string guest_number = cmbGUESTNUMBER.Text;

               
                string sql = $"UPDATE reservations SET customer_id = '{customer}', reservation_date = '{reservation_date}', num_guests = '{guest_number}' WHERE reservation_id = '{id}'";

                int count = Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("reservation information updated successfully.");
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
    



   

    private void txtSEARCh_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from reservations where reservation_id like '%" + this.txtSEARCh.Text + "%' ;";
            this.PopulateGridView(sql);
        }
        private bool IsValidToReserv()
        {
            if (String.IsNullOrEmpty(this.txtCUSTOMER.Text) || String.IsNullOrEmpty(this.txtRESERVATIONDATE.Text) || String.IsNullOrEmpty(this.txtRESERVATIONID.Text) || String.IsNullOrEmpty(this.cmbGUESTNUMBER.Text))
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
                if (!IsValidToReserv())
                {
                    MessageBox.Show("Empty fields are not allowed. Please, fill all the information.");
                    return;
                }

                // Assuming the columns in your 'reservations' table are: customer_name, reservation_date, reservation_id, num_guests
                var sql = "INSERT INTO reservations (customer_id, reservation_date, reservation_id, num_guests) " +
                          $"VALUES ('{this.txtCUSTOMER.Text}', '{this.txtRESERVATIONDATE.Text}', {this.txtRESERVATIONID.Text}, {this.cmbGUESTNUMBER.Text});";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Reservation Added!");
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

        

        private void dgvRESERVATION_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            this.txtRESERVATIONID.Text = this.dgvRESERVATION.CurrentRow.Cells[0].Value.ToString();
            this.txtCUSTOMER.Text = this.dgvRESERVATION.CurrentRow.Cells[1].Value.ToString();
            this.txtRESERVATIONDATE.Text = this.dgvRESERVATION.CurrentRow.Cells[2].Value.ToString();
            this.cmbGUESTNUMBER.Text = this.dgvRESERVATION.CurrentRow.Cells[3].Value.ToString();
        }

        private void txtRESERVATIONDATE_Validating(object sender, CancelEventArgs e)
        {
            if (!DateTime.TryParse(txtRESERVATIONDATE.Text, out DateTime reservationDate))
            {
                e.Cancel = true;
                MessageBox.Show("Invalid reservation date format. Please enter a valid date in MM/dd/yyyy format.");
            }
        }
    }
}
