-- ============================================
-- NHN Studio Database - South African Version
-- ============================================

USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'NHNStudioDB')
BEGIN
    ALTER DATABASE NHNStudioDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE NHNStudioDB;
END
GO

-- Create fresh database
CREATE DATABASE NHNStudioDB;
GO

USE NHNStudioDB;
GO

-- ============================================
-- CREATE TABLES
-- ============================================

-- Users Table
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Role NVARCHAR(20) CHECK (Role IN ('Client', 'Manager')) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);

-- Client Profiles Table
CREATE TABLE ClientProfiles (
    ProfileID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Address NVARCHAR(200),
    DateOfBirth DATE,
    Preferences NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Photo Shoot Types Table
CREATE TABLE PhotoShootTypes (
    ShootTypeID INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX),
    BasePrice DECIMAL(10,2) NOT NULL,
    Duration INT NOT NULL, -- in minutes
    IsActive BIT DEFAULT 1
);

-- Price Packages Table
CREATE TABLE PricePackages (
    PackageID INT IDENTITY(1,1) PRIMARY KEY,
    PackageName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX),
    Price DECIMAL(10,2) NOT NULL,
    ShootTypeID INT FOREIGN KEY REFERENCES PhotoShootTypes(ShootTypeID),
    Includes NVARCHAR(MAX),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Bookings Table
CREATE TABLE Bookings (
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    PackageID INT FOREIGN KEY REFERENCES PricePackages(PackageID),
    BookingDate DATETIME NOT NULL,
    ShootDate DATETIME NOT NULL,
    Location NVARCHAR(200),
    SpecialRequests NVARCHAR(MAX),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Approved', 'Rejected', 'Completed', 'Cancelled')) DEFAULT 'Pending',
    TotalAmount DECIMAL(10,2) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Payments Table
CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT FOREIGN KEY REFERENCES Bookings(BookingID),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(20) CHECK (PaymentMethod IN ('Visa', 'Cash')) NOT NULL,
    PaymentDate DATETIME DEFAULT GETDATE(),
    TransactionID NVARCHAR(100) UNIQUE,
    CardLastFour NVARCHAR(4),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Completed', 'Failed')) DEFAULT 'Completed'
);

-- Receipts Table
CREATE TABLE Receipts (
    ReceiptID INT IDENTITY(1,1) PRIMARY KEY,
    PaymentID INT FOREIGN KEY REFERENCES Payments(PaymentID),
    ReceiptNumber NVARCHAR(50) UNIQUE NOT NULL,
    GeneratedDate DATETIME DEFAULT GETDATE(),
    PDFPath NVARCHAR(500)
);

-- Audit Logs Table
CREATE TABLE AuditLogs (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Action NVARCHAR(100) NOT NULL,
    Details NVARCHAR(MAX),
    Timestamp DATETIME DEFAULT GETDATE()
);

-- Notification Log Table
CREATE TABLE NotificationLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    ReferenceID INT NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Subject NVARCHAR(200) NOT NULL,
    Body NVARCHAR(MAX) NOT NULL,
    SentDate DATETIME DEFAULT GETDATE()
);

-- ============================================
-- CREATE INDEXES
-- ============================================

CREATE INDEX IX_Users_Username ON Users(Username);
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Role ON Users(Role);
CREATE INDEX IX_Bookings_UserID ON Bookings(UserID);
CREATE INDEX IX_Bookings_Status ON Bookings(Status);
CREATE INDEX IX_Bookings_BookingDate ON Bookings(BookingDate);
CREATE INDEX IX_Payments_BookingID ON Payments(BookingID);
CREATE INDEX IX_Payments_PaymentDate ON Payments(PaymentDate);
CREATE INDEX IX_Payments_TransactionID ON Payments(TransactionID);

-- ============================================
-- INSERT DEFAULT DATA (South African Pricing)
-- ============================================

