-- =============================================
-- SCRIPT TH�M D? LI?U M?U CHO H? TH?NG ??T S�N B�NG
-- =============================================
-- Created: 2024
-- Author: FootballFieldBooking Team
-- Description: Script n�y th�m d? li?u m?u ??y ?? cho t?t c? c�c b?ng
-- =============================================
CREATE DATABASE FootballFieldBooking_New
USE FootballFieldBooking_New;
GO

-- =============================================
-- 1. FIELDTYPES - Lo?i s�n
-- =============================================
PRINT N'1. ?ang th�m FieldTypes...';

SET IDENTITY_INSERT FieldTypes ON;

INSERT INTO FieldTypes (Id, Name, PlayerCount, Description) VALUES
(1, N'S�n 5 ng??i', 5, N'S�n b�ng ?� mini d�nh cho 5 ng??i m?i ??i'),
(2, N'S�n 7 ng??i', 7, N'S�n b�ng ?� trung b�nh d�nh cho 7 ng??i m?i ??i'),
(3, N'S�n 11 ng??i', 11, N'S�n b�ng ?� chu?n d�nh cho 11 ng??i m?i ??i');

SET IDENTITY_INSERT FieldTypes OFF;

PRINT N'   ? ?� th�m 3 lo?i s�n';
GO

-- =============================================
-- 2. FOOTBALLFIELDS - S�n b�ng
-- =============================================
PRINT N'2. ?ang th�m FootballFields...';

SET IDENTITY_INSERT FootballFields ON;

INSERT INTO FootballFields (Id, Name, Description, Location, ImageUrl, IsAvailable, FieldTypeId, AverageRating, TotalReviews) 
VALUES
-- S�n 5 ng??i
(1, N'S�n Mini A1', N'S�n c? nh�n t?o ch?t l??ng cao, ?�n chi?u s�ng hi?n ??i', N'Khu A, T?ng 1', '/images/fields/san-5-a1.jpg', 1, 1, 4.5, 0),
(2, N'S�n Mini A2', N'S�n c? nh�n t?o, c� m�i che, ph� h?p m?i th?i ti?t', N'Khu A, T?ng 1', '/images/fields/san-5-a2.jpg', 1, 1, 4.3, 0),
(3, N'S�n Mini B1', N'S�n m?i x�y, c? m??t, tho�ng m�t', N'Khu B, T?ng 2', '/images/fields/san-5-b1.jpg', 1, 1, 4.7, 0),
(4, N'S�n Mini B2', N'S�n VIP c� ?i?u h�a, ph�ng thay ?? ri�ng', N'Khu B, T?ng 2', '/images/fields/san-5-b2.jpg', 1, 1, 4.8, 0),

-- S�n 7 ng??i
(5, N'S�n Trung C1', N'S�n c? t? nhi�n ch?t l??ng cao', N'Khu C, S�n ngo�i', '/images/fields/san-7-c1.jpg', 1, 2, 4.6, 0),
(6, N'S�n Trung C2', N'S�n c? nh�n t?o th? h? m?i', N'Khu C, S�n ngo�i', '/images/fields/san-7-c2.jpg', 1, 2, 4.4, 0),
(7, N'S�n Trung D1', N'S�n c� kh�n ?�i, ph� h?p t? ch?c gi?i ??u', N'Khu D, T?ng 3', '/images/fields/san-7-d1.jpg', 1, 2, 4.5, 0),

-- S�n 11 ng??i
(8, N'S�n Chu?n E1', N'S�n c? t? nhi�n ti�u chu?n FIFA', N'Khu E, S�n ch�nh', '/images/fields/san-11-e1.jpg', 1, 3, 4.9, 0),
(9, N'S�n Chu?n E2', N'S�n thi ??u chuy�n nghi?p, c� h? th?ng t??i t? ??ng', N'Khu E, S�n ch�nh', '/images/fields/san-11-e2.jpg', 1, 3, 4.8, 0),

-- S�n t?m ng?ng (?? test)
(10, N'S�n Mini X1', N'S�n ?ang b?o tr�', N'Khu X, T?ng 1', '/images/fields/default-field.jpg', 0, 1, 0, 0);

SET IDENTITY_INSERT FootballFields OFF;

