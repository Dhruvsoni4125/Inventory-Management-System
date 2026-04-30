IF DB_ID('InventoryManagementDb') IS NULL
BEGIN
    CREATE DATABASE InventoryManagementDb;
END;
GO

USE InventoryManagementDb;
GO

IF OBJECT_ID('BillItems', 'U') IS NOT NULL DROP TABLE BillItems;
IF OBJECT_ID('Bills', 'U') IS NOT NULL DROP TABLE Bills;
IF OBJECT_ID('StockTransactions', 'U') IS NOT NULL DROP TABLE StockTransactions;
IF OBJECT_ID('Products', 'U') IS NOT NULL DROP TABLE Products;
IF OBJECT_ID('Suppliers', 'U') IS NOT NULL DROP TABLE Suppliers;
GO

CREATE TABLE Suppliers
(
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(150) NOT NULL,
    ContactPerson NVARCHAR(150) NULL,
    Phone NVARCHAR(50) NULL,
    Email NVARCHAR(150) NULL,
    Address NVARCHAR(250) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Suppliers_IsActive DEFAULT(1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Suppliers_CreatedAt DEFAULT(SYSDATETIME()),
    UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Suppliers_UpdatedAt DEFAULT(SYSDATETIME())
);
GO

CREATE TABLE Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductCode NVARCHAR(50) NOT NULL UNIQUE,
    ProductName NVARCHAR(150) NOT NULL,
    Category NVARCHAR(100) NULL,
    SupplierId INT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL CONSTRAINT DF_Products_UnitPrice DEFAULT(0),
    QuantityInStock INT NOT NULL CONSTRAINT DF_Products_QuantityInStock DEFAULT(0),
    ReorderLevel INT NOT NULL CONSTRAINT DF_Products_ReorderLevel DEFAULT(10),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT(SYSDATETIME()),
    UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Products_UpdatedAt DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId) REFERENCES Suppliers(SupplierId)
);
GO

CREATE TABLE StockTransactions
(
    StockTransactionId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    TransactionType NVARCHAR(10) NOT NULL,
    Quantity INT NOT NULL,
    Notes NVARCHAR(250) NULL,
    TransactionDate DATETIME2 NOT NULL CONSTRAINT DF_StockTransactions_TransactionDate DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_StockTransactions_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

CREATE TABLE Bills
(
    BillId INT IDENTITY(1,1) PRIMARY KEY,
    BillNumber NVARCHAR(30) NOT NULL UNIQUE,
    BillDate DATETIME2 NOT NULL CONSTRAINT DF_Bills_BillDate DEFAULT(SYSDATETIME()),
    CustomerName NVARCHAR(150) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL
);
GO

CREATE TABLE BillItems
(
    BillItemId INT IDENTITY(1,1) PRIMARY KEY,
    BillId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    LineTotal DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_BillItems_Bills FOREIGN KEY (BillId) REFERENCES Bills(BillId) ON DELETE CASCADE,
    CONSTRAINT FK_BillItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address)
VALUES
('Contoso Supplies', 'Ava Reed', '555-0100', 'ava@contoso.com', '12 Market Street'),
('Northwind Traders', 'Liam Cole', '555-0142', 'liam@northwind.com', '88 Commerce Ave');

INSERT INTO Products (ProductCode, ProductName, Category, SupplierId, UnitPrice, QuantityInStock, ReorderLevel)
VALUES
('PRD-1001', 'Notebook', 'Stationery', 1, 2.50, 120, 25),
('PRD-1002', 'Gel Pen', 'Stationery', 1, 1.10, 18, 30),
('PRD-2001', 'USB Mouse', 'Accessories', 2, 12.99, 8, 15);
GO
