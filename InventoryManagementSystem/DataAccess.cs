using System.Data;
using Microsoft.Data.SqlClient;

namespace InventoryManagementSystem;

public static class Db
{
    private const string DefaultConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryManagementDb;Integrated Security=True;TrustServerCertificate=True";

    public static string ConnectionString => Environment.GetEnvironmentVariable("INVENTORY_DB_CONNECTION") ?? DefaultConnectionString;

    public static DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(sql, connection);
        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(sql, connection);
        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        connection.Open();
        return command.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(sql, connection);
        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        connection.Open();
        return command.ExecuteScalar();
    }

    public static void WithTransaction(Action<SqlConnection, SqlTransaction> action)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            action(connection, transaction);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}

public static class SqlParam
{
    public static SqlParameter Create(string name, object? value, SqlDbType? type = null, int? size = null)
    {
        var parameter = type.HasValue ? new SqlParameter(name, type.Value) : new SqlParameter(name, value ?? DBNull.Value);
        if (type.HasValue && size.HasValue)
        {
            parameter.Size = size.Value;
        }

        parameter.Value = value ?? DBNull.Value;
        return parameter;
    }
}

public sealed class ProductRepository
{
    public DataTable GetAll() => Db.Query("""
        SELECT p.ProductId, p.ProductCode, p.ProductName, p.Category, p.SupplierId, ISNULL(s.SupplierName, '') AS SupplierName,
               p.UnitPrice, p.QuantityInStock, p.ReorderLevel
        FROM Products p
        LEFT JOIN Suppliers s ON s.SupplierId = p.SupplierId
        ORDER BY p.ProductName;
        """);

    public DataTable GetLookup() => Db.Query("""
        SELECT ProductId,
               CONCAT(ProductName, ' (', ProductCode, ')') AS DisplayName,
               UnitPrice,
               QuantityInStock,
               ReorderLevel
        FROM Products
        ORDER BY ProductName;
        """);

    public DataTable GetLowStock() => Db.Query("""
        SELECT p.ProductId, p.ProductCode, p.ProductName, p.QuantityInStock, p.ReorderLevel,
               ISNULL(s.SupplierName, '') AS SupplierName
        FROM Products p
        LEFT JOIN Suppliers s ON s.SupplierId = p.SupplierId
        WHERE p.QuantityInStock <= p.ReorderLevel
        ORDER BY p.QuantityInStock, p.ProductName;
        """);

    public int Insert(Product product) => Db.Execute("""
        INSERT INTO Products (ProductCode, ProductName, Category, SupplierId, UnitPrice, QuantityInStock, ReorderLevel, CreatedAt, UpdatedAt)
        VALUES (@ProductCode, @ProductName, @Category, @SupplierId, @UnitPrice, @QuantityInStock, @ReorderLevel, SYSDATETIME(), SYSDATETIME());
        """,
        SqlParam.Create("@ProductCode", product.ProductCode, SqlDbType.NVarChar, 50),
        SqlParam.Create("@ProductName", product.ProductName, SqlDbType.NVarChar, 150),
        SqlParam.Create("@Category", product.Category, SqlDbType.NVarChar, 100),
        SqlParam.Create("@SupplierId", product.SupplierId, SqlDbType.Int),
        SqlParam.Create("@UnitPrice", product.UnitPrice, SqlDbType.Decimal),
        SqlParam.Create("@QuantityInStock", product.QuantityInStock, SqlDbType.Int),
        SqlParam.Create("@ReorderLevel", product.ReorderLevel, SqlDbType.Int));

