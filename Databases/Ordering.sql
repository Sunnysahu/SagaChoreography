IF DB_ID(N'SagaCommerce_Ordering') IS NULL
BEGIN
    CREATE DATABASE SagaCommerce_Ordering;
END;
GO

USE SagaCommerce_Ordering;
GO

CREATE TABLE dbo.Orders
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_Orders PRIMARY KEY,

    CustomerId UNIQUEIDENTIFIER NOT NULL,

    ProductId UNIQUEIDENTIFIER NOT NULL,

    Quantity INT NOT NULL,

    UnitPrice DECIMAL(18,2) NOT NULL,

    TotalAmount AS (Quantity * UnitPrice) PERSISTED,

    Status NVARCHAR(30) NOT NULL,

    CreatedAt DATETIME2(3) NOT NULL
        CONSTRAINT DF_Orders_CreatedAtUtc
        DEFAULT SYSDATETIME(),

    UpdatedAt DATETIME2(3) NULL,

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT CK_Orders_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_Orders_UnitPrice
        CHECK (UnitPrice > 0),

    CONSTRAINT CK_Orders_Status
        CHECK (Status IN
        (
            'Pending',
            'InventoryReserved',
            'PaymentCompleted',
            'Completed',
            'Rejected',
            'PaymentFailed',
            'ShippingFailed'
        ))
);
GO

CREATE INDEX IX_Orders_CustomerId_CreatedAtUtc
ON dbo.Orders(CustomerId, CreatedAt DESC);
GO

CREATE INDEX IX_Orders_Status_CreatedAtUtc
ON dbo.Orders(Status, CreatedAt);
GO

SELECT * FROM Orders;