using System.ComponentModel;
using System.Data;

namespace InventoryManagementSystem;

public class MainForm : Form
{
    private readonly ProductRepository productRepository = new();
    private readonly SupplierRepository supplierRepository = new();
    private readonly StockRepository stockRepository = new();
    private readonly BillingRepository billingRepository = new();

    private readonly BindingList<BillingCartItem> billingCart = new();

    private readonly DataGridView productGrid = new();
    private readonly DataGridView supplierGrid = new();
    private readonly DataGridView stockGrid = new();
    private readonly DataGridView billingGrid = new();
    private readonly DataGridView lowStockGrid = new();

    private readonly TextBox productCodeTextBox = new();
    private readonly TextBox productNameTextBox = new();
    private readonly TextBox categoryTextBox = new();
    private readonly ComboBox supplierComboBox = new();
    private readonly NumericUpDown unitPriceNumeric = new();
    private readonly NumericUpDown stockQuantityNumeric = new();
    private readonly NumericUpDown reorderLevelNumeric = new();
    private readonly Button saveProductButton = new();
    private readonly Button updateProductButton = new();
    private readonly Button deleteProductButton = new();
    private readonly Button refreshProductButton = new();

    private readonly TextBox supplierNameTextBox = new();
    private readonly TextBox contactPersonTextBox = new();
    private readonly TextBox phoneTextBox = new();
    private readonly TextBox emailTextBox = new();
    private readonly TextBox addressTextBox = new();
    private readonly Button saveSupplierButton = new();
    private readonly Button updateSupplierButton = new();
    private readonly Button deleteSupplierButton = new();
    private readonly Button refreshSupplierButton = new();

    private readonly ComboBox stockProductComboBox = new();
    private readonly ComboBox stockTypeComboBox = new();
    private readonly NumericUpDown stockMovementQuantity = new();
    private readonly TextBox stockNotesTextBox = new();
    private readonly Button applyStockButton = new();
    private readonly Button refreshStockButton = new();

    private readonly TextBox customerTextBox = new();
    private readonly ComboBox billProductComboBox = new();
    private readonly NumericUpDown billQuantityNumeric = new();
    private readonly Button addBillItemButton = new();
    private readonly Button saveBillButton = new();
    private readonly Button clearBillButton = new();
    private readonly Label billTotalLabel = new();

    private int selectedProductId;
    private int selectedSupplierId;

    public MainForm()
    {
        Text = "Inventory Management System";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1200, 760);
        BackColor = Color.FromArgb(245, 247, 250);

        TabControl tabs = new TabControl();
        tabs.Dock = DockStyle.Fill;
        tabs.TabPages.Add(BuildProductsTab());
        tabs.TabPages.Add(BuildSuppliersTab());
        tabs.TabPages.Add(BuildStockTab());
        tabs.TabPages.Add(BuildBillingTab());
        tabs.TabPages.Add(BuildAlertsTab());
        Controls.Add(tabs);

        Load += (_, _) => RefreshAll();
    }

    private TabPage BuildProductsTab()
    {
        TabPage tab = new TabPage("Products");
        tab.Padding = new Padding(12);

        Panel left = BuildPanel("Product Details", 380);
        TableLayoutPanel form = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 8)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

        AddRow(form, "Product Code", productCodeTextBox);
        AddRow(form, "Product Name", productNameTextBox);
        AddRow(form, "Category", categoryTextBox);
        AddRow(form, "Supplier", supplierComboBox);
        AddRow(form, "Unit Price", unitPriceNumeric);
        AddRow(form, "Stock Qty", stockQuantityNumeric);
        AddRow(form, "Reorder Level", reorderLevelNumeric);

        ConfigureNumeric(unitPriceNumeric, 0, 999999, 2, 0m);
        ConfigureNumeric(stockQuantityNumeric, 0, 100000, 0, 0m);
        ConfigureNumeric(reorderLevelNumeric, 0, 100000, 0, 10m);
        ConfigureCombo(supplierComboBox, "Select supplier...");

        saveProductButton.Text = "Add";
        updateProductButton.Text = "Update";
        deleteProductButton.Text = "Delete";
        refreshProductButton.Text = "Refresh";
        saveProductButton.Click += (_, _) => SaveProduct();
        updateProductButton.Click += (_, _) => UpdateProduct();
        deleteProductButton.Click += (_, _) => DeleteProduct();
        refreshProductButton.Click += (_, _) => RefreshAll();

        FlowLayoutPanel buttonBar = BuildButtonRow(saveProductButton, updateProductButton, deleteProductButton, refreshProductButton);
        left.Controls.Add(buttonBar);
        left.Controls.Add(form);

        productGrid.Dock = DockStyle.Fill;
        productGrid.ReadOnly = true;
        productGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        productGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productGrid.MultiSelect = false;
        productGrid.AllowUserToAddRows = false;
        productGrid.RowHeadersVisible = false;
        productGrid.CellClick += (_, _) => LoadSelectedProduct();

        tab.Controls.Add(productGrid);
        tab.Controls.Add(left);
        tab.Controls.SetChildIndex(productGrid, 0);
        return tab;
    }

    private TabPage BuildSuppliersTab()
    {
        TabPage tab = new TabPage("Suppliers");
        tab.Padding = new Padding(12);

        Panel left = BuildPanel("Supplier Details", 380);
        TableLayoutPanel form = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 8)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

        AddRow(form, "Supplier Name", supplierNameTextBox);
        AddRow(form, "Contact Person", contactPersonTextBox);
        AddRow(form, "Phone", phoneTextBox);
        AddRow(form, "Email", emailTextBox);
        AddRow(form, "Address", addressTextBox);

        saveSupplierButton.Text = "Add";
        updateSupplierButton.Text = "Update";
        deleteSupplierButton.Text = "Delete";
        refreshSupplierButton.Text = "Refresh";
        saveSupplierButton.Click += (_, _) => SaveSupplier();
        updateSupplierButton.Click += (_, _) => UpdateSupplier();
        deleteSupplierButton.Click += (_, _) => DeleteSupplier();
        refreshSupplierButton.Click += (_, _) => RefreshAll();

        left.Controls.Add(BuildButtonRow(saveSupplierButton, updateSupplierButton, deleteSupplierButton, refreshSupplierButton));
        left.Controls.Add(form);

        supplierGrid.Dock = DockStyle.Fill;
        supplierGrid.ReadOnly = true;
        supplierGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        supplierGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        supplierGrid.MultiSelect = false;
        supplierGrid.AllowUserToAddRows = false;
        supplierGrid.RowHeadersVisible = false;
        supplierGrid.CellClick += (_, _) => LoadSelectedSupplier();

        tab.Controls.Add(supplierGrid);
        tab.Controls.Add(left);
        tab.Controls.SetChildIndex(supplierGrid, 0);
        return tab;
    }

    private TabPage BuildStockTab()
    {
        TabPage tab = new TabPage("Stock In/Out");
        tab.Padding = new Padding(12);

        Panel left = BuildPanel("Record Movement", 360);
        TableLayoutPanel form = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 8)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

        ConfigureCombo(stockProductComboBox, "Select product...");
        ConfigureCombo(stockTypeComboBox, "Select type...");
        stockTypeComboBox.Items.Add("In");
        stockTypeComboBox.Items.Add("Out");
        ConfigureNumeric(stockMovementQuantity, 1, 100000, 0, 1m);
        stockNotesTextBox.Multiline = true;
        stockNotesTextBox.Height = 70;

        AddRow(form, "Product", stockProductComboBox);
        AddRow(form, "Type", stockTypeComboBox);
        AddRow(form, "Quantity", stockMovementQuantity);
        AddRow(form, "Notes", stockNotesTextBox);

        applyStockButton.Text = "Apply";
        refreshStockButton.Text = "Refresh";
        applyStockButton.Click += (_, _) => ApplyStockMovement();
        refreshStockButton.Click += (_, _) => RefreshAll();
        left.Controls.Add(BuildButtonRow(applyStockButton, refreshStockButton));
        left.Controls.Add(form);

        stockGrid.Dock = DockStyle.Fill;
        stockGrid.ReadOnly = true;
        stockGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        stockGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        stockGrid.AllowUserToAddRows = false;
        stockGrid.RowHeadersVisible = false;

        tab.Controls.Add(stockGrid);
        tab.Controls.Add(left);
        tab.Controls.SetChildIndex(stockGrid, 0);
        return tab;
    }

    private TabPage BuildBillingTab()
    {
        TabPage tab = new TabPage("Billing");
        tab.Padding = new Padding(12);

        Panel left = BuildPanel("Current Bill", 410);
        TableLayoutPanel form = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 8)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

        ConfigureCombo(billProductComboBox, "Select product...");
        ConfigureNumeric(billQuantityNumeric, 1, 100000, 0, 1m);
        AddRow(form, "Customer", customerTextBox);
        AddRow(form, "Product", billProductComboBox);
        AddRow(form, "Quantity", billQuantityNumeric);

        addBillItemButton.Text = "Add Item";
        saveBillButton.Text = "Save Bill";
        clearBillButton.Text = "Clear";
        addBillItemButton.Click += (_, _) => AddBillItem();
        saveBillButton.Click += (_, _) => SaveBill();
        clearBillButton.Click += (_, _) => ClearBill();

        billTotalLabel.Text = "Total: $0.00";
        billTotalLabel.Font = new Font(Font.FontFamily, 11, FontStyle.Bold);
        billTotalLabel.AutoSize = true;

        left.Controls.Add(new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(0, 12, 0, 8),
            Controls = { billTotalLabel, addBillItemButton, saveBillButton, clearBillButton }
        });
        left.Controls.Add(form);

        billingGrid.Dock = DockStyle.Fill;
        billingGrid.ReadOnly = true;
        billingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        billingGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        billingGrid.AllowUserToAddRows = false;
        billingGrid.RowHeadersVisible = false;
        billingGrid.DataSource = billingCart;

        tab.Controls.Add(billingGrid);
        tab.Controls.Add(left);
        tab.Controls.SetChildIndex(billingGrid, 0);
        return tab;
    }

    private TabPage BuildAlertsTab()
    {
        TabPage tab = new TabPage("Low Stock Alerts");
        tab.Padding = new Padding(12);

        Panel top = new Panel();
        top.Dock = DockStyle.Top;
        top.Height = 56;

        Label label = new Label
        {
            Text = "Products at or below the reorder level are shown here.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font(Font.FontFamily, 10, FontStyle.Regular)
        };
        Button refreshButton = new Button();
        refreshButton.Text = "Refresh Alerts";
        refreshButton.Dock = DockStyle.Right;
        refreshButton.Width = 140;
        refreshButton.Click += (_, _) => LoadLowStock();
        top.Controls.Add(label);
        top.Controls.Add(refreshButton);

        lowStockGrid.Dock = DockStyle.Fill;
        lowStockGrid.ReadOnly = true;
        lowStockGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lowStockGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        lowStockGrid.AllowUserToAddRows = false;
        lowStockGrid.RowHeadersVisible = false;

        tab.Controls.Add(lowStockGrid);
        tab.Controls.Add(top);
        return tab;
    }

    private static Panel BuildPanel(string title, int width)
    {
        Panel panel = new Panel();
        panel.Dock = DockStyle.Left;
        panel.Width = width;
        panel.Padding = new Padding(12);
        panel.BackColor = Color.White;
        panel.BorderStyle = BorderStyle.FixedSingle;

        Label header = new Label();
        header.Text = title;
        header.Dock = DockStyle.Top;
        header.Height = 28;
        header.Font = new Font(SystemFonts.DefaultFont.FontFamily, 11, FontStyle.Bold);

        panel.Controls.Add(header);
        return panel;
    }

    private static FlowLayoutPanel BuildButtonRow(params Button[] buttons)
    {
        FlowLayoutPanel panel = new FlowLayoutPanel();
        panel.Dock = DockStyle.Top;
        panel.AutoSize = true;
        panel.Padding = new Padding(0, 12, 0, 4);
        panel.FlowDirection = FlowDirection.LeftToRight;
        panel.WrapContents = false;

        foreach (Button button in buttons)
        {
            button.Width = 90;
            button.Height = 32;
            panel.Controls.Add(button);
        }

        return panel;
    }

    private static void AddRow(TableLayoutPanel table, string labelText, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Label label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 8, 8, 8),
            AutoSize = true
        };

        control.Dock = DockStyle.Fill;
        if (control is NumericUpDown numeric)
        {
            numeric.Margin = new Padding(0, 6, 0, 6);
        }
        else if (control is ComboBox comboBox)
        {
            comboBox.Margin = new Padding(0, 6, 0, 6);
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        else if (control is TextBox textBox)
        {
            textBox.Margin = new Padding(0, 6, 0, 6);
        }

        table.Controls.Add(label);
        table.Controls.Add(control);
    }

    private static void ConfigureCombo(ComboBox comboBox, string placeholder)
    {
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.FormattingEnabled = true;
        comboBox.DisplayMember = "DisplayName";
        comboBox.ValueMember = "ProductId";
        comboBox.Tag = placeholder;
    }

    private static void ConfigureNumeric(NumericUpDown numeric, decimal minimum, decimal maximum, int decimals, decimal value)
    {
        numeric.Minimum = minimum;
        numeric.Maximum = maximum;
        numeric.DecimalPlaces = decimals;
        numeric.Value = value;
    }

    private void RefreshAll()
    {
        LoadSuppliers();
        LoadProducts();
        LoadStock();
        LoadBillingLookup();
        LoadLowStock();
    }

    private void LoadProducts()
    {
        productGrid.DataSource = productRepository.GetAll();
        if (productGrid.Columns.Contains("SupplierId"))
        {
            productGrid.Columns["SupplierId"]!.Visible = false;
        }

        RefreshProductLookupCombos();
    }

    private void LoadSuppliers()
    {
        supplierGrid.DataSource = supplierRepository.GetAll();
        RefreshSupplierLookupCombos();
    }

    private void LoadStock()
    {
        stockGrid.DataSource = stockRepository.GetTransactions();
    }

    private void LoadLowStock()
    {
        lowStockGrid.DataSource = productRepository.GetLowStock();
    }

    private void LoadBillingLookup()
    {
        DataTable lookup = billingRepository.GetProductLookup();
        billProductComboBox.DataSource = lookup.Copy();
        stockProductComboBox.DataSource = lookup.Copy();
    }

    private void RefreshProductLookupCombos()
    {
        DataTable lookup = productRepository.GetLookup();
        DataTable billingLookup = lookup.Copy();
        billProductComboBox.DisplayMember = "DisplayName";
        billProductComboBox.ValueMember = "ProductId";
        billProductComboBox.DataSource = billingLookup;

        stockProductComboBox.DisplayMember = "DisplayName";
        stockProductComboBox.ValueMember = "ProductId";
        stockProductComboBox.DataSource = lookup.Copy();
    }

    private void RefreshSupplierLookupCombos()
    {
        DataTable suppliers = supplierRepository.GetAll();
        supplierComboBox.DisplayMember = "SupplierName";
        supplierComboBox.ValueMember = "SupplierId";
        supplierComboBox.DataSource = suppliers.Copy();
    }

    private void LoadSelectedProduct()
    {
        DataRowView? row = productGrid.CurrentRow?.DataBoundItem as DataRowView;
        if (row == null)
        {
            return;
        }

        selectedProductId = Convert.ToInt32(row["ProductId"]);
        productCodeTextBox.Text = row["ProductCode"].ToString() ?? string.Empty;
        productNameTextBox.Text = row["ProductName"].ToString() ?? string.Empty;
        categoryTextBox.Text = row["Category"].ToString() ?? string.Empty;
        unitPriceNumeric.Value = Convert.ToDecimal(row["UnitPrice"]);
        stockQuantityNumeric.Value = Convert.ToDecimal(row["QuantityInStock"]);
        reorderLevelNumeric.Value = Convert.ToDecimal(row["ReorderLevel"]);
        if (row["SupplierId"] != DBNull.Value)
        {
            supplierComboBox.SelectedValue = Convert.ToInt32(row["SupplierId"]);
        }
    }

    private void LoadSelectedSupplier()
    {
        DataRowView? row = supplierGrid.CurrentRow?.DataBoundItem as DataRowView;
        if (row == null)
        {
            return;
        }

        selectedSupplierId = Convert.ToInt32(row["SupplierId"]);
        supplierNameTextBox.Text = row["SupplierName"].ToString() ?? string.Empty;
        contactPersonTextBox.Text = row["ContactPerson"].ToString() ?? string.Empty;
        phoneTextBox.Text = row["Phone"].ToString() ?? string.Empty;
        emailTextBox.Text = row["Email"].ToString() ?? string.Empty;
        addressTextBox.Text = row["Address"].ToString() ?? string.Empty;
    }

    private void SaveProduct()
    {
        try
        {
            productRepository.Insert(ReadProduct());
            ClearProductForm();
            RefreshAll();
            MessageBox.Show("Product added successfully.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateProduct()
    {
        if (selectedProductId == 0)
        {
            MessageBox.Show("Select a product first.");
            return;
        }

        try
        {
            Product product = ReadProduct();
            product.ProductId = selectedProductId;
            productRepository.Update(product);
            RefreshAll();
            MessageBox.Show("Product updated successfully.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteProduct()
    {
        if (selectedProductId == 0)
        {
            MessageBox.Show("Select a product first.");
            return;
        }

        if (MessageBox.Show("Delete the selected product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            productRepository.Delete(selectedProductId);
            selectedProductId = 0;
            ClearProductForm();
            RefreshAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveSupplier()
    {
        try
        {
            supplierRepository.Insert(ReadSupplier());
            ClearSupplierForm();
            RefreshAll();
            MessageBox.Show("Supplier added successfully.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateSupplier()
    {
        if (selectedSupplierId == 0)
        {
            MessageBox.Show("Select a supplier first.");
            return;
        }

        try
        {
            Supplier supplier = ReadSupplier();
            supplier.SupplierId = selectedSupplierId;
            supplierRepository.Update(supplier);
            RefreshAll();
            MessageBox.Show("Supplier updated successfully.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteSupplier()
    {
        if (selectedSupplierId == 0)
        {
            MessageBox.Show("Select a supplier first.");
            return;
        }

        if (MessageBox.Show("Delete the selected supplier?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            supplierRepository.Delete(selectedSupplierId);
            selectedSupplierId = 0;
            ClearSupplierForm();
            RefreshAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyStockMovement()
    {
        object? selectedProduct = stockProductComboBox.SelectedValue;
        if (selectedProduct == null)
        {
            MessageBox.Show("Select a product first.");
            return;
        }

        int productId = Convert.ToInt32(selectedProduct);

        object? selectedType = stockTypeComboBox.SelectedItem;
        if (selectedType == null)
        {
            MessageBox.Show("Select a stock movement type.");
            return;
        }

        string type = selectedType.ToString() ?? string.Empty;

        try
        {
            stockRepository.RecordMovement(productId, (int)stockMovementQuantity.Value, type, stockNotesTextBox.Text);
            stockMovementQuantity.Value = 1;
            stockNotesTextBox.Clear();
            RefreshAll();
            MessageBox.Show("Stock movement recorded.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddBillItem()
    {
        object? selectedProduct = billProductComboBox.SelectedValue;
        if (selectedProduct == null)
        {
            MessageBox.Show("Select a product first.");
            return;
        }

        int productId = Convert.ToInt32(selectedProduct);

        DataRowView? productRow = billProductComboBox.SelectedItem as DataRowView;
        if (productRow == null)
        {
            MessageBox.Show("Unable to read the selected product.");
            return;
        }

        string productName = productRow["DisplayName"].ToString() ?? string.Empty;
        decimal unitPrice = Convert.ToDecimal(productRow["UnitPrice"]);
        int quantity = (int)billQuantityNumeric.Value;

        BillingCartItem? existing = null;
        foreach (BillingCartItem item in billingCart)
        {
            if (item.ProductId == productId)
            {
                existing = item;
                break;
            }
        }

        if (existing == null)
        {
            billingCart.Add(new BillingCartItem
            {
                ProductId = productId,
                ProductName = productName,
                UnitPrice = unitPrice,
                Quantity = quantity
            });
        }
        else
        {
            existing.Quantity += quantity;
            billingGrid.Refresh();
        }

        decimal total = 0;
        foreach (BillingCartItem item in billingCart)
        {
            total += item.LineTotal;
        }

        billTotalLabel.Text = "Total: " + total.ToString("C2");
    }

    private void SaveBill()
    {
        try
        {
            billingRepository.CreateBill(customerTextBox.Text, billingCart.ToList());
            MessageBox.Show("Bill saved successfully.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearBill();
            RefreshAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearBill()
    {
        billingCart.Clear();
        customerTextBox.Clear();
        billQuantityNumeric.Value = 1;
        billingGrid.Refresh();
        billTotalLabel.Text = "Total: $0.00";
    }

    private Product ReadProduct()
    {
        Product product = new Product();
        product.ProductCode = productCodeTextBox.Text.Trim();
        product.ProductName = productNameTextBox.Text.Trim();
        product.Category = categoryTextBox.Text.Trim();

        if (supplierComboBox.SelectedValue != null)
        {
            product.SupplierId = Convert.ToInt32(supplierComboBox.SelectedValue);
        }
        else
        {
            product.SupplierId = null;
        }

        product.UnitPrice = unitPriceNumeric.Value;
        product.QuantityInStock = (int)stockQuantityNumeric.Value;
        product.ReorderLevel = (int)reorderLevelNumeric.Value;
        return product;
    }

    private Supplier ReadSupplier()
    {
        Supplier supplier = new Supplier();
        supplier.SupplierName = supplierNameTextBox.Text.Trim();
        supplier.ContactPerson = contactPersonTextBox.Text.Trim();
        supplier.Phone = phoneTextBox.Text.Trim();
        supplier.Email = emailTextBox.Text.Trim();
        supplier.Address = addressTextBox.Text.Trim();
        return supplier;
    }

    private void ClearProductForm()
    {
        selectedProductId = 0;
        productCodeTextBox.Clear();
        productNameTextBox.Clear();
        categoryTextBox.Clear();
        supplierComboBox.SelectedIndex = -1;
        unitPriceNumeric.Value = 0;
        stockQuantityNumeric.Value = 0;
        reorderLevelNumeric.Value = 10;
    }

    private void ClearSupplierForm()
    {
        selectedSupplierId = 0;
        supplierNameTextBox.Clear();
        contactPersonTextBox.Clear();
        phoneTextBox.Clear();
        emailTextBox.Clear();
        addressTextBox.Clear();
    }
}