    public int Update(Product product) => Db.Execute("""
        UPDATE Products
        SET ProductCode = @ProductCode,
            ProductName = @ProductName,
            Category = @Category,
            SupplierId = @SupplierId,
            UnitPrice = @UnitPrice,
            QuantityInStock = @QuantityInStock,
            ReorderLevel = @ReorderLevel,
            UpdatedAt = SYSDATETIME()
        WHERE ProductId = @ProductId;
        """,
        SqlParam.Create("@ProductId", product.ProductId, SqlDbType.Int),
        SqlParam.Create("@ProductCode", product.ProductCode, SqlDbType.NVarChar, 50),
        SqlParam.Create("@ProductName", product.ProductName, SqlDbType.NVarChar, 150),
        SqlParam.Create("@Category", product.Category, SqlDbType.NVarChar, 100),
        SqlParam.Create("@SupplierId", product.SupplierId, SqlDbType.Int),
        SqlParam.Create("@UnitPrice", product.UnitPrice, SqlDbType.Decimal),
        SqlParam.Create("@QuantityInStock", product.QuantityInStock, SqlDbType.Int),
        SqlParam.Create("@ReorderLevel", product.ReorderLevel, SqlDbType.Int));

    public int Delete(int productId) => Db.Execute("DELETE FROM Products WHERE ProductId = @ProductId;", SqlParam.Create("@ProductId", productId, SqlDbType.Int));
}

public sealed class SupplierRepository
{
    public DataTable GetAll() => Db.Query("""
        SELECT SupplierId, SupplierName, ContactPerson, Phone, Email, Address
        FROM Suppliers
        ORDER BY SupplierName;
        """);

    public int Insert(Supplier supplier) => Db.Execute("""
        INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address, IsActive, CreatedAt, UpdatedAt)
        VALUES (@SupplierName, @ContactPerson, @Phone, @Email, @Address, 1, SYSDATETIME(), SYSDATETIME());
        """,
        SqlParam.Create("@SupplierName", supplier.SupplierName, SqlDbType.NVarChar, 150),
        SqlParam.Create("@ContactPerson", supplier.ContactPerson, SqlDbType.NVarChar, 150),
        SqlParam.Create("@Phone", supplier.Phone, SqlDbType.NVarChar, 50),
        SqlParam.Create("@Email", supplier.Email, SqlDbType.NVarChar, 150),
        SqlParam.Create("@Address", supplier.Address, SqlDbType.NVarChar, 250));

    public int Update(Supplier supplier) => Db.Execute("""
        UPDATE Suppliers
        SET SupplierName = @SupplierName,
            ContactPerson = @ContactPerson,
            Phone = @Phone,
            Email = @Email,
            Address = @Address,
            UpdatedAt = SYSDATETIME()
        WHERE SupplierId = @SupplierId;
        """,
        SqlParam.Create("@SupplierId", supplier.SupplierId, SqlDbType.Int),
        SqlParam.Create("@SupplierName", supplier.SupplierName, SqlDbType.NVarChar, 150),
        SqlParam.Create("@ContactPerson", supplier.ContactPerson, SqlDbType.NVarChar, 150),
        SqlParam.Create("@Phone", supplier.Phone, SqlDbType.NVarChar, 50),
        SqlParam.Create("@Email", supplier.Email, SqlDbType.NVarChar, 150),
        SqlParam.Create("@Address", supplier.Address, SqlDbType.NVarChar, 250));

    public int Delete(int supplierId) => Db.Execute("DELETE FROM Suppliers WHERE SupplierId = @SupplierId;", SqlParam.Create("@SupplierId", supplierId, SqlDbType.Int));
}

public sealed class StockRepository
{
    public DataTable GetTransactions() => Db.Query("""
        SELECT st.StockTransactionId, st.ProductId, p.ProductName, st.TransactionType, st.Quantity, st.Notes, st.TransactionDate
        FROM StockTransactions st
        INNER JOIN Products p ON p.ProductId = st.ProductId
        ORDER BY st.TransactionDate DESC;
        """);

