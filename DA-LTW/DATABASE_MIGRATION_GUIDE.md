# Database Migration Guide for Hosting

## 🎯 Current Status

✅ **MVC Routing**: FIXED (404 → 500 successful)  
⚠️ **Database**: NOT SET UP - causing 500 error

## 📊 Database Connection String

Based on `Web.Release.config`:
```
Server: SQL5113.site4now.net,1433
Database: db_ac24b9_duyphat
User: db_ac24b9_duyphat_admin
Password: Cherrycowboy3042!
```

---

## Option 1: Generate SQL Script (Recommended)

### Using Visual Studio Package Manager Console

1. **Open Package Manager Console**:
   ```
   Tools → NuGet Package Manager → Package Manager Console
   ```

2. **Generate Migration Script**:
   ```powershell
   Update-Database -Script -SourceMigration:$InitialDatabase -TargetMigration:AddProductSupportToCart
   ```
   
   This creates a SQL script file containing all migrations.

3. **Alternative command** (generates script for all migrations):
   ```powershell
   Update-Database -Script
   ```

4. **Save the output** to a file (e.g., `database-setup.sql`)

5. **Run on hosting database**:
   - Connect to `db_ac24b9_duyphat` via hosting SQL panel
   - Execute the entire script

---

## Option 2: Enable Automatic Migrations (Quick but Risky)

### Modify Global.asax.cs

**Current code** (line 18):
```csharp
Database.SetInitializer<BookstoreContext>(null);
```

**Change to**:
```csharp
Database.SetInitializer<BookstoreContext>(new MigrateDatabaseToLatestVersion<BookstoreContext, DA_LTW.Migrations.Configuration>());
```