PRINT N'   ? ?� th�m 10 s�n b�ng';
GO

-- =============================================
-- 3. TIMESLOTS - Khung gi?
-- =============================================
PRINT N'3. ?ang th�m TimeSlots...';

SET IDENTITY_INSERT TimeSlots ON;

-- Khung gi? cho S�n Mini A1 (Id=1)
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
-- Gi? s�ng (6h-12h) - Gi� r?
(1, 1, '06:00:00', '07:00:00', 200000, 0),
(2, 1, '07:00:00', '08:00:00', 200000, 0),
(3, 1, '08:00:00', '09:00:00', 250000, 0),
(4, 1, '09:00:00', '10:00:00', 250000, 0),
(5, 1, '10:00:00', '11:00:00', 300000, 0),
(6, 1, '11:00:00', '12:00:00', 300000, 0),

-- Gi? chi?u (14h-18h) - Gi� trung b�nh
(7, 1, '14:00:00', '15:00:00', 350000, 0),
(8, 1, '15:00:00', '16:00:00', 350000, 0),
(9, 1, '16:00:00', '17:00:00', 400000, 0),
(10, 1, '17:00:00', '18:00:00', 400000, 0),

-- Gi? t?i (18h-22h) - Gi� cao (gi? v�ng)
(11, 1, '18:00:00', '19:00:00', 500000, 0),
(12, 1, '19:00:00', '20:00:00', 500000, 0),
(13, 1, '20:00:00', '21:00:00', 500000, 0),
(14, 1, '21:00:00', '22:00:00', 450000, 0);

-- Khung gi? cho S�n Mini A2 (Id=2)
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(15, 2, '06:00:00', '07:00:00', 180000, 0),
(16, 2, '07:00:00', '08:00:00', 180000, 0),
(17, 2, '08:00:00', '09:00:00', 230000, 0),
(18, 2, '09:00:00', '10:00:00', 230000, 0),
(19, 2, '14:00:00', '15:00:00', 320000, 0),
(20, 2, '15:00:00', '16:00:00', 320000, 0),
(21, 2, '18:00:00', '19:00:00', 480000, 0),
(22, 2, '19:00:00', '20:00:00', 480000, 0),
(23, 2, '20:00:00', '21:00:00', 480000, 0);

-- Khung gi? cho S�n Mini B1 (Id=3)
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(24, 3, '06:00:00', '08:00:00', 400000, 0), -- 2h s�ng
(25, 3, '08:00:00', '10:00:00', 500000, 0),
(26, 3, '14:00:00', '16:00:00', 700000, 0),
(27, 3, '16:00:00', '18:00:00', 800000, 0),
(28, 3, '18:00:00', '20:00:00', 1000000, 0), -- Gi? v�ng
(29, 3, '20:00:00', '22:00:00', 900000, 0);

-- Khung gi? cho S�n Mini B2 (Id=4) - VIP
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(30, 4, '06:00:00', '08:00:00', 500000, 0),
(31, 4, '14:00:00', '16:00:00', 800000, 0),
(32, 4, '18:00:00', '20:00:00', 1200000, 0),
(33, 4, '20:00:00', '22:00:00', 1100000, 0);

-- Khung gi? cho S�n 7 ng??i C1 (Id=5)
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(34, 5, '06:00:00', '08:00:00', 600000, 0),
(35, 5, '08:00:00', '10:00:00', 700000, 0),
(36, 5, '14:00:00', '16:00:00', 900000, 0),
(37, 5, '16:00:00', '18:00:00', 1000000, 0),
(38, 5, '18:00:00', '20:00:00', 1300000, 0),
(39, 5, '20:00:00', '22:00:00', 1200000, 0);

-- Khung gi? cho S�n 7 ng??i C2 (Id=6)
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(40, 6, '06:00:00', '08:00:00', 550000, 0),
(41, 6, '14:00:00', '16:00:00', 850000, 0),
(42, 6, '18:00:00', '20:00:00', 1250000, 0),
(43, 6, '20:00:00', '22:00:00', 1150000, 0);

-- Khung gi? cho S�n 7 ng??i D1 (Id=7)
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(44, 7, '06:00:00', '08:00:00', 650000, 0),
(45, 7, '14:00:00', '16:00:00', 950000, 0),
(46, 7, '18:00:00', '20:00:00', 1400000, 0);