    public void RecordMovement(int productId, int quantity, string transactionType, string notes)
    {
        Db.WithTransaction((connection, transaction) =>
        {
            var delta = transactionType.Equals("In", StringComparison.OrdinalIgnoreCase) ? quantity : -quantity;
            using var stockCheck = new SqlCommand("SELECT QuantityInStock FROM Products WHERE ProductId = @ProductId;", connection, transaction);
            stockCheck.Parameters.AddWithValue("@ProductId", productId);
            var current = stockCheck.ExecuteScalar();
            if (current is null || current is DBNull)
            {
                throw new InvalidOperationException("The selected product was not found.");
            }

            var updatedQuantity = Convert.ToInt32(current) + delta;
            if (updatedQuantity < 0)
            {
                throw new InvalidOperationException("Stock out cannot reduce the quantity below zero.");
            }

            using var update = new SqlCommand("UPDATE Products SET QuantityInStock = @QuantityInStock, UpdatedAt = SYSDATETIME() WHERE ProductId = @ProductId;", connection, transaction);
            update.Parameters.AddWithValue("@QuantityInStock", updatedQuantity);
            update.Parameters.AddWithValue("@ProductId", productId);
            update.ExecuteNonQuery();

            using var insert = new SqlCommand("""
                INSERT INTO StockTransactions (ProductId, TransactionType, Quantity, Notes, TransactionDate)
                VALUES (@ProductId, @TransactionType, @Quantity, @Notes, SYSDATETIME());
                """, connection, transaction);
            insert.Parameters.AddWithValue("@ProductId", productId);
            insert.Parameters.AddWithValue("@TransactionType", transactionType);
            insert.Parameters.AddWithValue("@Quantity", quantity);
            insert.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);
            insert.ExecuteNonQuery();
        });
    }
}

public sealed class BillingRepository
{
    public DataTable GetProductLookup() => new ProductRepository().GetLookup();

    public int CreateBill(string customerName, IReadOnlyCollection<BillingCartItem> items)
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("Add at least one item before saving the bill.");
        }

        var total = items.Sum(item => item.LineTotal);

        Db.WithTransaction((connection, transaction) =>
        {
            var billNumber = $"BILL-{DateTime.Now:yyyyMMddHHmmss}";
            using var billCommand = new SqlCommand("""
                INSERT INTO Bills (BillNumber, BillDate, CustomerName, TotalAmount)
                VALUES (@BillNumber, SYSDATETIME(), @CustomerName, @TotalAmount);
                SELECT CAST(SCOPE_IDENTITY() AS int);
                """, connection, transaction);
            billCommand.Parameters.AddWithValue("@BillNumber", billNumber);
            billCommand.Parameters.AddWithValue("@CustomerName", string.IsNullOrWhiteSpace(customerName) ? "Walk-in Customer" : customerName);
            billCommand.Parameters.AddWithValue("@TotalAmount", total);
            var billId = Convert.ToInt32(billCommand.ExecuteScalar());

            foreach (var item in items)
            {
                using var stockCheck = new SqlCommand("SELECT QuantityInStock FROM Products WHERE ProductId = @ProductId;", connection, transaction);
                stockCheck.Parameters.AddWithValue("@ProductId", item.ProductId);
                var current = stockCheck.ExecuteScalar();
                if (current is null || current is DBNull)
                {
                    throw new InvalidOperationException($"Product '{item.ProductName}' was not found.");
                }

                var remaining = Convert.ToInt32(current) - item.Quantity;
                if (remaining < 0)
                {
                    throw new InvalidOperationException($"Not enough stock for '{item.ProductName}'.");
                }

                using var updateStock = new SqlCommand("UPDATE Products SET QuantityInStock = @QuantityInStock, UpdatedAt = SYSDATETIME() WHERE ProductId = @ProductId;", connection, transaction);
                updateStock.Parameters.AddWithValue("@QuantityInStock", remaining);
                updateStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                updateStock.ExecuteNonQuery();

                using var insertItem = new SqlCommand("""
                    INSERT INTO BillItems (BillId, ProductId, Quantity, UnitPrice, LineTotal)
                    VALUES (@BillId, @ProductId, @Quantity, @UnitPrice, @LineTotal);
                    """, connection, transaction);
                insertItem.Parameters.AddWithValue("@BillId", billId);
                insertItem.Parameters.AddWithValue("@ProductId", item.ProductId);
                insertItem.Parameters.AddWithValue("@Quantity", item.Quantity);
                insertItem.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                insertItem.Parameters.AddWithValue("@LineTotal", item.LineTotal);
                insertItem.ExecuteNonQuery();
            }
        });

        return 1;
    }
}