-- Insert default manager account
-- Password: Admin@123
INSERT INTO Users (Username, PasswordHash, Email, FullName, Phone, Role)
VALUES ('manager', 'Admin@123', 'manager@nhnstudio.co.za', 'Studio Manager', '+27-11-234-5678', 'Manager');

-- Insert sample South African test client
INSERT INTO Users (Username, PasswordHash, Email, FullName, Phone, Role)
VALUES ('john.doe', 'Client@123', 'john.doe@email.co.za', 'John Doe', '+27-82-555-1234', 'Client');

-- Create profile for test client
INSERT INTO ClientProfiles (UserID, Address, DateOfBirth, Preferences)
VALUES (2, '123 Main Street, Sandton, Johannesburg, 2196', '1990-05-15', 'Prefers outdoor photography, loves natural lighting at the Botanical Gardens');

-- Insert photo shoot types with South African pricing
INSERT INTO PhotoShootTypes (TypeName, Description, BasePrice, Duration)
VALUES 
('Wedding', 'Complete wedding photography coverage from preparation to reception', 15000.00, 480),
('Portrait', 'Individual or family portrait sessions in studio or location', 2500.00, 120),
('Commercial', 'Professional business and product photography for commercial use', 8000.00, 240),
('Event', 'Coverage for corporate events, parties, and special occasions', 5500.00, 180),
('Newborn', 'Gentle and creative newborn baby photography session', 2000.00, 180),
('Maternity', 'Beautiful maternity photography to capture this special time', 2500.00, 120),
('Graduation', 'Celebrate graduation with professional photography', 1800.00, 90),
('Real Estate', 'High-quality property and real estate photography', 4500.00, 240);

-- Insert price packages with South African Rand pricing
INSERT INTO PricePackages (PackageName, Description, Price, ShootTypeID, Includes)
VALUES 
-- Wedding Packages
('Basic Wedding', 'Essential wedding photography coverage', 8500.00, 1, '6 hours coverage, 200 edited photos, online gallery, 1 photographer'),
('Premium Wedding', 'Full wedding photography coverage', 18000.00, 1, '12 hours coverage, 500 edited photos, premium album, online gallery, 2 photographers, engagement shoot'),
('Luxury Wedding', 'Complete luxury wedding experience', 28000.00, 1, 'Full day coverage, 800+ edited photos, luxury album, online gallery, 2 photographers, engagement shoot, drone coverage, video highlights'),

-- Portrait Packages
('Family Portrait Basic', 'Standard family portrait session', 1500.00, 2, '1 hour session, 20 edited photos, online gallery'),
('Family Portrait Premium', 'Extended family portrait session', 2800.00, 2, '2 hours session, 50 edited photos, 5 prints, online gallery'),
('Individual Portrait', 'Professional individual portrait session', 1200.00, 2, '1 hour session, 10 edited photos, 2 prints'),

-- Commercial Packages
('Product Photography Basic', 'Basic product photography', 3000.00, 3, '20 products, white background, digital delivery'),
('Product Photography Premium', 'Premium product photography', 5500.00, 3, '50 products, multiple backgrounds, lifestyle shots, digital delivery'),
('Corporate Headshots', 'Professional corporate headshots', 4500.00, 3, 'Up to 20 employees, studio or location, retouched photos'),

-- Event Packages
('Small Event Coverage', 'Coverage for small events', 3500.00, 4, '4 hours coverage, 150 edited photos, online gallery'),
('Large Event Coverage', 'Full event coverage', 7000.00, 4, '8 hours coverage, 300+ edited photos, online gallery, 2 photographers'),

-- Newborn Packages
('Newborn Basic', 'Simple newborn session', 1500.00, 5, '2 hours session, 15 edited photos, online gallery'),
('Newborn Premium', 'Complete newborn experience', 2800.00, 5, '4 hours session, 30 edited photos, prints, online gallery, props included'),