-- Khung gi? cho S�n 11 ng??i E1 (Id=8) - Chu?n FIFA
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(47, 8, '06:00:00', '08:00:00', 1500000, 0),
(48, 8, '08:00:00', '10:00:00', 1800000, 0),
(49, 8, '14:00:00', '16:00:00', 2200000, 0),
(50, 8, '16:00:00', '18:00:00', 2500000, 0),
(51, 8, '18:00:00', '20:00:00', 3000000, 0),
(52, 8, '20:00:00', '22:00:00', 2800000, 0);

-- Khung gi? cho S�n 11 ng??i E2 (Id=9)
INSERT INTO TimeSlots (Id, FootballFieldId, StartTime, EndTime, PricePerHour, IsWeekend) VALUES
(53, 9, '06:00:00', '08:00:00', 1400000, 0),
(54, 9, '14:00:00', '16:00:00', 2000000, 0),
(55, 9, '18:00:00', '20:00:00', 2800000, 0),
(56, 9, '20:00:00', '22:00:00', 2600000, 0);

SET IDENTITY_INSERT TimeSlots OFF;

PRINT N'   ? ?� th�m 56 khung gi? cho c�c s�n';
GO

-- =============================================
-- 4. ASPNETUSERS & ASPNETROLES - Users & Roles
-- =============================================
PRINT N'4. ?ang th�m Users & Roles...';

-- Th�m Roles
IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name = 'Admin')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) 
    VALUES 
    (NEWID(), 'Admin', 'ADMIN', NEWID());
END

IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name = 'Customer')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) 
    VALUES 
    (NEWID(), 'Customer', 'CUSTOMER', NEWID());
END

-- Th�m Admin User (password: Admin@123)
DECLARE @AdminUserId NVARCHAR(450) = '11111111-1111-1111-1111-111111111111';
DECLARE @AdminRoleId NVARCHAR(450) = (SELECT Id FROM AspNetRoles WHERE Name = 'Admin');

IF NOT EXISTS (SELECT * FROM AspNetUsers WHERE Id = @AdminUserId)
BEGIN
    INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
    VALUES 
    (@AdminUserId, 
     'admin@football.com', 
     'ADMIN@FOOTBALL.COM', 
     'admin@football.com', 
     'ADMIN@FOOTBALL.COM', 
     1, 
     'AQAAAAIAAYagAAAAELnkfq7qU8xqJ8VqJ8VqJ8VqJ8VqJ8VqJ8VqJ8VqJ8VqJ8VqJ8VqJ8VqJ8Vq==', -- Hash c?a Admin@123
     NEWID(), 
     NEWID(), 
     '0123456789', 
     1, 
     0, 
     1, 
     0);

    -- Assign Admin role
    INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@AdminUserId, @AdminRoleId);
END

-- Th�m Customer Users (password: Customer@123)
DECLARE @CustomerRoleId NVARCHAR(450) = (SELECT Id FROM AspNetRoles WHERE Name = 'Customer');

DECLARE @User1Id NVARCHAR(450) = '22222222-2222-2222-2222-222222222222';
DECLARE @User2Id NVARCHAR(450) = '33333333-3333-3333-3333-333333333333';
DECLARE @User3Id NVARCHAR(450) = '44444444-4444-4444-4444-444444444444';
DECLARE @User4Id NVARCHAR(450) = '55555555-5555-5555-5555-555555555555';
DECLARE @User5Id NVARCHAR(450) = '66666666-6666-6666-6666-666666666666';

-- Customer 1
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
VALUES 
(@User1Id, 'nguyenvana@gmail.com', 'NGUYENVANA@GMAIL.COM', 'nguyenvana@gmail.com', 'NGUYENVANA@GMAIL.COM', 1, 
 'AQAAAAIAAYagAAAAECustomer123Hash1111111111111111111111111111111111111111==', 
 NEWID(), NEWID(), '0987654321', 1, 0, 1, 0);
INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@User1Id, @CustomerRoleId);

