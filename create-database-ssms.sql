-- ============================================
-- Script tạo Database HRM cho SSMS
-- ============================================
-- Thông tin kết nối:
-- Server: localhost,1433
-- Username: sa
-- Password: YourStrong@Passw0rd
-- ============================================

-- Tạo database HRM nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HRM')
BEGIN
    CREATE DATABASE HRM;
    PRINT '✓ Database HRM đã được tạo thành công!';
END
ELSE
BEGIN
    PRINT '⚠ Database HRM đã tồn tại.';
END
GO

-- Chuyển sang database HRM
USE HRM;
GO

PRINT '✓ Đã chuyển sang database HRM.';
PRINT '';
PRINT '📝 Lưu ý: Sau khi tạo database, bạn cần chạy Entity Framework migrations';
PRINT '   để tạo các bảng và cấu trúc database.';
PRINT '';
PRINT '   Sử dụng lệnh:';
PRINT '   dotnet ef database update';
GO