-- Maternity Packages
('Maternity Basic', 'Simple maternity session', 1800.00, 6, '1 hour session, 15 edited photos, online gallery'),
('Maternity Premium', 'Complete maternity experience', 3000.00, 6, '2 hours session, 30 edited photos, prints, online gallery, multiple outfits'),

-- Graduation Packages
('Graduation Basic', 'Simple graduation session', 1200.00, 7, '1 hour session, 10 edited photos, digital delivery'),
('Graduation Premium', 'Complete graduation package', 2500.00, 7, '2 hours session, 25 edited photos, prints, cap and gown included'),

-- Real Estate Packages
('Real Estate Basic', 'Basic property photography', 3000.00, 8, 'Up to 2000 sq ft, 20 photos, digital delivery'),
('Real Estate Premium', 'Premium property photography', 6000.00, 8, 'Up to 5000 sq ft, 40 photos, drone shots, virtual tour, digital delivery');

-- Insert sample booking for testing
INSERT INTO Bookings (UserID, PackageID, BookingDate, ShootDate, Location, SpecialRequests, Status, TotalAmount)
VALUES 
(2, 1, GETDATE(), DATEADD(DAY, 14, GETDATE()), 'Kirstenbosch Botanical Gardens, Cape Town', 'Please capture the sunset moments with Table Mountain in background', 'Pending', 8500.00);

-- Insert sample payment for testing
INSERT INTO Payments (BookingID, Amount, PaymentMethod, PaymentDate, TransactionID, CardLastFour, Status)
VALUES 
(1, 8500.00, 'Visa', GETDATE(), 'TXN-20240101-1234', '4532', 'Completed');

-- Insert sample receipt
INSERT INTO Receipts (PaymentID, ReceiptNumber, GeneratedDate)
VALUES 
(1, 'RCP-20240101-000001', GETDATE());

-- Insert audit logs
INSERT INTO AuditLogs (UserID, Action, Details)
VALUES 
(1, 'System Setup', 'Database initialized with default manager account - South African Region'),
(1, 'Sample Data', 'Sample South African client and booking created for testing');

-- ============================================
-- CREATE STORED PROCEDURES
-- ============================================

-- Get booking details with all related information
GO
CREATE PROCEDURE sp_GetBookingDetails
    @BookingID INT
AS
BEGIN
    SELECT 
        b.*,
        u.FullName as ClientName,
        u.Email as ClientEmail,
        u.Phone as ClientPhone,
        p.PackageName,
        p.Description as PackageDescription,
        pt.TypeName as ShootType,
        pay.Amount as PaidAmount,
        pay.PaymentMethod,
        pay.TransactionID,
        pay.PaymentDate
    FROM Bookings b
    INNER JOIN Users u ON b.UserID = u.UserID
    INNER JOIN PricePackages p ON b.PackageID = p.PackageID
    INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID
    LEFT JOIN Payments pay ON b.BookingID = pay.BookingID
    WHERE b.BookingID = @BookingID;
END;
GO

-- Get monthly revenue report
CREATE PROCEDURE sp_GetMonthlyRevenue
    @Year INT,
    @Month INT
AS
BEGIN
    SELECT 
        DAY(PaymentDate) as Day,
        COUNT(*) as Transactions,
        SUM(Amount) as DailyRevenue,
        PaymentMethod
    FROM Payments
    WHERE YEAR(PaymentDate) = @Year 
    AND MONTH(PaymentDate) = @Month
    AND Status = 'Completed'
    GROUP BY DAY(PaymentDate), PaymentMethod
    ORDER BY Day;
END;
GO

-- Get dashboard statistics for manager
CREATE PROCEDURE sp_GetDashboardStats
AS
BEGIN
    SELECT 
        (SELECT COUNT(*) FROM Bookings WHERE Status = 'Pending') as PendingBookings,
        (SELECT COUNT(*) FROM Bookings WHERE Status = 'Approved') as ApprovedBookings,
        (SELECT COUNT(*) FROM Bookings WHERE Status = 'Completed') as CompletedBookings,
        (SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE Status = 'Completed') as TotalRevenue,
        (SELECT COUNT(*) FROM Users WHERE Role = 'Client' AND IsActive = 1) as TotalClients,
        (SELECT COUNT(*) FROM Bookings WHERE CAST(BookingDate AS DATE) = CAST(GETDATE() AS DATE)) as TodayBookings;
