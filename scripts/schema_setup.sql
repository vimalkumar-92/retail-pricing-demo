/* 
   RETAIL PRICING APP - DATABASE SCHEMA SCRIPT (MSSQL)
   Generated on: 2026-03-09
   Purpose: Create or update tables for Pricing, Users, and Background Jobs.
   Note: Auditing has been removed as per user request.
*/

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RetailPricingDb')
BEGIN
    CREATE DATABASE RetailPricingDb;
END
GO

USE RetailPricingDb;
GO

-----------------------------------------------------------
-- 1. USERS TABLE
-----------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Users] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Email] NVARCHAR(255) NOT NULL UNIQUE,
        [PasswordHash] NVARCHAR(MAX) NOT NULL,
        [FullName] NVARCHAR(100) NOT NULL,
        [Role] NVARCHAR(50) NOT NULL,
        [Region] NVARCHAR(50) NOT NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-----------------------------------------------------------
-- 2. PRICING RECORDS TABLE
-----------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[PricingRecords]') AND type in (N'U'))
BEGIN
    CREATE TABLE [PricingRecords] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [StoreId] NVARCHAR(50) NOT NULL,
        [SKU] NVARCHAR(50) NOT NULL,
        [ProductName] NVARCHAR(255) NOT NULL,
        [Price] DECIMAL(18,2) NOT NULL,
        [Date] DATETIME2 NOT NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [Region] NVARCHAR(50) NOT NULL,
        [RowVersion] ROWVERSION NOT NULL
    );
    
    -- Indexes for high performance search
    CREATE INDEX IX_Pricing_Store_SKU ON [PricingRecords] ([StoreId], [SKU]);
    CREATE INDEX IX_Pricing_Region_Active ON [PricingRecords] ([Region], [IsActive]);
END
GO

-----------------------------------------------------------
-- 3. UPLOAD JOBS TABLE (Background Processing)
-----------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[UploadJobs]') AND type in (N'U'))
BEGIN
    CREATE TABLE [UploadJobs] (
        [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        [FileName] NVARCHAR(255) NOT NULL,
        [FilePath] NVARCHAR(500) NOT NULL,
        [Status] NVARCHAR(50) NOT NULL DEFAULT 'Pending',
        [TotalRecords] INT DEFAULT 0,
        [ProcessedRecords] INT DEFAULT 0,
        [ErrorMessage] NVARCHAR(MAX) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [CompletedAt] DATETIME2 NULL
    );
END
GO

-----------------------------------------------------------
-- 4. SEED DATA (Optional)
-----------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [Users] WHERE Email = 'admin@retailpricing.com')
BEGIN
    INSERT INTO [Users] (Email, PasswordHash, FullName, [Role], Region)
    VALUES ('admin@retailpricing.com', 'Admin@123', 'System Admin', 'Admin', 'Global');
END
GO
