-- ============================================================================
-- Car Washing Management System - SQL Server Setup Script
-- Compatible with SQL Server LocalDB, SQL Server Express, and SQL Server
-- ============================================================================

IF DB_ID(N'CarWashDb') IS NULL
BEGIN
    CREATE DATABASE [CarWashDb];
END
GO

USE [CarWashDb];
GO

IF OBJECT_ID(N'dbo.CarWashOrders', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CarWashOrders]
    (
        [Id]            INT             IDENTITY(1, 1) NOT NULL,
        [CustomerName]  NVARCHAR(100)   NOT NULL,
        [PhoneNumber]   NVARCHAR(20)    NOT NULL,
        [VehicleNumber] NVARCHAR(20)    NOT NULL,
        [VehicleType]   NVARCHAR(30)    NOT NULL,
        [WashPackage]   NVARCHAR(50)    NOT NULL,
        [Price]         DECIMAL(10, 2)  NOT NULL,
        [Status]        NVARCHAR(20)    NOT NULL CONSTRAINT [DF_CarWashOrders_Status] DEFAULT (N'Pending'),
        [WashDate]      DATETIME2(7)    NOT NULL,
        [Notes]         NVARCHAR(300)   NULL,
        [CreatedAt]     DATETIME2(7)    NOT NULL CONSTRAINT [DF_CarWashOrders_CreatedAt] DEFAULT (GETDATE()),

        CONSTRAINT [PK_CarWashOrders] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [CK_CarWashOrders_Price] CHECK ([Price] > 0)
    );
END
GO

-- Seed initial sample orders only when the table is empty
IF NOT EXISTS (SELECT 1 FROM [dbo].[CarWashOrders])
BEGIN
    INSERT INTO [dbo].[CarWashOrders]
        ([CustomerName], [PhoneNumber], [VehicleNumber], [VehicleType], [WashPackage], [Price], [Status], [WashDate], [Notes])
    VALUES
        (N'Ali Hassan',    N'555-0101', N'ABC-4521', N'Sedan',        N'Full Interior & Exterior', 30.00, N'Completed',   CAST(GETDATE() AS DATE), N'Customer requested lemon air freshener.'),
        (N'Sara Khan',     N'555-0142', N'XYZ-8890', N'SUV',          N'Deluxe Wax & Polish',      45.00, N'In Progress', CAST(GETDATE() AS DATE), N'Extra mud around rear wheel wells.'),
        (N'Usman Tariq',   N'555-0188', N'KHI-2045', N'Hatchback',    N'Basic Exterior Wash',      15.00, N'Pending',     CAST(GETDATE() AS DATE), N'Quick rinse before evening trip.'),
        (N'Ayesha Malik',  N'555-0195', N'LHR-7731', N'Pickup Truck', N'Premium Detailing',        75.00, N'Pending',     DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), N'Deep clean seats and dashboard.'),
        (N'Bilal Ahmed',   N'555-0129', N'ISB-3190', N'Sedan',        N'Engine Bay Wash',          25.00, N'Completed',   DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), NULL);
END
GO

SELECT * FROM [dbo].[CarWashOrders] ORDER BY [WashDate] DESC, [Id] DESC;
GO
