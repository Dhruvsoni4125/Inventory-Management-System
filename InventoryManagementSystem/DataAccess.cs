using System.Data;

namespace InventoryManagementSystem;

public static class InMemoryDatabase
{
    public static List<Product> Products { get; } = new List<Product>();
    public static List<Supplier> Suppliers { get; } = new List<Supplier>();
    public static List<StockTransaction> StockTransactions { get; } = new List<StockTransaction>();
    public static List<BillingRecord> Bills { get; } = new List<BillingRecord>();
    public static List<BillingRecordItem> BillItems { get; } = new List<BillingRecordItem>();

    private static int nextProductId = 1;
    private static int nextSupplierId = 1;
    private static int nextStockTransactionId = 1;
    private static int nextBillId = 1;
    private static int nextBillItemId = 1;

    static InMemoryDatabase()
    {
        Seed();
    }

    private static void Seed()
    {
        Supplier supplier1 = new Supplier();
        supplier1.SupplierId = nextSupplierId++;
        supplier1.SupplierName = "Contoso Supplies";
        supplier1.ContactPerson = "Ava Reed";
        supplier1.Phone = "555-0100";
        supplier1.Email = "ava@contoso.com";
        supplier1.Address = "12 Market Street";
        Suppliers.Add(supplier1);

        Supplier supplier2 = new Supplier();
        supplier2.SupplierId = nextSupplierId++;
        supplier2.SupplierName = "Northwind Traders";
        supplier2.ContactPerson = "Liam Cole";
        supplier2.Phone = "555-0142";
        supplier2.Email = "liam@northwind.com";
        supplier2.Address = "88 Commerce Ave";
        Suppliers.Add(supplier2);

        AddSeedProduct("PRD-1001", "Notebook", "Stationery", supplier1.SupplierId, 2.50m, 120, 25);
        AddSeedProduct("PRD-1002", "Gel Pen", "Stationery", supplier1.SupplierId, 1.10m, 18, 30);
        AddSeedProduct("PRD-2001", "USB Mouse", "Accessories", supplier2.SupplierId, 12.99m, 8, 15);
    }

    private static void AddSeedProduct(string code, string name, string category, int? supplierId, decimal price, int quantity, int reorderLevel)
    {
        Product product = new Product();
        product.ProductId = nextProductId++;
        product.ProductCode = code;
        product.ProductName = name;
        product.Category = category;
        product.SupplierId = supplierId;
        product.UnitPrice = price;
        product.QuantityInStock = quantity;
        product.ReorderLevel = reorderLevel;
        Products.Add(product);
    }

    public static int GetNextProductId()
    {
        int value = nextProductId;
        nextProductId++;
        return value;
    }

    public static int GetNextSupplierId()
    {
        int value = nextSupplierId;
        nextSupplierId++;
        return value;
    }

    public static int GetNextStockTransactionId()
    {
        int value = nextStockTransactionId;
        nextStockTransactionId++;
        return value;
    }

    public static int GetNextBillId()
    {
        int value = nextBillId;
        nextBillId++;
        return value;
    }

    public static int GetNextBillItemId()
    {
        int value = nextBillItemId;
        nextBillItemId++;
        return value;
    }
}

