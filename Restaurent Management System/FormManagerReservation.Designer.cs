namespace Restaurent_Management_Systam
{
    partial class FormManagerReservation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBACK = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmbGUESTNUMBER = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRESERVATIONDATE = new System.Windows.Forms.TextBox();
            this.btnDELETE = new System.Windows.Forms.Button();
            this.btnREFRESH = new System.Windows.Forms.Button();
            this.btnUpd = new System.Windows.Forms.Button();
            this.btnSHOW = new System.Windows.Forms.Button();
            this.btnADD = new System.Windows.Forms.Button();
            this.txtCUSTOMER = new System.Windows.Forms.TextBox();
            this.txtRESERVATIONID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSEARCh = new System.Windows.Forms.TextBox();
            this.dgvRESERVATION = new System.Windows.Forms.DataGridView();
            this.reservation_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customer_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reservation_date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.num_guests = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRESERVATION)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.IndianRed;
            this.panel1.Controls.Add(this.btnBACK);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(1, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1568, 150);
            this.panel1.TabIndex = 0;
            // 
            // btnBACK
            // 
            this.btnBACK.BackColor = System.Drawing.Color.Firebrick;
            this.btnBACK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBACK.Location = new System.Drawing.Point(1301, 24);
            this.btnBACK.Name = "btnBACK";
            this.btnBACK.Size = new System.Drawing.Size(149, 52);
            this.btnBACK.TabIndex = 26;
            this.btnBACK.Text = "Back";
            this.btnBACK.UseVisualStyleBackColor = false;
            this.btnBACK.Click += new System.EventHandler(this.btnBACK_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 26F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(636, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(317, 67);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reservation";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.IndianRed;
            this.panel3.Controls.Add(this.cmbGUESTNUMBER);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.txtRESERVATIONDATE);
            this.panel3.Controls.Add(this.btnDELETE);
            this.panel3.Controls.Add(this.btnREFRESH);
            this.panel3.Controls.Add(this.btnUpd);
            this.panel3.Controls.Add(this.btnSHOW);
            this.panel3.Controls.Add(this.btnADD);
            this.panel3.Controls.Add(this.txtCUSTOMER);
            this.panel3.Controls.Add(this.txtRESERVATIONID);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label2);
            this.panel3.ForeColor = System.Drawing.Color.IndianRed;
            this.panel3.Location = new System.Drawing.Point(695, 226);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(806, 639);
            this.panel3.TabIndex = 24;
            // 
            // cmbGUESTNUMBER
            // 
            this.cmbGUESTNUMBER.FormattingEnabled = true;
            this.cmbGUESTNUMBER.Items.AddRange(new object[] {
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cmbGUESTNUMBER.Location = new System.Drawing.Point(231, 179);
            this.cmbGUESTNUMBER.Name = "cmbGUESTNUMBER";
            this.cmbGUESTNUMBER.Size = new System.Drawing.Size(525, 28);
            this.cmbGUESTNUMBER.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label4.Location = new System.Drawing.Point(30, 182);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 25);
            this.label4.TabIndex = 11;
            this.label4.Text = "Guest Number";
            // 
            // txtRESERVATIONDATE
            // 
            this.txtRESERVATIONDATE.Location = new System.Drawing.Point(231, 138);
            this.txtRESERVATIONDATE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRESERVATIONDATE.Name = "txtRESERVATIONDATE";
            this.txtRESERVATIONDATE.Size = new System.Drawing.Size(525, 26);
            this.txtRESERVATIONDATE.TabIndex = 10;
            this.txtRESERVATIONDATE.Validating += new System.ComponentModel.CancelEventHandler(this.txtRESERVATIONDATE_Validating);
            // 
            // btnDELETE
            // 
            this.btnDELETE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDELETE.Location = new System.Drawing.Point(534, 293);
            this.btnDELETE.Name = "btnDELETE";
            this.btnDELETE.Size = new System.Drawing.Size(131, 38);
            this.btnDELETE.TabIndex = 27;
            this.btnDELETE.Text = "Delete";
            this.btnDELETE.UseVisualStyleBackColor = true;
            this.btnDELETE.Click += new System.EventHandler(this.btnDELETE_Click);
            // 
            // btnREFRESH
            // 
            this.btnREFRESH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnREFRESH.Location = new System.Drawing.Point(378, 249);
            this.btnREFRESH.Name = "btnREFRESH";
            this.btnREFRESH.Size = new System.Drawing.Size(122, 38);
            this.btnREFRESH.TabIndex = 28;
            this.btnREFRESH.Text = "Refresh";
            this.btnREFRESH.UseVisualStyleBackColor = true;
            this.btnREFRESH.Click += new System.EventHandler(this.btnREFRESH_Click);
            // 
            // btnUpd
            // 
            this.btnUpd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpd.Location = new System.Drawing.Point(378, 293);
            this.btnUpd.Name = "btnUpd";
            this.btnUpd.Size = new System.Drawing.Size(122, 38);
            this.btnUpd.TabIndex = 26;
            this.btnUpd.Text = "Update";
            this.btnUpd.UseVisualStyleBackColor = true;
            this.btnUpd.Click += new System.EventHandler(this.btnUpd_Click);
            // 
            // btnSHOW
            // 
            this.btnSHOW.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSHOW.Location = new System.Drawing.Point(534, 249);
            this.btnSHOW.Name = "btnSHOW";
            this.btnSHOW.Size = new System.Drawing.Size(131, 38);
            this.btnSHOW.TabIndex = 29;
            this.btnSHOW.Text = "Show";
            this.btnSHOW.UseVisualStyleBackColor = true;
            this.btnSHOW.Click += new System.EventHandler(this.btnSHOW_Click);
            // 
            // btnADD
            // 
            this.btnADD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnADD.Location = new System.Drawing.Point(251, 292);
            this.btnADD.Name = "btnADD";
            this.btnADD.Size = new System.Drawing.Size(101, 39);
            this.btnADD.TabIndex = 25;
            this.btnADD.Text = "Add";
            this.btnADD.UseVisualStyleBackColor = true;
            this.btnADD.Click += new System.EventHandler(this.btnADD_Click);
            // 
            // txtCUSTOMER
            // 
            this.txtCUSTOMER.Location = new System.Drawing.Point(231, 83);
            this.txtCUSTOMER.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCUSTOMER.Name = "txtCUSTOMER";
            this.txtCUSTOMER.Size = new System.Drawing.Size(525, 26);
            this.txtCUSTOMER.TabIndex = 7;
            // 
            // txtRESERVATIONID
            // 
            this.txtRESERVATIONID.Location = new System.Drawing.Point(231, 32);
            this.txtRESERVATIONID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRESERVATIONID.Name = "txtRESERVATIONID";
            this.txtRESERVATIONID.Size = new System.Drawing.Size(525, 26);
            this.txtRESERVATIONID.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Info;
            this.label6.Location = new System.Drawing.Point(30, 139);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(177, 25);
            this.label6.TabIndex = 4;
            this.label6.Text = "Reservation Date";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Info;
            this.label3.Location = new System.Drawing.Point(30, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Customer ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Info;
            this.label2.Location = new System.Drawing.Point(27, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Reservation ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(690, 172);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(139, 25);
            this.label5.TabIndex = 30;
            this.label5.Text = "Search By ID";
            // 
            // txtSEARCh
            // 
            this.txtSEARCh.Location = new System.Drawing.Point(843, 173);
            this.txtSEARCh.Name = "txtSEARCh";
            this.txtSEARCh.Size = new System.Drawing.Size(352, 26);
            this.txtSEARCh.TabIndex = 31;
            this.txtSEARCh.TextChanged += new System.EventHandler(this.txtSEARCh_TextChanged);
            // 
            // dgvRESERVATION
            // 
            this.dgvRESERVATION.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRESERVATION.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.reservation_id,
            this.customer_id,
            this.reservation_date,
            this.num_guests});
            this.dgvRESERVATION.Location = new System.Drawing.Point(13, 226);
            this.dgvRESERVATION.Name = "dgvRESERVATION";
            this.dgvRESERVATION.RowHeadersWidth = 62;
            this.dgvRESERVATION.RowTemplate.Height = 28;
            this.dgvRESERVATION.Size = new System.Drawing.Size(676, 412);
            this.dgvRESERVATION.TabIndex = 32;
            this.dgvRESERVATION.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRESERVATION_CellDoubleClick_1);
            // 
            // reservation_id
            // 
            this.reservation_id.DataPropertyName = "reservation_id";
            this.reservation_id.HeaderText = "reservation_id";
            this.reservation_id.MinimumWidth = 8;
            this.reservation_id.Name = "reservation_id";
            this.reservation_id.Width = 150;
            // 
            // customer_id
            // 
            this.customer_id.DataPropertyName = "customer_id";
            this.customer_id.HeaderText = "customer_id";
            this.customer_id.MinimumWidth = 8;
            this.customer_id.Name = "customer_id";
            this.customer_id.Width = 150;
            // 
            // reservation_date
            // 
            this.reservation_date.DataPropertyName = "reservation_date";
            this.reservation_date.HeaderText = "reservation_date";
            this.reservation_date.MinimumWidth = 8;
            this.reservation_date.Name = "reservation_date";
            this.reservation_date.Width = 150;
            // 
            // num_guests
            // 
            this.num_guests.DataPropertyName = "num_guests";
            this.num_guests.HeaderText = "num_guests";
            this.num_guests.MinimumWidth = 8;
            this.num_guests.Name = "num_guests";
            this.num_guests.Width = 150;
            // 
            // FormManagerReservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1581, 639);
            this.Controls.Add(this.dgvRESERVATION);
            this.Controls.Add(this.txtSEARCh);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Name = "FormManagerReservation";
            this.Text = "FormManagerReservation";
            this.Load += new System.EventHandler(this.FormManagerReservation_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRESERVATION)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtRESERVATIONDATE;
        private System.Windows.Forms.TextBox txtCUSTOMER;
        private System.Windows.Forms.TextBox txtRESERVATIONID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnADD;
        private System.Windows.Forms.Button btnUpd;
        private System.Windows.Forms.Button btnDELETE;
        private System.Windows.Forms.Button btnBACK;
        private System.Windows.Forms.Button btnREFRESH;
        private System.Windows.Forms.Button btnSHOW;
        private System.Windows.Forms.ComboBox cmbGUESTNUMBER;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSEARCh;
        private System.Windows.Forms.DataGridView dgvRESERVATION;
        private System.Windows.Forms.DataGridViewTextBoxColumn reservation_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn customer_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn reservation_date;
        private System.Windows.Forms.DataGridViewTextBoxColumn num_guests;
    }
}