END;
GO

-- ============================================
-- CREATE FUNCTIONS
-- ============================================

-- Function to format currency as South African Rand
GO
CREATE FUNCTION fn_FormatZAR
(
    @Amount DECIMAL(10,2)
)
RETURNS NVARCHAR(20)
AS
BEGIN
    RETURN 'R ' + FORMAT(@Amount, 'N2')
END;
GO

-- Function to calculate total revenue for a date range
CREATE FUNCTION fn_GetTotalRevenue
(
    @StartDate DATE,
    @EndDate DATE
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Total DECIMAL(10,2);
    
    SELECT @Total = ISNULL(SUM(Amount), 0)
    FROM Payments
    WHERE PaymentDate BETWEEN @StartDate AND @EndDate
    AND Status = 'Completed';
    
    RETURN @Total;
END;
GO

-- ============================================
-- CREATE VIEWS
-- ============================================

-- View for booking summary with ZAR formatting
GO
CREATE VIEW vw_BookingSummary AS
SELECT 
    b.BookingID,
    b.BookingDate,
    b.ShootDate,
    b.Status,
    b.TotalAmount,
    dbo.fn_FormatZAR(b.TotalAmount) as FormattedAmount,
    u.FullName as ClientName,
    u.Email as ClientEmail,
    p.PackageName,
    pt.TypeName as ShootType,
    pay.PaymentMethod,
    pay.TransactionID
FROM Bookings b
INNER JOIN Users u ON b.UserID = u.UserID
INNER JOIN PricePackages p ON b.PackageID = p.PackageID
INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID
LEFT JOIN Payments pay ON b.BookingID = pay.BookingID;
GO

-- View for financial summary
CREATE VIEW vw_FinancialSummary AS
SELECT 
    CAST(p.PaymentDate AS DATE) as PaymentDate,
    p.PaymentMethod,
    COUNT(*) as TransactionCount,
    SUM(p.Amount) as TotalAmount,
    dbo.fn_FormatZAR(SUM(p.Amount)) as FormattedTotal,
    AVG(p.Amount) as AverageAmount,
    dbo.fn_FormatZAR(AVG(p.Amount)) as FormattedAverage
FROM Payments p
WHERE p.Status = 'Completed'
GROUP BY CAST(p.PaymentDate AS DATE), p.PaymentMethod;
GO

-- ============================================
-- VERIFICATION QUERIES
-- ============================================

PRINT '============================================';
PRINT 'NHN Studio Database Setup Complete!';
PRINT 'Region: South Africa (ZAR)';
PRINT '============================================';
PRINT '';
PRINT 'Manager Login Credentials:';
PRINT '  Username: manager';
PRINT '  Password: Admin@123';
PRINT '';
PRINT 'Test Client Credentials:';
PRINT '  Username: john.doe';
PRINT '  Password: Client@123';
PRINT '';
PRINT 'Sample Pricing (in ZAR):';
PRINT '  Basic Wedding: R 8,500.00';
PRINT '  Family Portrait Basic: R 1,500.00';
PRINT '  Corporate Headshots: R 4,500.00';
PRINT '============================================';

-- Verify all data
SELECT 'Users' as TableName, COUNT(*) as RecordCount FROM Users
UNION ALL
SELECT 'PhotoShootTypes', COUNT(*) FROM PhotoShootTypes
UNION ALL
SELECT 'PricePackages', COUNT(*) FROM PricePackages
UNION ALL
SELECT 'Bookings', COUNT(*) FROM Bookings
UNION ALL
SELECT 'Payments', COUNT(*) FROM Payments;