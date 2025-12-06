using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp3;
using System.Windows.Forms;
using System.Xml.Linq;

namespace InventoryApp
{
    public partial class Form1 : Form
    {
        // In-memory product catalog
        private readonly List<Product> _catalog = new List<Product>();

        public Form1()
        {
            InitializeComponent();

            // Initialize events
            btnAddProduct.Click += BtnAddProduct_Click;
            btnUpdateStock.Click += BtnUpdateStock_Click;
            btnRemoveSelected.Click += BtnRemoveSelected_Click;
            btnClearAll.Click += BtnClearAll_Click;
            btnApplyFilter.Click += BtnApplyFilter_Click;
            btnResetFilter.Click += BtnResetFilter_Click;
            dgInventory.SelectionChanged += DgInventory_SelectionChanged;

            // Enable buttons based on input changes
            txtSKU.TextChanged += InputFields_Changed;
            txtName.TextChanged += InputFields_Changed;
            cmbCategory.SelectedIndexChanged += InputFields_Changed;
            nudQuantity.ValueChanged += InputFields_Changed;

            UpdateButtons();
        }

        // ---------------------------
        // Product class
        // ---------------------------


        // ---------------------------
        // Button Click Events
        // ---------------------------
        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            string sku = txtSKU.Text.Trim();
            string name = txtName.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString();
            int qty = (int)nudQuantity.Value;

            if (string.IsNullOrEmpty(sku) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category))
            {
                lblStatus.Text = "Please fill all product fields.";
                return;
            }

            if (_catalog.Any(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase)))
            {
                lblStatus.Text = $"SKU {sku} already exists.";
                return;
            }

            // Add product
            _catalog.Add(new Product
            {
                SKU = sku,
                Name = name,
                Category = category,
                Quantity = qty
            });

            lblStatus.Text = $"Product {sku} added.";
            ClearInputFields();
            RenderInventory();
        }

        private void BtnUpdateStock_Click(object sender, EventArgs e)
        {
            string sku = txtSKU.Text.Trim();
            if (string.IsNullOrEmpty(sku))
            {
                lblStatus.Text = "Enter SKU to update.";
                return;
            }

            var product = _catalog.FirstOrDefault(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                lblStatus.Text = $"SKU {sku} not found.";
                return;
            }

            product.Quantity = (int)nudQuantity.Value;
            lblStatus.Text = $"Product {sku} quantity updated.";
            RenderInventory();
        }

        private void BtnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0)
            {
                lblStatus.Text = "No item selected.";
                return;
            }

            if (chkConfirmDelete.Checked)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete selected item(s)?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;
            }

            foreach (DataGridViewRow row in dgInventory.SelectedRows)
            {
                string sku = row.Cells["SKU"].Value.ToString();
                var product = _catalog.FirstOrDefault(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));
                if (product != null) _catalog.Remove(product);
            }

            lblStatus.Text = "Selected product(s) removed.";
            RenderInventory();
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            if (_catalog.Count == 0) return;

            DialogResult result = MessageBox.Show("Are you sure you want to clear all products?", "Confirm Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            _catalog.Clear();
            lblStatus.Text = "All products cleared.";
            RenderInventory();
        }

        private void BtnApplyFilter_Click(object sender, EventArgs e)
        {
            RenderInventory(txtSearch.Text.Trim(), cmbFilterCategory.SelectedItem?.ToString());
        }

        private void BtnResetFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            cmbFilterCategory.SelectedIndex = 0;
            RenderInventory();
        }

        // ---------------------------
        // DataGridView Selection
        // ---------------------------
        private void DgInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count > 0)
            {
                var row = dgInventory.SelectedRows[0];
                lblStatus.Text = $"{row.Cells["SKU"].Value} | {row.Cells["Name"].Value} | {row.Cells["Category"].Value} | Qty: {row.Cells["Quantity"].Value}";
            }
        }

        // ---------------------------
        // Input Change Events
        // ---------------------------
        private void InputFields_Changed(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool inputsValid = !string.IsNullOrEmpty(txtSKU.Text.Trim())
                               && !string.IsNullOrEmpty(txtName.Text.Trim())
                               && cmbCategory.SelectedIndex >= 0;

            btnAddProduct.Enabled = inputsValid;
            btnUpdateStock.Enabled = !string.IsNullOrEmpty(txtSKU.Text.Trim());
        }

        // ---------------------------
        // Helper Methods
        // ---------------------------
        private void ClearInputFields()
        {
            txtSKU.Text = "";
            txtName.Text = "";
            cmbCategory.SelectedIndex = -1;
            nudQuantity.Value = 0;
        }

        private void RenderInventory(string search = "", string categoryFilter = "All")
        {
            dgInventory.Rows.Clear();

            var filtered = _catalog.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(p => p.SKU.Contains(search, StringComparison.OrdinalIgnoreCase)
                                           || p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
            {
                filtered = filtered.Where(p => p.Category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var p in filtered)
            {
                dgInventory.Rows.Add(p.SKU, p.Name, p.Category, p.Quantity);
            }

            lblTotalQty.Text = $"Total Quantity: {filtered.Sum(p => p.Quantity)}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
