CREATE TABLE [Products] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Price] int NOT NULL,
    [Quantity] int NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id])
);
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'Name', N'Price', N'Quantity') AND [object_id] = OBJECT_ID(N'[Products]'))
    SET IDENTITY_INSERT [Products] ON;
INSERT INTO [Products] ([Id], [Category], [Name], [Price], [Quantity])
VALUES (1, N'Electronics', N'Apple iPhone 14', 999, 50),
(2, N'Electronics', N'Samsung Galaxy S22', 899, 40),
(3, N'Electronics', N'Sony WH-1000XM4 Headphones', 349, 30),
(4, N'Footwear', N'Nike Air Zoom Pegasus', 120, 100),
(5, N'Footwear', N'Adidas Ultraboost', 180, 80),
(6, N'Groceries', N'Organic Apples (1kg)', 4, 200),
(7, N'Groceries', N'Organic Bananas (1 Dozen)', 3, 150),
(8, N'Groceries', N' Bananas (1 Dozen)', 9, 250);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'Name', N'Price', N'Quantity') AND [object_id] = OBJECT_ID(N'[Products]'))
    SET IDENTITY_INSERT [Products] OFF;
GO


select * from [Products]