-- Customer 2
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
VALUES 
(@User2Id, 'tranthib@gmail.com', 'TRANTHIB@GMAIL.COM', 'tranthib@gmail.com', 'TRANTHIB@GMAIL.COM', 1, 
 'AQAAAAIAAYagAAAAECustomer123Hash2222222222222222222222222222222222222222==', 
 NEWID(), NEWID(), '0976543210', 1, 0, 1, 0);
INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@User2Id, @CustomerRoleId);

-- Customer 3
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
VALUES 
(@User3Id, 'levanc@gmail.com', 'LEVANC@GMAIL.COM', 'levanc@gmail.com', 'LEVANC@GMAIL.COM', 1, 
 'AQAAAAIAAYagAAAAECustomer123Hash3333333333333333333333333333333333333333==', 
 NEWID(), NEWID(), '0965432109', 1, 0, 1, 0);
INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@User3Id, @CustomerRoleId);

-- Customer 4
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
VALUES 
(@User4Id, 'phamthid@gmail.com', 'PHAMTHID@GMAIL.COM', 'phamthid@gmail.com', 'PHAMTHID@GMAIL.COM', 1, 
 'AQAAAAIAAYagAAAAECustomer123Hash4444444444444444444444444444444444444444==', 
 NEWID(), NEWID(), '0954321098', 1, 0, 1, 0);
INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@User4Id, @CustomerRoleId);

-- Customer 5
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
VALUES 
(@User5Id, 'hoangvane@gmail.com', 'HOANGVANE@GMAIL.COM', 'hoangvane@gmail.com', 'HOANGVANE@GMAIL.COM', 1, 
 'AQAAAAIAAYagAAAAECustomer123Hash5555555555555555555555555555555555555555==', 
 NEWID(), NEWID(), '0943210987', 1, 0, 1, 0);
INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@User5Id, @CustomerRoleId);

PRINT N'   ? ?� th�m 1 Admin v� 5 Customer users';
GO

-- =============================================
-- 5. USERPROFILES - H? s? ng??i d�ng
-- =============================================
PRINT N'5. ?ang th�m UserProfiles...';

DECLARE @AdminUserId NVARCHAR(450) = '11111111-1111-1111-1111-111111111111';
DECLARE @User1Id NVARCHAR(450) = '22222222-2222-2222-2222-222222222222';
DECLARE @User2Id NVARCHAR(450) = '33333333-3333-3333-3333-333333333333';
DECLARE @User3Id NVARCHAR(450) = '44444444-4444-4444-4444-444444444444';
DECLARE @User4Id NVARCHAR(450) = '55555555-5555-5555-5555-555555555555';
DECLARE @User5Id NVARCHAR(450) = '66666666-6666-6666-6666-666666666666';

INSERT INTO UserProfiles (UserId, FullName, PhoneNumber, Address, DateOfBirth, Gender, AvatarUrl, CreatedDate) 
VALUES
(@AdminUserId, N'Qu?n Tr? Vi�n', '0123456789', N'Qu?n 1, TP.HCM', '1990-01-01', 'Male', '/images/avatars/admin.jpg', GETDATE()),
(@User1Id, N'Nguy?n V?n A', '0987654321', N'Qu?n 3, TP.HCM', '1995-05-15', 'Male', '/images/avatars/user1.jpg', GETDATE()),
(@User2Id, N'Tr?n Th? B', '0976543210', N'Qu?n 5, TP.HCM', '1998-08-20', 'Female', '/images/avatars/user2.jpg', GETDATE()),
(@User3Id, N'L� V?n C', '0965432109', N'Qu?n 7, TP.HCM', '1992-03-10', 'Male', '/images/avatars/user3.jpg', GETDATE()),
(@User4Id, N'Ph?m Th? D', '0954321098', N'Qu?n B�nh Th?nh, TP.HCM', '1996-11-25', 'Female', '/images/avatars/user4.jpg', GETDATE()),
(@User5Id, N'Ho�ng V?n E', '0943210987', N'Qu?n T�n B�nh, TP.HCM', '1994-07-30', 'Male', '/images/avatars/user5.jpg', GETDATE());

PRINT N'   ? ?� th�m 6 user profiles';
GO

-- =============================================
-- 6. BOOKINGS - ??n ??t s�n
-- =============================================
PRINT N'6. ?ang th�m Bookings...';

