USE [KubernetesCourseShop];
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Name nvarchar(200) NOT NULL,
        Description nvarchar(500) NOT NULL,
        Price decimal(18, 2) NOT NULL,
        Stock int NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        CreatedAt datetime2 NOT NULL,
        CustomerName nvarchar(120) NOT NULL,
        Total decimal(18, 2) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
        OrderId uniqueidentifier NOT NULL,
        ProductId uniqueidentifier NOT NULL,
        ProductName nvarchar(200) NOT NULL,
        Quantity int NOT NULL,
        UnitPrice decimal(18, 2) NOT NULL,
        Subtotal decimal(18, 2) NOT NULL,
        CONSTRAINT FK_OrderItems_Orders_OrderId FOREIGN KEY (OrderId)
            REFERENCES dbo.Orders (Id) ON DELETE CASCADE
    );
END
GO
