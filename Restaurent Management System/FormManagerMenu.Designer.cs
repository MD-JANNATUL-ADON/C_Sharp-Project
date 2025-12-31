namespace Restaurent_Management_Systam
{
    partial class FormManagerMenu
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
            this.txtSEARCH = new System.Windows.Forms.TextBox();
            this.dgvMENU = new System.Windows.Forms.DataGridView();
            this.ItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Item = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtITEMNAME = new System.Windows.Forms.TextBox();
            this.btnSHOW = new System.Windows.Forms.Button();
            this.cmbCATEGORY = new System.Windows.Forms.ComboBox();
            this.btnREFRESH = new System.Windows.Forms.Button();
            this.btnDELETE = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnUPDATE = new System.Windows.Forms.Button();
            this.txtPRICE = new System.Windows.Forms.TextBox();
            this.btnADD = new System.Windows.Forms.Button();
            this.txtITEMID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMENU)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.IndianRed;
            this.panel1.Controls.Add(this.btnBACK);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1562, 100);
            this.panel1.TabIndex = 3;
            // 
            // btnBACK
            // 
            this.btnBACK.BackColor = System.Drawing.Color.Firebrick;
            this.btnBACK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBACK.Location = new System.Drawing.Point(1416, 8);
            this.btnBACK.Name = "btnBACK";
            this.btnBACK.Size = new System.Drawing.Size(131, 42);
            this.btnBACK.TabIndex = 25;
            this.btnBACK.Text = "Back";
            this.btnBACK.UseVisualStyleBackColor = false;
            this.btnBACK.Click += new System.EventHandler(this.btnBACK_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(721, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "Menu";
            // 
            // txtSEARCH
            // 
            this.txtSEARCH.Location = new System.Drawing.Point(99, 129);
            this.txtSEARCH.Name = "txtSEARCH";
            this.txtSEARCH.Size = new System.Drawing.Size(519, 26);
            this.txtSEARCH.TabIndex = 5;
            this.txtSEARCH.TextChanged += new System.EventHandler(this.txtSEARCH_TextChanged);
            // 
            // dgvMENU
            // 
            this.dgvMENU.AllowUserToAddRows = false;
            this.dgvMENU.AllowUserToDeleteRows = false;
            this.dgvMENU.BackgroundColor = System.Drawing.Color.Tan;
            this.dgvMENU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMENU.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ItemID,
            this.Item,
            this.Category,
            this.Price});
            this.dgvMENU.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvMENU.Location = new System.Drawing.Point(12, 165);
            this.dgvMENU.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvMENU.Name = "dgvMENU";
            this.dgvMENU.ReadOnly = true;
            this.dgvMENU.RowHeadersWidth = 51;
            this.dgvMENU.RowTemplate.Height = 24;
            this.dgvMENU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMENU.Size = new System.Drawing.Size(736, 438);
            this.dgvMENU.TabIndex = 19;
            this.dgvMENU.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMENU_CellDoubleClick);
            // 
            // ItemID
            // 
            this.ItemID.DataPropertyName = "item_id";
            this.ItemID.HeaderText = "Item ID";
            this.ItemID.MinimumWidth = 6;
            this.ItemID.Name = "ItemID";
            this.ItemID.ReadOnly = true;
            this.ItemID.Width = 125;
            // 
            // Item
            // 
            this.Item.DataPropertyName = "item_name";
            this.Item.HeaderText = "Item Name";
            this.Item.MinimumWidth = 6;
            this.Item.Name = "Item";
            this.Item.ReadOnly = true;
            this.Item.Width = 125;
            // 
            // Category
            // 
            this.Category.DataPropertyName = "category";
            this.Category.HeaderText = "Category";
            this.Category.MinimumWidth = 6;
            this.Category.Name = "Category";
            this.Category.ReadOnly = true;
            this.Category.Width = 125;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "price";
            this.Price.HeaderText = "Price";
            this.Price.MinimumWidth = 6;
            this.Price.Name = "Price";
            this.Price.ReadOnly = true;
            this.Price.Width = 125;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.IndianRed;
            this.panel3.Controls.Add(this.txtITEMNAME);
            this.panel3.Controls.Add(this.btnSHOW);
            this.panel3.Controls.Add(this.cmbCATEGORY);
            this.panel3.Controls.Add(this.btnREFRESH);
            this.panel3.Controls.Add(this.btnDELETE);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.btnUPDATE);
            this.panel3.Controls.Add(this.txtPRICE);
            this.panel3.Controls.Add(this.btnADD);
            this.panel3.Controls.Add(this.txtITEMID);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label2);
            this.panel3.ForeColor = System.Drawing.Color.IndianRed;
            this.panel3.Location = new System.Drawing.Point(754, 165);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(573, 451);
            this.panel3.TabIndex = 23;
            // 
            // txtITEMNAME
            // 
            this.txtITEMNAME.Location = new System.Drawing.Point(145, 91);
            this.txtITEMNAME.Name = "txtITEMNAME";
            this.txtITEMNAME.Size = new System.Drawing.Size(210, 26);
            this.txtITEMNAME.TabIndex = 14;
            // 
            // btnSHOW
            // 
            this.btnSHOW.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSHOW.Location = new System.Drawing.Point(299, 330);
            this.btnSHOW.Name = "btnSHOW";
            this.btnSHOW.Size = new System.Drawing.Size(96, 38);
            this.btnSHOW.TabIndex = 39;
            this.btnSHOW.Text = "Show";
            this.btnSHOW.UseVisualStyleBackColor = true;
            this.btnSHOW.Click += new System.EventHandler(this.btnSHOW_Click);
            // 
            // cmbCATEGORY
            // 
            this.cmbCATEGORY.FormattingEnabled = true;
            this.cmbCATEGORY.Items.AddRange(new object[] {
            "Coffee",
            "Pizza",
            "Salad",
            "Beverage"});
            this.cmbCATEGORY.Location = new System.Drawing.Point(145, 151);
            this.cmbCATEGORY.Name = "cmbCATEGORY";
            this.cmbCATEGORY.Size = new System.Drawing.Size(210, 28);
            this.cmbCATEGORY.TabIndex = 13;
            // 
            // btnREFRESH
            // 
            this.btnREFRESH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnREFRESH.Location = new System.Drawing.Point(158, 330);
            this.btnREFRESH.Name = "btnREFRESH";
            this.btnREFRESH.Size = new System.Drawing.Size(99, 38);
            this.btnREFRESH.TabIndex = 38;
            this.btnREFRESH.Text = "Refresh";
            this.btnREFRESH.UseVisualStyleBackColor = true;
            this.btnREFRESH.Click += new System.EventHandler(this.btnREFRESH_Click);
            // 
            // btnDELETE
            // 
            this.btnDELETE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDELETE.Location = new System.Drawing.Point(299, 389);
            this.btnDELETE.Name = "btnDELETE";
            this.btnDELETE.Size = new System.Drawing.Size(96, 39);
            this.btnDELETE.TabIndex = 37;
            this.btnDELETE.Text = "Delete";
            this.btnDELETE.UseVisualStyleBackColor = true;
            this.btnDELETE.Click += new System.EventHandler(this.btnDELETE_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Info;
            this.label4.Location = new System.Drawing.Point(14, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 25);
            this.label4.TabIndex = 11;
            this.label4.Text = "Category";
            // 
            // btnUPDATE
            // 
            this.btnUPDATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUPDATE.Location = new System.Drawing.Point(158, 389);
            this.btnUPDATE.Name = "btnUPDATE";
            this.btnUPDATE.Size = new System.Drawing.Size(99, 38);
            this.btnUPDATE.TabIndex = 36;
            this.btnUPDATE.Text = "Update";
            this.btnUPDATE.UseVisualStyleBackColor = true;
            this.btnUPDATE.Click += new System.EventHandler(this.btnUPDATE_Click);
            // 
            // txtPRICE
            // 
            this.txtPRICE.Location = new System.Drawing.Point(145, 208);
            this.txtPRICE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPRICE.Name = "txtPRICE";
            this.txtPRICE.Size = new System.Drawing.Size(210, 26);
            this.txtPRICE.TabIndex = 10;
            // 
            // btnADD
            // 
            this.btnADD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnADD.Location = new System.Drawing.Point(19, 388);
            this.btnADD.Name = "btnADD";
            this.btnADD.Size = new System.Drawing.Size(110, 39);
            this.btnADD.TabIndex = 35;
            this.btnADD.Text = "Add";
            this.btnADD.UseVisualStyleBackColor = true;
            this.btnADD.Click += new System.EventHandler(this.btnADD_Click);
            // 
            // txtITEMID
            // 
            this.txtITEMID.Location = new System.Drawing.Point(145, 32);
            this.txtITEMID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtITEMID.Name = "txtITEMID";
            this.txtITEMID.Size = new System.Drawing.Size(210, 26);
            this.txtITEMID.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Info;
            this.label6.Location = new System.Drawing.Point(14, 209);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 25);
            this.label6.TabIndex = 4;
            this.label6.Text = "Price";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Info;
            this.label3.Location = new System.Drawing.Point(14, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Item Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Info;
            this.label2.Location = new System.Drawing.Point(14, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Item ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 129);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 25);
            this.label5.TabIndex = 40;
            this.label5.Text = "Search";
            // 
            // FormManagerMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1571, 629);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.dgvMENU);
            this.Controls.Add(this.txtSEARCH);
            this.Controls.Add(this.panel1);
            this.Name = "FormManagerMenu";
            this.Text = "FormManagerMenu";
            this.Load += new System.EventHandler(this.FormManagerMenu_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMENU)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSEARCH;
        private System.Windows.Forms.DataGridView dgvMENU;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.Button btnBACK;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtPRICE;
        private System.Windows.Forms.TextBox txtITEMID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSHOW;
        private System.Windows.Forms.Button btnREFRESH;
        private System.Windows.Forms.Button btnDELETE;
        private System.Windows.Forms.Button btnUPDATE;
        private System.Windows.Forms.Button btnADD;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbCATEGORY;
        private System.Windows.Forms.TextBox txtITEMNAME;
        private System.Windows.Forms.Label label5;
    }
}