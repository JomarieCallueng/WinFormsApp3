namespace InventoryApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Controls
        private System.Windows.Forms.TextBox txtSKU;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnUpdateStock;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.CheckBox chkConfirmDelete;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.DataGridView dgInventory;
        private System.Windows.Forms.Label lblTotalQty;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtSKU = new TextBox();
            txtName = new TextBox();
            txtSearch = new TextBox();
            lblTotalQty = new Label();
            lblStatus = new Label();
            lblSKU = new Label();
            lblName = new Label();
            lblCategory = new Label();
            lblQty = new Label();
            lblFilterCategory = new Label();
            lblSearch = new Label();
            cmbCategory = new ComboBox();
            cmbFilterCategory = new ComboBox();
            nudQuantity = new NumericUpDown();
            btnAddProduct = new Button();
            btnUpdateStock = new Button();
            btnRemoveSelected = new Button();
            btnClearAll = new Button();
            btnApplyFilter = new Button();
            btnResetFilter = new Button();
            chkConfirmDelete = new CheckBox();
            dgInventory = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgInventory).BeginInit();
            SuspendLayout();
            // 
            // txtSKU
            // 
            txtSKU.Location = new Point(115, 10);
            txtSKU.Name = "txtSKU";
            txtSKU.Size = new Size(360, 23);
            txtSKU.TabIndex = 6;
            // 
            // txtName
            // 
            txtName.Location = new Point(115, 40);
            txtName.Name = "txtName";
            txtName.Size = new Size(360, 23);
            txtName.TabIndex = 7;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(115, 208);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(360, 23);
            txtSearch.TabIndex = 8;
            // 
            // lblTotalQty
            // 
            lblTotalQty.AutoSize = true;
            lblTotalQty.Location = new Point(500, 412);
            lblTotalQty.Name = "lblTotalQty";
            lblTotalQty.Size = new Size(93, 15);
            lblTotalQty.TabIndex = 20;
            lblTotalQty.Text = "Total Quantity: 0";
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.DarkSlateGray;
            lblStatus.Location = new Point(500, 436);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(340, 48);
            lblStatus.TabIndex = 21;
            lblStatus.Text = "Ready";
            // 
            // lblSKU
            // 
            lblSKU.AutoSize = true;
            lblSKU.Location = new Point(12, 12);
            lblSKU.Name = "lblSKU";
            lblSKU.Size = new Size(31, 15);
            lblSKU.TabIndex = 0;
            lblSKU.Text = "SKU:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 42);
            lblName.Name = "lblName";
            lblName.Size = new Size(42, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Name:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(12, 72);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(58, 15);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category:";
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Location = new Point(330, 72);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(29, 15);
            lblQty.TabIndex = 3;
            lblQty.Text = "Qty:";
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Location = new Point(12, 180);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(58, 15);
            lblFilterCategory.TabIndex = 4;
            lblFilterCategory.Text = "Category:";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 210);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 5;
            lblSearch.Text = "Search:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbCategory.Location = new Point(115, 70);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(200, 23);
            cmbCategory.TabIndex = 9;
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Items.AddRange(new object[] { "All", "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbFilterCategory.Location = new Point(115, 178);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(200, 23);
            cmbFilterCategory.TabIndex = 10;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(375, 70);
            nudQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(120, 23);
            nudQuantity.TabIndex = 11;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(115, 100);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(140, 30);
            btnAddProduct.TabIndex = 12;
            btnAddProduct.Text = "Add Product";
            // 
            // btnUpdateStock
            // 
            btnUpdateStock.Location = new Point(265, 100);
            btnUpdateStock.Name = "btnUpdateStock";
            btnUpdateStock.Size = new Size(140, 30);
            btnUpdateStock.TabIndex = 13;
            btnUpdateStock.Text = "Update Stock";
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(12, 140);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(150, 30);
            btnRemoveSelected.TabIndex = 14;
            btnRemoveSelected.Text = "Remove Selected";
            // 
            // btnClearAll
            // 
            btnClearAll.Location = new Point(172, 140);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Size = new Size(120, 30);
            btnClearAll.TabIndex = 15;
            btnClearAll.Text = "Clear All";
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(115, 238);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(120, 26);
            btnApplyFilter.TabIndex = 16;
            btnApplyFilter.Text = "Apply Filter";
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(245, 238);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(120, 26);
            btnResetFilter.TabIndex = 17;
            btnResetFilter.Text = "Reset Filter";
            // 
            // chkConfirmDelete
            // 
            chkConfirmDelete.AutoSize = true;
            chkConfirmDelete.Location = new Point(310, 145);
            chkConfirmDelete.Name = "chkConfirmDelete";
            chkConfirmDelete.Size = new Size(153, 19);
            chkConfirmDelete.TabIndex = 18;
            chkConfirmDelete.Text = "Confirm before deletion";
            // 
            // dgInventory
            // 
            dgInventory.AllowUserToAddRows = false;
            dgInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgInventory.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgInventory.Location = new Point(500, 12);
            dgInventory.Name = "dgInventory";
            dgInventory.ReadOnly = true;
            dgInventory.RowHeadersVisible = false;
            dgInventory.RowTemplate.Height = 28;
            dgInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgInventory.Size = new Size(340, 392);
            dgInventory.TabIndex = 19;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "SKU";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Name";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Category";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Quantity";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // Form1
            // 
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(860, 520);
            Controls.Add(lblSKU);
            Controls.Add(lblName);
            Controls.Add(lblCategory);
            Controls.Add(lblQty);
            Controls.Add(lblFilterCategory);
            Controls.Add(lblSearch);
            Controls.Add(txtSKU);
            Controls.Add(txtName);
            Controls.Add(txtSearch);
            Controls.Add(cmbCategory);
            Controls.Add(cmbFilterCategory);
            Controls.Add(nudQuantity);
            Controls.Add(btnAddProduct);
            Controls.Add(btnUpdateStock);
            Controls.Add(btnRemoveSelected);
            Controls.Add(btnClearAll);
            Controls.Add(btnApplyFilter);
            Controls.Add(btnResetFilter);
            Controls.Add(chkConfirmDelete);
            Controls.Add(dgInventory);
            Controls.Add(lblTotalQty);
            Controls.Add(lblStatus);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory Manager";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgInventory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblSKU;
        private Label lblName;
        private Label lblCategory;
        private Label lblQty;
        private Label lblFilterCategory;
        private Label lblSearch;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