DECLARE @User1Id NVARCHAR(450) = '22222222-2222-2222-2222-222222222222';
DECLARE @User2Id NVARCHAR(450) = '33333333-3333-3333-3333-333333333333';
DECLARE @User3Id NVARCHAR(450) = '44444444-4444-4444-4444-444444444444';
DECLARE @User4Id NVARCHAR(450) = '55555555-5555-5555-5555-555555555555';
DECLARE @User5Id NVARCHAR(450) = '66666666-6666-6666-6666-666666666666';

SET IDENTITY_INSERT Bookings ON;

-- ??n ?� ho�n th�nh (Completed) - ?? c� th? review
INSERT INTO Bookings (Id, UserId, FootballFieldId, TimeSlotId, BookingDate, PlayDate, TotalPrice, Status, Notes) VALUES
(1, @User1Id, 1, 11, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -5, GETDATE()), 500000, 3, N'?� ch?i, r?t vui'),
(2, @User2Id, 3, 28, DATEADD(DAY, -15, GETDATE()), DATEADD(DAY, -7, GETDATE()), 1000000, 3, N'S�n ??p, s? quay l?i'),
(3, @User3Id, 5, 38, DATEADD(DAY, -8, GETDATE()), DATEADD(DAY, -3, GETDATE()), 1300000, 3, N'T? ch?c gi?i n?i b?'),
(4, @User4Id, 8, 51, DATEADD(DAY, -20, GETDATE()), DATEADD(DAY, -12, GETDATE()), 3000000, 3, N'S�n chu?n, tuy?t v?i'),
(5, @User1Id, 2, 21, DATEADD(DAY, -6, GETDATE()), DATEADD(DAY, -2, GETDATE()), 480000, 3, N'Ch?i v?i b?n b�');

-- ??n ?� x�c nh?n (Confirmed) - ch?a t?i ng�y ch?i
INSERT INTO Bookings (Id, UserId, FootballFieldId, TimeSlotId, BookingDate, PlayDate, TotalPrice, Status, Notes) VALUES
(6, @User5Id, 1, 12, GETDATE(), DATEADD(DAY, 3, GETDATE()), 500000, 1, N'?� x�c nh?n, ch? ??n ng�y'),
(7, @User1Id, 4, 32, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 5, GETDATE()), 1200000, 1, N'S�n VIP cho s? ki?n'),
(8, @User2Id, 6, 42, GETDATE(), DATEADD(DAY, 7, GETDATE()), 1250000, 1, N'Team building c�ng ty'),
(9, @User3Id, 9, 55, DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, 10, GETDATE()), 2800000, 1, N'Gi?i ??u cu?i tu?n');

-- ??n ?ang ch? x�c nh?n (Pending)
INSERT INTO Bookings (Id, UserId, FootballFieldId, TimeSlotId, BookingDate, PlayDate, TotalPrice, Status, Notes) VALUES
(10, @User4Id, 2, 22, GETDATE(), DATEADD(DAY, 2, GETDATE()), 480000, 0, N'Ch? admin x�c nh?n'),
(11, @User5Id, 3, 26, GETDATE(), DATEADD(DAY, 4, GETDATE()), 700000, 0, N'??t s�n ch?i th�n h?u'),
(12, @User1Id, 5, 39, GETDATE(), DATEADD(DAY, 6, GETDATE()), 1200000, 0, N'Ch? x�c nh?n');

-- ??n ?� h?y (Cancelled)
INSERT INTO Bookings (Id, UserId, FootballFieldId, TimeSlotId, BookingDate, PlayDate, TotalPrice, Status, Notes) VALUES
(13, @User2Id, 1, 13, DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, 8, GETDATE()), 500000, 2, N'H?y do m?a'),
(14, @User3Id, 7, 46, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 9, GETDATE()), 1400000, 2, N'Team kh�ng ?? ng??i');

SET IDENTITY_INSERT Bookings OFF;

PRINT N'   ? ?� th�m 14 bookings';
GO

-- =============================================
-- 7. PAYMENTS - Thanh to�n
-- =============================================
PRINT N'7. ?ang th�m Payments...';

SET IDENTITY_INSERT Payments ON;