**⚠️ Requirements**:
- Database must already exist
- Application pool needs CREATE TABLE permissions
- May not work on shared hosting (many don't allow this)

**How it works**:
- On first request, Entity Framework auto-creates all tables
- Runs all pending migrations automatically

---

## Option 3: Manual Table Creation (Most Reliable)

### Using SQL Server Management Studio (SSMS)

1. **Connect to hosting database**:
   ```
   Server: SQL5113.site4now.net,1433
   Login: db_ac24b9_duyphat_admin
   Password: Cherrycowboy3042!
   Database: db_ac24b9_duyphat
   ```

2. **Run this initialization script**:

```sql
-- Create tables for PHK Bookstore
-- Based on Entity Framework migrations

-- 1. BookGenres table
CREATE TABLE [dbo].[BookGenres](
    [GenreID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](max) NULL
);

-- 2. Authors table
CREATE TABLE [dbo].[Authors](
    [AuthorID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] [nvarchar](255) NOT NULL,
    [Biography] [nvarchar](max) NULL,
    [ImageUrl] [nvarchar](500) NULL
);

-- 3. Categories table
CREATE TABLE [dbo].[Categories](
    [CategoryID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](max) NULL,
    [GenreId] [int] NULL,
    FOREIGN KEY ([GenreId]) REFERENCES [dbo].[BookGenres]([GenreID])
);

-- 4. Books table
CREATE TABLE [dbo].[Books](
    [BookID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Title] [nvarchar](255) NOT NULL,
    [AuthorID] [int] NOT NULL,
    [CategoryID] [int] NOT NULL,
    [Price] [decimal](18, 2) NOT NULL,
    [Stock] [int] NOT NULL,
    [Description] [nvarchar](max) NULL,
    [ImageURL] [nvarchar](500) NULL,
    [PublicationDate] [datetime] NULL,
    [ISBN] [nvarchar](20) NULL,
    FOREIGN KEY ([AuthorID]) REFERENCES [dbo].[Authors]([AuthorID]),
    FOREIGN KEY ([CategoryID]) REFERENCES [dbo].[Categories]([CategoryID])
);

-- 5. Discounts table
CREATE TABLE [dbo].[Discounts](
    [DiscountID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] [nvarchar](255) NOT NULL,
    [DiscountPercent] [int] NOT NULL,
    [StartDate] [datetime] NOT NULL,
    [EndDate] [datetime] NOT NULL,
    [IsActive] [bit] NOT NULL,
    [BookID] [int] NULL,
    FOREIGN KEY ([BookID]) REFERENCES [dbo].[Books]([BookID])
);

-- 6. ProductCategories table
CREATE TABLE [dbo].[ProductCategories](
    [ProductCategoryId] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](max) NULL
);

-- 7. ProductBrands table
CREATE TABLE [dbo].[ProductBrands](
    [BrandID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] [nvarchar](255) NOT NULL,
    [LogoImageUrl] [nvarchar](500) NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1
);

-- 8. Products table
CREATE TABLE [dbo].[Products](
    [ProductID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] [nvarchar](255) NOT NULL,
    [ProductCategoryId] [int] NOT NULL,
    [Price] [decimal](18, 2) NOT NULL,
    [Stock] [int] NOT NULL,
    [Description] [nvarchar](max) NULL,
    [ImageUrl] [nvarchar](500) NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [CreatedDate] [datetime] NOT NULL DEFAULT GETDATE(),
    [DiscountPercent] [int] NULL,
    [BrandID] [int] NULL,
    FOREIGN KEY ([ProductCategoryId]) REFERENCES [dbo].[ProductCategories]([ProductCategoryId]),
    FOREIGN KEY ([BrandID]) REFERENCES [dbo].[ProductBrands]([BrandID])
);

-- 9. Orders table
CREATE TABLE [dbo].[Orders](
    [OrderID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UserId] [nvarchar](128) NOT NULL,
    [OrderDate] [datetime] NOT NULL DEFAULT GETDATE(),
    [TotalAmount] [decimal](18, 2) NOT NULL,
    [Status] [nvarchar](50) NOT NULL,
    [ShippingAddress] [nvarchar](500) NULL,
    [PaymentMethod] [nvarchar](50) NULL
);

-- 10. OrderDetails table
CREATE TABLE [dbo].[OrderDetails](
    [OrderDetailID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OrderID] [int] NOT NULL,
    [BookID] [int] NULL,
    [ProductID] [int] NULL,
    [Quantity] [int] NOT NULL,
    [Price] [decimal](18, 2) NOT NULL,
    FOREIGN KEY ([OrderID]) REFERENCES [dbo].[Orders]([OrderID]) ON DELETE CASCADE,
    FOREIGN KEY ([BookID]) REFERENCES [dbo].[Books]([BookID]),
    FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products]([ProductID])
);

-- 11. Carts table
CREATE TABLE [dbo].[Carts](
    [CartID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UserId] [nvarchar](128) NOT NULL,
    [BookID] [int] NULL,
    [ProductID] [int] NULL,
    [Quantity] [int] NOT NULL,
    [AddedDate] [datetime] NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY ([BookID]) REFERENCES [dbo].[Books]([BookID]),
    FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products]([ProductID])
);

-- 12. Create indexes for performance
CREATE INDEX IX_Books_AuthorID ON [dbo].[Books]([AuthorID]);
CREATE INDEX IX_Books_CategoryID ON [dbo].[Books]([CategoryID]);
CREATE INDEX IX_Carts_BookID ON [dbo].[Carts]([BookID]);
CREATE INDEX IX_Carts_ProductID ON [dbo].[Carts]([ProductID]);
CREATE INDEX IX_OrderDetails_BookID ON [dbo].[OrderDetails]([BookID]);
CREATE INDEX IX_OrderDetails_ProductID ON [dbo].[OrderDetails]([ProductID]);
CREATE INDEX IX_OrderDetails_OrderID ON [dbo].[OrderDetails]([OrderID]);

-- 13. Create __MigrationHistory table (required by EF)
CREATE TABLE [dbo].[__MigrationHistory](
    [MigrationId] [nvarchar](150) NOT NULL PRIMARY KEY,
    [ContextKey] [nvarchar](300) NOT NULL,
    [Model] [varbinary](max) NOT NULL,
    [ProductVersion] [nvarchar](32) NOT NULL
);

-- 14. Insert migration history record (marks database as up-to-date)
INSERT INTO [dbo].[__MigrationHistory] ([MigrationId], [ContextKey], [Model], [ProductVersion])
VALUES ('202511261643000_AddProductSupportToCart', 'DA_LTW.Migrations.Configuration', 0x1F8B, '6.5.1');

PRINT 'Database schema created successfully!';
```

### 3. **Verify Tables Created**:
```sql
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';
```

Should show all 11 tables plus `__MigrationHistory`.

---

## Option 4: Use Hosting Control Panel

Some hosting panels have **Database Management Tools** like:
- **SQL Web Admin**
- **phpMyAdmin equivalent for SQL Server**
- **Execute SQL Scripts** feature

1. Login to hosting control panel
2. Find database management section
3. Connect to `db_ac24b9_duyphat`
4. Use SQL editor to run the script from Option 3

---

## 🧪 After Database is Set Up

### Test the Website

1. **Homepage**:
   ```
   http://duyphat-001-site1.ntempurl.com/
   ```
   Expected: ✅ Loads successfully (may be empty, no data yet)

2. **Test endpoint**:
   ```
   http://duyphat-001-site1.ntempurl.com/Home/Test
   ```
   Expected: ✅ "MVC is working! Server time: ..."

3. **Books page**:
   ```
   http://duyphat-001-site1.ntempurl.com/Books
   ```
   Expected: ✅ Empty list or default message

### If you still get 500 error:

- Check `Web.config` on server has correct connection string
- Verify database server allows connections from hosting IP
- Check hosting error logs for specific error message

---

## 📞 Recommended Approach

**FOR YOU:** I recommend **Option 3** (manual script) because:
- ✅ Most reliable on shared hosting
- ✅ No special permissions needed
- ✅ You can verify each step
- ✅ Complete control over the process

Let me know which option you want to use and if you need help with any step!
