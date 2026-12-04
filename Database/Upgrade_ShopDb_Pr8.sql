/*
    Выполнить один раз в SQL Server Management Studio на базе ShopDb_Pr8.
    EnsureCreated() не обновляет уже существующую базу, поэтому добавление
    Stock и OrderOperations выполняется отдельным скриптом.
*/
IF COL_LENGTH('dbo.Products', 'Stock') IS NULL
BEGIN
    ALTER TABLE dbo.Products ADD Stock int NOT NULL
        CONSTRAINT DF_Products_Stock DEFAULT (20) WITH VALUES;
END;
GO

IF OBJECT_ID('dbo.OrderOperations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderOperations
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderOperations PRIMARY KEY,
        OrderId int NOT NULL,
        UserId int NOT NULL,
        CreatedAt datetime2 NOT NULL,
        ClosedAt datetime2 NULL,
        IsActive bit NOT NULL CONSTRAINT DF_OrderOperations_IsActive DEFAULT (1),
        CONSTRAINT FK_OrderOperations_Orders_OrderId
            FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id) ON DELETE CASCADE,
        CONSTRAINT FK_OrderOperations_Users_UserId
            FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
    );
    CREATE INDEX IX_OrderOperations_OrderId_IsActive
        ON dbo.OrderOperations(OrderId, IsActive);
END;
GO
