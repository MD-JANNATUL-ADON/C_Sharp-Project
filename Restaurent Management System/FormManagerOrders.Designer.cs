namespace Restaurent_Management_Systam
{
    partial class FormManagerOrders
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnPLACEORDER = new System.Windows.Forms.Button();
            this.btnSHOW = new System.Windows.Forms.Button();
            this.btnREFRESH = new System.Windows.Forms.Button();
            this.btnADD = new System.Windows.Forms.Button();
            this.dgvORDERS = new System.Windows.Forms.DataGridView();
            this.OrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ti = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Author = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CategoryID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtSUBTOTAL = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtQUANTITY = new System.Windows.Forms.TextBox();
            this.txtitemid = new System.Windows.Forms.TextBox();
            this.txtORDEREDID = new System.Windows.Forms.TextBox();
            this.txtORDERITEMID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSEARCH = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvORDERS)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.IndianRed;
            this.panel1.Controls.Add(this.btnBACK);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(1, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1204, 100);
            this.panel1.TabIndex = 0;
            // 
            // btnBACK
            // 
            this.btnBACK.BackColor = System.Drawing.Color.Firebrick;
            this.btnBACK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBACK.Location = new System.Drawing.Point(1033, 15);
            this.btnBACK.Name = "btnBACK";
            this.btnBACK.Size = new System.Drawing.Size(133, 61);
            this.btnBACK.TabIndex = 25;
            this.btnBACK.Text = "Back";
            this.btnBACK.UseVisualStyleBackColor = false;
            this.btnBACK.Click += new System.EventHandler(this.btnBACK_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(524, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Orders";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.IndianRed;
            this.panel2.Controls.Add(this.btnPLACEORDER);
            this.panel2.Controls.Add(this.btnSHOW);
            this.panel2.Controls.Add(this.btnREFRESH);
            this.panel2.Controls.Add(this.dgvORDERS);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.txtSEARCH);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Font = new System.Drawing.Font("Microsoft Tai Le", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(1, 108);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1509, 538);
            this.panel2.TabIndex = 1;
            // 
            // btnPLACEORDER
            // 
            this.btnPLACEORDER.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPLACEORDER.Location = new System.Drawing.Point(551, 93);
            this.btnPLACEORDER.Name = "btnPLACEORDER";
            this.btnPLACEORDER.Size = new System.Drawing.Size(173, 32);
            this.btnPLACEORDER.TabIndex = 22;
            this.btnPLACEORDER.Text = "Place Order";
            this.btnPLACEORDER.UseVisualStyleBackColor = true;
            this.btnPLACEORDER.Click += new System.EventHandler(this.btnPLACEORDER_Click);
            // 
            // btnSHOW
            // 
            this.btnSHOW.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSHOW.Location = new System.Drawing.Point(983, 84);
            this.btnSHOW.Name = "btnSHOW";
            this.btnSHOW.Size = new System.Drawing.Size(102, 38);
            this.btnSHOW.TabIndex = 34;
            this.btnSHOW.Text = "Show";
            this.btnSHOW.UseVisualStyleBackColor = true;
            this.btnSHOW.Click += new System.EventHandler(this.btnSHOW_Click);
            // 
            // btnREFRESH
            // 
            this.btnREFRESH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnREFRESH.Location = new System.Drawing.Point(1091, 84);
            this.btnREFRESH.Name = "btnREFRESH";
            this.btnREFRESH.Size = new System.Drawing.Size(92, 38);
            this.btnREFRESH.TabIndex = 33;
            this.btnREFRESH.Text = "Refresh";
            this.btnREFRESH.UseVisualStyleBackColor = true;
            // 
            // btnADD
            // 
            this.btnADD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnADD.Location = new System.Drawing.Point(24, 325);
            this.btnADD.Name = "btnADD";
            this.btnADD.Size = new System.Drawing.Size(75, 39);
            this.btnADD.TabIndex = 30;
            this.btnADD.Text = "Add";
            this.btnADD.UseVisualStyleBackColor = true;
            this.btnADD.Click += new System.EventHandler(this.btnADD_Click);
            // 
            // dgvORDERS
            // 
            this.dgvORDERS.AllowUserToAddRows = false;
            this.dgvORDERS.AllowUserToDeleteRows = false;
            this.dgvORDERS.BackgroundColor = System.Drawing.Color.Tan;
            this.dgvORDERS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvORDERS.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.OrderID,
            this.Ti,
            this.Author,
            this.CategoryID,
            this.subtotal});
            this.dgvORDERS.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvORDERS.Location = new System.Drawing.Point(513, 125);
            this.dgvORDERS.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvORDERS.Name = "dgvORDERS";
            this.dgvORDERS.ReadOnly = true;
            this.dgvORDERS.RowHeadersWidth = 51;
            this.dgvORDERS.RowTemplate.Height = 24;
            this.dgvORDERS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvORDERS.Size = new System.Drawing.Size(464, 230);
            this.dgvORDERS.TabIndex = 21;
            this.dgvORDERS.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvORDERS_CellDoubleClick);
            // 
            // OrderID
            // 
            this.OrderID.DataPropertyName = "order_item_id";
            this.OrderID.HeaderText = "order_item_id";
            this.OrderID.MinimumWidth = 6;
            this.OrderID.Name = "OrderID";
            this.OrderID.ReadOnly = true;
            this.OrderID.Width = 125;
            // 
            // Ti
            // 
            this.Ti.DataPropertyName = "order_id";
            this.Ti.HeaderText = "order_id";
            this.Ti.MinimumWidth = 6;
            this.Ti.Name = "Ti";
            this.Ti.ReadOnly = true;
            this.Ti.Width = 125;
            // 
            // Author
            // 
            this.Author.DataPropertyName = "item_id";
            this.Author.HeaderText = "item_id";
            this.Author.MinimumWidth = 6;
            this.Author.Name = "Author";
            this.Author.ReadOnly = true;
            this.Author.Width = 125;
            // 
            // CategoryID
            // 
            this.CategoryID.DataPropertyName = "quantity";
            this.CategoryID.HeaderText = "quantity";
            this.CategoryID.MinimumWidth = 6;
            this.CategoryID.Name = "CategoryID";
            this.CategoryID.ReadOnly = true;
            this.CategoryID.Width = 125;
            // 
            // subtotal
            // 
            this.subtotal.DataPropertyName = "subtotal";
            this.subtotal.HeaderText = "subtotal";
            this.subtotal.MinimumWidth = 8;
            this.subtotal.Name = "subtotal";
            this.subtotal.ReadOnly = true;
            this.subtotal.Width = 150;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.IndianRed;
            this.panel3.Controls.Add(this.txtSUBTOTAL);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.txtQUANTITY);
            this.panel3.Controls.Add(this.btnADD);
            this.panel3.Controls.Add(this.txtitemid);
            this.panel3.Controls.Add(this.txtORDEREDID);
            this.panel3.Controls.Add(this.txtORDERITEMID);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label2);
            this.panel3.ForeColor = System.Drawing.Color.IndianRed;
            this.panel3.Location = new System.Drawing.Point(50, 93);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(432, 390);
            this.panel3.TabIndex = 20;
            // 
            // txtSUBTOTAL
            // 
            this.txtSUBTOTAL.Location = new System.Drawing.Point(145, 259);
            this.txtSUBTOTAL.Name = "txtSUBTOTAL";
            this.txtSUBTOTAL.Size = new System.Drawing.Size(210, 28);
            this.txtSUBTOTAL.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(19, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 26);
            this.label4.TabIndex = 12;
            this.label4.Text = "subtotal";
            // 
            // txtQUANTITY
            // 
            this.txtQUANTITY.Location = new System.Drawing.Point(145, 209);
            this.txtQUANTITY.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtQUANTITY.Name = "txtQUANTITY";
            this.txtQUANTITY.Size = new System.Drawing.Size(210, 28);
            this.txtQUANTITY.TabIndex = 11;
            // 
            // txtitemid
            // 
            this.txtitemid.Location = new System.Drawing.Point(145, 150);
            this.txtitemid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtitemid.Name = "txtitemid";
            this.txtitemid.Size = new System.Drawing.Size(210, 28);
            this.txtitemid.TabIndex = 10;
            // 
            // txtORDEREDID
            // 
            this.txtORDEREDID.Location = new System.Drawing.Point(145, 91);
            this.txtORDEREDID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtORDEREDID.Name = "txtORDEREDID";
            this.txtORDEREDID.Size = new System.Drawing.Size(210, 28);
            this.txtORDEREDID.TabIndex = 7;
            // 
            // txtORDERITEMID
            // 
            this.txtORDERITEMID.Location = new System.Drawing.Point(152, 34);
            this.txtORDERITEMID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtORDERITEMID.Name = "txtORDERITEMID";
            this.txtORDERITEMID.Size = new System.Drawing.Size(210, 28);
            this.txtORDERITEMID.TabIndex = 6;
            this.txtORDERITEMID.TextChanged += new System.EventHandler(this.txtORDERID_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.Info;
            this.label7.Location = new System.Drawing.Point(24, 207);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 25);
            this.label7.TabIndex = 5;
            this.label7.Text = "quantity";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Info;
            this.label6.Location = new System.Drawing.Point(24, 148);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 25);
            this.label6.TabIndex = 4;
            this.label6.Text = "item_id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Info;
            this.label3.Location = new System.Drawing.Point(14, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "order_id";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Info;
            this.label2.Location = new System.Drawing.Point(3, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "order_item_id";
            // 
            // txtSEARCH
            // 
            this.txtSEARCH.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtSEARCH.Location = new System.Drawing.Point(148, 35);
            this.txtSEARCH.Name = "txtSEARCH";
            this.txtSEARCH.Size = new System.Drawing.Size(334, 28);
            this.txtSEARCH.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(39, 25);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 42);
            this.button1.TabIndex = 0;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // FormManagerOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1641, 638);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FormManagerOrders";
            this.Text = "FormManagerOrders";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvORDERS)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtSEARCH;
        private System.Windows.Forms.Button btnBACK;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtQUANTITY;
        private System.Windows.Forms.TextBox txtitemid;
        private System.Windows.Forms.TextBox txtORDEREDID;
        private System.Windows.Forms.TextBox txtORDERITEMID;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvORDERS;
        private System.Windows.Forms.Button btnSHOW;
        private System.Windows.Forms.Button btnREFRESH;
        private System.Windows.Forms.Button btnADD;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewTextBoxColumn OrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ti;
        private System.Windows.Forms.DataGridViewTextBoxColumn Author;
        private System.Windows.Forms.DataGridViewTextBoxColumn CategoryID;
        private System.Windows.Forms.DataGridViewTextBoxColumn subtotal;
        private System.Windows.Forms.TextBox txtSUBTOTAL;
        private System.Windows.Forms.Button btnPLACEORDER;
    }
}