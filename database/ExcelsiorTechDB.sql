IF DB_ID(N'ExcelsiorTechDB') IS NULL
BEGIN
    CREATE DATABASE ExcelsiorTechDB;
END;
GO

USE ExcelsiorTechDB;
GO

IF OBJECT_ID(N'dbo.Inventory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Inventory
    (
        ItemID INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Inventory PRIMARY KEY,
        ProductName NVARCHAR(200) NOT NULL,
        Quantity INT NOT NULL
            CONSTRAINT CK_Inventory_Quantity_NonNegative CHECK (Quantity >= 0),
        Price DECIMAL(18,2) NOT NULL
            CONSTRAINT CK_Inventory_Price_NonNegative CHECK (Price >= 0),
        RowVersion ROWVERSION NOT NULL
    );

    CREATE INDEX IX_Inventory_ProductName
        ON dbo.Inventory(ProductName);
END;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserID INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Users PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL,
        Password NVARCHAR(512) NOT NULL,
        Role NVARCHAR(32) NOT NULL
            CONSTRAINT CK_Users_Role CHECK (Role IN (N'user', N'admin', N'superadmin')),
        CreatedAt DATETIME2(0) NOT NULL
            CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
    );

    CREATE UNIQUE INDEX UX_Users_Username
        ON dbo.Users(Username);
END;
ELSE
BEGIN
    ALTER TABLE dbo.Users ALTER COLUMN Password NVARCHAR(512) NOT NULL;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Users')
          AND name = N'UX_Users_Username'
    )
        CREATE UNIQUE INDEX UX_Users_Username ON dbo.Users(Username);
END;
GO

IF OBJECT_ID(N'dbo.Logs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Logs
    (
        LogId BIGINT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Logs PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL,
        Action NVARCHAR(100) NOT NULL,
        ProductName NVARCHAR(200) NULL,
        Role NVARCHAR(32) NOT NULL,
        [Timestamp] DATETIME2(0) NOT NULL
            CONSTRAINT DF_Logs_Timestamp DEFAULT SYSUTCDATETIME()
    );

    CREATE INDEX IX_Logs_Timestamp
        ON dbo.Logs([Timestamp] DESC);
END;
GO
