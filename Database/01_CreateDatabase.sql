-- ============================================================
-- МебельОрг — создание базы данных MebelOrgDB
-- Запустить в SSMS: выделить всё, нажать F5
-- ============================================================

IF DB_ID(N'MebelOrgDB') IS NOT NULL
BEGIN
    ALTER DATABASE MebelOrgDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MebelOrgDB;
END
GO

CREATE DATABASE MebelOrgDB
    COLLATE Cyrillic_General_CI_AS;
GO

USE MebelOrgDB;
GO

-- ------------------------------------------------------------
-- Справочники
-- ------------------------------------------------------------

CREATE TABLE Roles (
    RoleId   INT           IDENTITY(1,1) NOT NULL,
    RoleName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (RoleId)
);
GO

CREATE TABLE Categories (
    CategoryId   INT           IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId)
);
GO

CREATE TABLE Manufacturers (
    ManufacturerId   INT           IDENTITY(1,1) NOT NULL,
    ManufacturerName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Manufacturers PRIMARY KEY (ManufacturerId)
);
GO

CREATE TABLE Suppliers (
    SupplierId   INT           IDENTITY(1,1) NOT NULL,
    SupplierName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Suppliers PRIMARY KEY (SupplierId)
);
GO

CREATE TABLE Units (
    UnitId   INT          IDENTITY(1,1) NOT NULL,
    UnitName NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_Units PRIMARY KEY (UnitId)
);
GO

CREATE TABLE OrderStatuses (
    StatusId   INT           IDENTITY(1,1) NOT NULL,
    StatusName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_OrderStatuses PRIMARY KEY (StatusId)
);
GO

CREATE TABLE PickupPoints (
    PickupPointId INT           IDENTITY(1,1) NOT NULL,
    Address       NVARCHAR(300) NOT NULL,
    CONSTRAINT PK_PickupPoints PRIMARY KEY (PickupPointId)
);
GO

-- ------------------------------------------------------------
-- Пользователи
-- ------------------------------------------------------------

CREATE TABLE Users (
    UserId   INT           IDENTITY(1,1) NOT NULL,
    RoleId   INT           NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Login    NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Users          PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Login    UNIQUE (Login),
    CONSTRAINT FK_Users_Roles    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
GO

-- ------------------------------------------------------------
-- Товары
-- ------------------------------------------------------------

CREATE TABLE Products (
    Article       NVARCHAR(20)   NOT NULL,
    ProductName   NVARCHAR(500)  NOT NULL,
    CategoryId    INT            NOT NULL,
    Description   NVARCHAR(MAX)  NULL,
    ManufacturerId INT           NOT NULL,
    SupplierId    INT            NOT NULL,
    Price         DECIMAL(10,2)  NOT NULL,
    UnitId        INT            NOT NULL,
    StockQuantity INT            NOT NULL CONSTRAINT DF_Products_StockQuantity DEFAULT 0,
    Discount      DECIMAL(5,2)   NOT NULL CONSTRAINT DF_Products_Discount DEFAULT 0,
    ImagePath     NVARCHAR(500)  NULL,
    CONSTRAINT PK_Products              PRIMARY KEY (Article),
    CONSTRAINT FK_Products_Categories   FOREIGN KEY (CategoryId)     REFERENCES Categories(CategoryId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(ManufacturerId),
    CONSTRAINT FK_Products_Suppliers    FOREIGN KEY (SupplierId)      REFERENCES Suppliers(SupplierId),
    CONSTRAINT FK_Products_Units        FOREIGN KEY (UnitId)          REFERENCES Units(UnitId),
    CONSTRAINT CHK_Products_Price        CHECK (Price >= 0),
    CONSTRAINT CHK_Products_StockQty     CHECK (StockQuantity >= 0),
    CONSTRAINT CHK_Products_Discount     CHECK (Discount >= 0 AND Discount <= 100)
);
GO

-- ------------------------------------------------------------
-- Заказы
-- ------------------------------------------------------------

CREATE TABLE Orders (
    OrderId       INT           IDENTITY(1,1) NOT NULL,
    OrderDate     DATE          NULL,
    DeliveryDate  DATE          NULL,
    PickupPointId INT           NOT NULL,
    ClientId      INT           NOT NULL,
    StatusId      INT           NOT NULL,
    ReceiptCode   NVARCHAR(20)  NULL,
    CONSTRAINT PK_Orders                 PRIMARY KEY (OrderId),
    CONSTRAINT FK_Orders_PickupPoints    FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(PickupPointId),
    CONSTRAINT FK_Orders_Users           FOREIGN KEY (ClientId)      REFERENCES Users(UserId),
    CONSTRAINT FK_Orders_OrderStatuses   FOREIGN KEY (StatusId)      REFERENCES OrderStatuses(StatusId)
);
GO

CREATE TABLE OrderItems (
    OrderItemId    INT          IDENTITY(1,1) NOT NULL,
    OrderId        INT          NOT NULL,
    ProductArticle NVARCHAR(20) NOT NULL,
    Quantity       INT          NOT NULL,
    CONSTRAINT PK_OrderItems             PRIMARY KEY (OrderItemId),
    CONSTRAINT FK_OrderItems_Orders      FOREIGN KEY (OrderId)        REFERENCES Orders(OrderId)      ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products    FOREIGN KEY (ProductArticle) REFERENCES Products(Article),
    CONSTRAINT CHK_OrderItems_Quantity   CHECK (Quantity > 0)
);
GO