public sealed class BillingRecord
{
    public int BillId { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public DateTime BillDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}

public sealed class BillingRecordItem
{
    public int BillItemId { get; set; }
    public int BillId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public static class TableBuilder
{
    public static DataTable CreateProductsTable()
    {
        DataTable table = new DataTable();
        table.Columns.Add("ProductId", typeof(int));
        table.Columns.Add("ProductCode", typeof(string));
        table.Columns.Add("ProductName", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("SupplierId", typeof(int));
        table.Columns.Add("SupplierName", typeof(string));
        table.Columns.Add("UnitPrice", typeof(decimal));
        table.Columns.Add("QuantityInStock", typeof(int));
        table.Columns.Add("ReorderLevel", typeof(int));
        return table;
    }

    public static DataTable CreateSuppliersTable()
    {
        DataTable table = new DataTable();
        table.Columns.Add("SupplierId", typeof(int));
        table.Columns.Add("SupplierName", typeof(string));
        table.Columns.Add("ContactPerson", typeof(string));
        table.Columns.Add("Phone", typeof(string));
        table.Columns.Add("Email", typeof(string));
        table.Columns.Add("Address", typeof(string));
        return table;
    }

    public static DataTable CreateLookupTable()
    {
        DataTable table = new DataTable();
        table.Columns.Add("ProductId", typeof(int));
        table.Columns.Add("DisplayName", typeof(string));
        table.Columns.Add("UnitPrice", typeof(decimal));
        table.Columns.Add("QuantityInStock", typeof(int));
        table.Columns.Add("ReorderLevel", typeof(int));
        return table;
    }

    public static DataTable CreateStockTransactionsTable()
    {
        DataTable table = new DataTable();
        table.Columns.Add("StockTransactionId", typeof(int));
        table.Columns.Add("ProductId", typeof(int));
        table.Columns.Add("ProductName", typeof(string));
        table.Columns.Add("TransactionType", typeof(string));
        table.Columns.Add("Quantity", typeof(int));
        table.Columns.Add("Notes", typeof(string));
        table.Columns.Add("TransactionDate", typeof(DateTime));
        return table;
    }
}

public sealed class ProductRepository
{
    public DataTable GetAll()
    {
        DataTable table = TableBuilder.CreateProductsTable();

        List<Product> products = InMemoryDatabase.Products.OrderBy(product => product.ProductName).ToList();
        for (int i = 0; i < products.Count; i++)
        {
            Product product = products[i];
            DataRow row = table.NewRow();
            row["ProductId"] = product.ProductId;
            row["ProductCode"] = product.ProductCode;
            row["ProductName"] = product.ProductName;
            row["Category"] = product.Category;
            row["SupplierId"] = product.SupplierId.HasValue ? product.SupplierId.Value : DBNull.Value;
            row["SupplierName"] = GetSupplierName(product.SupplierId);
            row["UnitPrice"] = product.UnitPrice;
            row["QuantityInStock"] = product.QuantityInStock;
            row["ReorderLevel"] = product.ReorderLevel;
            table.Rows.Add(row);
        }

        return table;
    }

    public DataTable GetLookup()
    {
        DataTable table = TableBuilder.CreateLookupTable();

        List<Product> products = InMemoryDatabase.Products.OrderBy(product => product.ProductName).ToList();
        for (int i = 0; i < products.Count; i++)
        {
            Product product = products[i];
            DataRow row = table.NewRow();
            row["ProductId"] = product.ProductId;
            row["DisplayName"] = product.ProductName + " (" + product.ProductCode + ")";
            row["UnitPrice"] = product.UnitPrice;
            row["QuantityInStock"] = product.QuantityInStock;
            row["ReorderLevel"] = product.ReorderLevel;
            table.Rows.Add(row);
        }

        return table;
    }

    public DataTable GetLowStock()
    {
        DataTable table = TableBuilder.CreateProductsTable();

        List<Product> products = InMemoryDatabase.Products
            .Where(product => product.QuantityInStock <= product.ReorderLevel)
            .OrderBy(product => product.QuantityInStock)
            .ThenBy(product => product.ProductName)
            .ToList();

        for (int i = 0; i < products.Count; i++)
        {
            Product product = products[i];
            DataRow row = table.NewRow();
            row["ProductId"] = product.ProductId;
            row["ProductCode"] = product.ProductCode;
            row["ProductName"] = product.ProductName;
            row["Category"] = product.Category;
            row["SupplierId"] = product.SupplierId.HasValue ? product.SupplierId.Value : DBNull.Value;
            row["SupplierName"] = GetSupplierName(product.SupplierId);
            row["UnitPrice"] = product.UnitPrice;
            row["QuantityInStock"] = product.QuantityInStock;
            row["ReorderLevel"] = product.ReorderLevel;
            table.Rows.Add(row);
        }

        return table;
    }

    public int Insert(Product product)
    {
        product.ProductId = InMemoryDatabase.GetNextProductId();
        InMemoryDatabase.Products.Add(product);
        return 1;
    }

    public int Update(Product product)
    {
        Product? existing = InMemoryDatabase.Products.FirstOrDefault(item => item.ProductId == product.ProductId);
        if (existing == null)
        {
            throw new InvalidOperationException("Product not found.");
        }

        existing.ProductCode = product.ProductCode;
        existing.ProductName = product.ProductName;
        existing.Category = product.Category;
        existing.SupplierId = product.SupplierId;
        existing.UnitPrice = product.UnitPrice;
        existing.QuantityInStock = product.QuantityInStock;
        existing.ReorderLevel = product.ReorderLevel;
        return 1;
    }

    public int Delete(int productId)
    {
        Product? existing = InMemoryDatabase.Products.FirstOrDefault(item => item.ProductId == productId);
        if (existing == null)
        {
            throw new InvalidOperationException("Product not found.");
        }

        InMemoryDatabase.Products.Remove(existing);
        return 1;
    }

    private static string GetSupplierName(int? supplierId)
    {
        if (!supplierId.HasValue)
        {
            return string.Empty;
        }

        Supplier? supplier = InMemoryDatabase.Suppliers.FirstOrDefault(item => item.SupplierId == supplierId.Value);
        if (supplier == null)
        {
            return string.Empty;
        }

        return supplier.SupplierName;
    }
}

public sealed class SupplierRepository
{
    public DataTable GetAll()
    {
        DataTable table = TableBuilder.CreateSuppliersTable();
        List<Supplier> suppliers = InMemoryDatabase.Suppliers.OrderBy(supplier => supplier.SupplierName).ToList();

        for (int i = 0; i < suppliers.Count; i++)
        {
            Supplier supplier = suppliers[i];
            DataRow row = table.NewRow();
            row["SupplierId"] = supplier.SupplierId;
            row["SupplierName"] = supplier.SupplierName;
            row["ContactPerson"] = supplier.ContactPerson;
            row["Phone"] = supplier.Phone;
            row["Email"] = supplier.Email;
            row["Address"] = supplier.Address;
            table.Rows.Add(row);
        }

        return table;
    }

    public int Insert(Supplier supplier)
    {
        supplier.SupplierId = InMemoryDatabase.GetNextSupplierId();
        InMemoryDatabase.Suppliers.Add(supplier);
        return 1;
    }

    public int Update(Supplier supplier)
    {
        Supplier? existing = InMemoryDatabase.Suppliers.FirstOrDefault(item => item.SupplierId == supplier.SupplierId);
        if (existing == null)
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        existing.SupplierName = supplier.SupplierName;
        existing.ContactPerson = supplier.ContactPerson;
        existing.Phone = supplier.Phone;
        existing.Email = supplier.Email;
        existing.Address = supplier.Address;
        return 1;
    }

    public int Delete(int supplierId)
    {
        Supplier? existing = InMemoryDatabase.Suppliers.FirstOrDefault(item => item.SupplierId == supplierId);
        if (existing == null)
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        InMemoryDatabase.Suppliers.Remove(existing);
        return 1;
    }
}

public sealed class StockRepository
{
    public DataTable GetTransactions()
    {
        DataTable table = TableBuilder.CreateStockTransactionsTable();
        List<StockTransaction> transactions = InMemoryDatabase.StockTransactions
            .OrderByDescending(transaction => transaction.TransactionDate)
            .ToList();

        for (int i = 0; i < transactions.Count; i++)
        {
            StockTransaction transaction = transactions[i];
            DataRow row = table.NewRow();
            row["StockTransactionId"] = transaction.StockTransactionId;
            row["ProductId"] = transaction.ProductId;
            row["ProductName"] = transaction.ProductName;
            row["TransactionType"] = transaction.TransactionType;
            row["Quantity"] = transaction.Quantity;
            row["Notes"] = transaction.Notes;
            row["TransactionDate"] = transaction.TransactionDate;
            table.Rows.Add(row);
        }

        return table;
    }

    public void RecordMovement(int productId, int quantity, string transactionType, string notes)
    {
        Product? product = InMemoryDatabase.Products.FirstOrDefault(item => item.ProductId == productId);
        if (product == null)
        {
            throw new InvalidOperationException("The selected product was not found.");
        }

        int change = quantity;
        if (!transactionType.Equals("In", StringComparison.OrdinalIgnoreCase))
        {
            change = -quantity;
        }

        int updatedQuantity = product.QuantityInStock + change;
        if (updatedQuantity < 0)
        {
            throw new InvalidOperationException("Stock out cannot reduce the quantity below zero.");
        }

        product.QuantityInStock = updatedQuantity;

        StockTransaction transactionRecord = new StockTransaction();
        transactionRecord.StockTransactionId = InMemoryDatabase.GetNextStockTransactionId();
        transactionRecord.ProductId = productId;
        transactionRecord.ProductName = product.ProductName;
        transactionRecord.TransactionType = transactionType;
        transactionRecord.Quantity = quantity;
        transactionRecord.Notes = notes;
        transactionRecord.TransactionDate = DateTime.Now;
        InMemoryDatabase.StockTransactions.Add(transactionRecord);
    }
}

public sealed class BillingRepository
{
    public DataTable GetProductLookup()
    {
        return new ProductRepository().GetLookup();
    }

    public void CreateBill(string customerName, IReadOnlyCollection<BillingCartItem> items)
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("Add at least one item before saving the bill.");
        }

        decimal total = 0;
        foreach (BillingCartItem item in items)
        {
            total += item.LineTotal;
        }

        BillingRecord bill = new BillingRecord();
        bill.BillId = InMemoryDatabase.GetNextBillId();
        bill.BillNumber = "BILL-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        bill.BillDate = DateTime.Now;
        bill.CustomerName = string.IsNullOrWhiteSpace(customerName) ? "Walk-in Customer" : customerName;
        bill.TotalAmount = total;
        InMemoryDatabase.Bills.Add(bill);

        foreach (BillingCartItem item in items)
        {
            Product? product = InMemoryDatabase.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
            if (product == null)
            {
                throw new InvalidOperationException("Product not found.");
            }

            if (product.QuantityInStock < item.Quantity)
            {
                throw new InvalidOperationException("Not enough stock for " + item.ProductName + ".");
            }

            product.QuantityInStock -= item.Quantity;

            BillingRecordItem billItem = new BillingRecordItem();
            billItem.BillItemId = InMemoryDatabase.GetNextBillItemId();
            billItem.BillId = bill.BillId;
            billItem.ProductId = item.ProductId;
            billItem.Quantity = item.Quantity;
            billItem.UnitPrice = item.UnitPrice;
            billItem.LineTotal = item.LineTotal;
            InMemoryDatabase.BillItems.Add(billItem);
        }
    }
}