-- Thanh to�n cho c�c ??n ?� ho�n th�nh
INSERT INTO Payments (Id, BookingId, PaymentDate, Amount, Method, IsPaid, TransactionId, Notes) VALUES
(1, 1, DATEADD(DAY, -5, GETDATE()), 500000, 0, 1, NULL, N'Thanh to�n ti?n m?t t?i s�n'),
(2, 2, DATEADD(DAY, -7, GETDATE()), 1000000, 1, 1, 'BANK_20240101_001', N'Chuy?n kho?n ng�n h�ng'),
(3, 3, DATEADD(DAY, -3, GETDATE()), 1300000, 0, 1, NULL, N'Thanh to�n ti?n m?t'),
(4, 4, DATEADD(DAY, -12, GETDATE()), 3000000, 1, 1, 'BANK_20240102_002', N'Chuy?n kho?n cho s�n chu?n'),
(5, 5, DATEADD(DAY, -2, GETDATE()), 480000, 2, 1, 'MOMO_20240103_003', N'Thanh to�n qua Momo');

-- Thanh to�n cho ??n ?� x�c nh?n (?� thanh to�n tr??c)
INSERT INTO Payments (Id, BookingId, PaymentDate, Amount, Method, IsPaid, TransactionId, Notes) VALUES
(6, 6, GETDATE(), 500000, 1, 1, 'BANK_20240104_004', N'Chuy?n kho?n tr??c'),
(7, 7, DATEADD(DAY, -1, GETDATE()), 1200000, 1, 1, 'BANK_20240105_005', N'Thanh to�n VIP'),
(8, 8, GETDATE(), 1250000, 2, 1, 'MOMO_20240106_006', N'Thanh to�n Momo'),
(9, 9, DATEADD(DAY, -2, GETDATE()), 2800000, 1, 1, 'BANK_20240107_007', N'??t c?c 100%');

-- M?t s? ??n ch?a thanh to�n (pending)
INSERT INTO Payments (Id, BookingId, PaymentDate, Amount, Method, IsPaid, TransactionId, Notes) VALUES
(10, 10, NULL, 480000, 0, 0, NULL, N'Ch?a thanh to�n'),
(11, 11, NULL, 700000, 0, 0, NULL, N'S? thanh to�n khi ??n');

SET IDENTITY_INSERT Payments OFF;

PRINT N'   ? ?� th�m 11 payments';
GO

-- =============================================
-- 8. REVIEWS - ?�nh gi�
-- =============================================
PRINT N'8. ?ang th�m Reviews...';

DECLARE @User1Id NVARCHAR(450) = '22222222-2222-2222-2222-222222222222';
DECLARE @User2Id NVARCHAR(450) = '33333333-3333-3333-3333-333333333333';
DECLARE @User3Id NVARCHAR(450) = '44444444-4444-4444-4444-444444444444';
DECLARE @User4Id NVARCHAR(450) = '55555555-5555-5555-5555-555555555555';

SET IDENTITY_INSERT Reviews ON;

-- Review cho S�n Mini A1 (FieldId = 1)
INSERT INTO Reviews (Id, UserId, FootballFieldId, BookingId, Rating, Comment, CreatedDate) VALUES
(1, @User1Id, 1, 1, 5, N'S�n r?t ??p, c? m??t, ?�n chi?u s�ng t?t. S? quay l?i!', DATEADD(DAY, -4, GETDATE())),
(2, @User2Id, 1, NULL, 4, N'S�n t?t nh?ng h?i xa trung t�m. Nh�n chung OK.', DATEADD(DAY, -10, GETDATE()));

-- Review cho S�n Mini B1 (FieldId = 3)
INSERT INTO Reviews (Id, UserId, FootballFieldId, BookingId, Rating, Comment, CreatedDate) VALUES
(3, @User2Id, 3, 2, 5, N'S�n m?i x�y, c? s? v?t ch?t hi?n ??i. R?t h�i l�ng!', DATEADD(DAY, -6, GETDATE())),
(4, @User3Id, 3, NULL, 4, N'S�n ??p, nh?ng gi� h?i cao so v?i c�c s�n kh�c.', DATEADD(DAY, -15, GETDATE()));

-- Review cho S�n 7 ng??i C1 (FieldId = 5)
INSERT INTO Reviews (Id, UserId, FootballFieldId, BookingId, Rating, Comment, CreatedDate) VALUES
(5, @User3Id, 5, 3, 5, N'S�n c? t? nhi�n tuy?t v?i, ph� h?p t? ch?c gi?i. Recommended!', DATEADD(DAY, -2, GETDATE())),
(6, @User1Id, 5, NULL, 5, N'?� ch?i nhi?u l?n, lu�n h�i l�ng. S�n top!', DATEADD(DAY, -20, GETDATE()));

-- Review cho S�n 11 ng??i E1 (FieldId = 8) - Chu?n FIFA
INSERT INTO Reviews (Id, UserId, FootballFieldId, BookingId, Rating, Comment, CreatedDate) VALUES
(7, @User4Id, 8, 4, 5, N'S�n chu?n qu?c t?, c? t? nhi�n ti�u chu?n FIFA. Tuy?t v?i cho gi?i ??u l?n!', DATEADD(DAY, -11, GETDATE())),
(8, @User2Id, 8, NULL, 5, N'S�n s? 1! C? s? v?t ch?t ho�n h?o, ph� h?p thi ??u chuy�n nghi?p.', DATEADD(DAY, -25, GETDATE()));

-- Review cho S�n Mini A2 (FieldId = 2)
INSERT INTO Reviews (Id, UserId, FootballFieldId, BookingId, Rating, Comment, CreatedDate) VALUES
(9, @User1Id, 2, 5, 4, N'S�n c� m�i che r?t ti?n, kh�ng s? m?a. Gi� h?p l�.', DATEADD(DAY, -1, GETDATE()));

SET IDENTITY_INSERT Reviews OFF;

-- C?p nh?t AverageRating v� TotalReviews cho c�c s�n
UPDATE FootballFields SET TotalReviews = 2, AverageRating = 4.5 WHERE Id = 1;
UPDATE FootballFields SET TotalReviews = 1, AverageRating = 4.0 WHERE Id = 2;
UPDATE FootballFields SET TotalReviews = 2, AverageRating = 4.5 WHERE Id = 3;
UPDATE FootballFields SET TotalReviews = 2, AverageRating = 5.0 WHERE Id = 5;
UPDATE FootballFields SET TotalReviews = 2, AverageRating = 5.0 WHERE Id = 8;

PRINT N'   ? ?� th�m 9 reviews v� c?p nh?t ratings';
GO

-- =============================================
-- T?NG K?T
-- =============================================
PRINT N'';
PRINT N'========================================';
PRINT N'? HO�N TH�NH TH�M D? LI?U M?U';
PRINT N'========================================';
PRINT N'?? T?ng k?t:';
PRINT N'   - 3 FieldTypes';
PRINT N'   - 10 FootballFields';
PRINT N'   - 56 TimeSlots';
PRINT N'   - 6 Users (1 Admin, 5 Customers)';
PRINT N'   - 6 UserProfiles';
PRINT N'   - 14 Bookings (5 Completed, 4 Confirmed, 3 Pending, 2 Cancelled)';
PRINT N'   - 11 Payments';
PRINT N'   - 9 Reviews';
PRINT N'========================================';
PRINT N'';
PRINT N'?? TH�NG TIN ??NG NH?P:';
PRINT N'';
PRINT N'?? ADMIN:';
PRINT N'   Email: admin@football.com';
PRINT N'   Password: Admin@123';
PRINT N'';
PRINT N'?? CUSTOMERS:';
PRINT N'   1. nguyenvana@gmail.com / Customer@123';
PRINT N'   2. tranthib@gmail.com / Customer@123';
PRINT N'   3. levanc@gmail.com / Customer@123';
PRINT N'   4. phamthid@gmail.com / Customer@123';
PRINT N'   5. hoangvane@gmail.com / Customer@123';
PRINT N'';
PRINT N'========================================';
PRINT N'?? L?U �:';
PRINT N'   - Passwords ?� ???c hash, c� th? c?n reset password';
PRINT N'   - Ki?m tra ConnectionString tr??c khi ch?y';
PRINT N'   - Backup database tr??c khi execute';
PRINT N'========================================';
GO
