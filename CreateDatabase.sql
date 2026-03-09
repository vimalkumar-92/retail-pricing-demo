-- 1. Create the Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RetailPricingDb')
BEGIN
    CREATE DATABASE RetailPricingDb;
END
GO

USE RetailPricingDb;
GO

-- 2. Create the Users Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]           INT            IDENTITY (1, 1) NOT NULL,
        [Email]        NVARCHAR (100) NOT NULL,
        [PasswordHash] NVARCHAR (MAX) NOT NULL,
        [FullName]     NVARCHAR (100) NOT NULL,
        [Role]         NVARCHAR (50)  NOT NULL,
        [Region]       NVARCHAR (50)  NOT NULL,
        [CreatedAt]    DATETIME2 (7)  NOT NULL DEFAULT (GETUTCDATE()),
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    CREATE UNIQUE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email]);
END
GO

-- 3. Create the PricingRecords Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PricingRecords]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[PricingRecords] (
        [Id]          INT             IDENTITY (1, 1) NOT NULL,
        [StoreId]     NVARCHAR (50)   NOT NULL,
        [SKU]         NVARCHAR (50)   NOT NULL,
        [ProductName] NVARCHAR (200)  NOT NULL,
        [Price]       DECIMAL (18, 2) NOT NULL,
        [Date]        DATETIME2 (7)   NOT NULL,
        [Region]      NVARCHAR (50)   NOT NULL,
        [CreatedAt]   DATETIME2 (7)   NOT NULL DEFAULT (GETUTCDATE()),
        [UpdatedAt]   DATETIME2 (7)   NULL,
        [RowVersion]  ROWVERSION      NOT NULL,
        CONSTRAINT [PK_PricingRecords] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    -- Create Indexes for performance
    CREATE INDEX [IX_PricingRecords_StoreId] ON [dbo].[PricingRecords] ([StoreId]);
    CREATE INDEX [IX_PricingRecords_SKU] ON [dbo].[PricingRecords] ([SKU]);
    CREATE INDEX [IX_PricingRecords_Region] ON [dbo].[PricingRecords] ([Region]);
END
GO

-- 4. Create the UploadJobs Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UploadJobs]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UploadJobs] (
        [Id]               UNIQUEIDENTIFIER NOT NULL DEFAULT (NEWID()),
        [FileName]         NVARCHAR (MAX)   NOT NULL,
        [FilePath]         NVARCHAR (MAX)   NOT NULL,
        [Status]           NVARCHAR (50)    NOT NULL DEFAULT ('Pending'),
        [TotalRecords]     INT             NOT NULL DEFAULT (0),
        [ProcessedRecords] INT             NOT NULL DEFAULT (0),
        [ErrorMessage]     NVARCHAR (MAX)   NULL,
        [CreatedAt]        DATETIME2 (7)    NOT NULL DEFAULT (GETUTCDATE()),
        [CompletedAt]      DATETIME2 (7)    NULL,
        CONSTRAINT [PK_UploadJobs] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO
