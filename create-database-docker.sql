-- ============================================
-- Script tạo Database HRM cho Docker SQL Server
-- ============================================
-- Script này được tạo từ script SSMS, đã được tối ưu cho Docker
-- ============================================
-- Thông tin kết nối:
-- Server: localhost,1433 (hoặc sqlserver,1433 trong Docker network)
-- Username: sa
-- Password: YourStrong@Passw0rd
-- ============================================

USE [master]
GO

-- Tạo database HRM (không chỉ định đường dẫn file cụ thể - Docker sẽ tự quản lý)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HRM')
BEGIN
    CREATE DATABASE [HRM]
    PRINT 'Database HRM đã được tạo thành công!';
END
ELSE
BEGIN
    PRINT 'Database HRM đã tồn tại.';
END
GO

-- Cấu hình database
ALTER DATABASE [HRM] SET COMPATIBILITY_LEVEL = 150
GO

IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
BEGIN
    EXEC [HRM].[dbo].[sp_fulltext_database] @action = 'enable'
END
GO

ALTER DATABASE [HRM] SET ANSI_NULL_DEFAULT OFF
GO
ALTER DATABASE [HRM] SET ANSI_NULLS OFF
GO
ALTER DATABASE [HRM] SET ANSI_PADDING OFF
GO
ALTER DATABASE [HRM] SET ANSI_WARNINGS OFF
GO
ALTER DATABASE [HRM] SET ARITHABORT OFF
GO
ALTER DATABASE [HRM] SET AUTO_CLOSE OFF
GO
ALTER DATABASE [HRM] SET AUTO_SHRINK OFF
GO
ALTER DATABASE [HRM] SET AUTO_UPDATE_STATISTICS ON
GO
ALTER DATABASE [HRM] SET CURSOR_CLOSE_ON_COMMIT OFF
GO
ALTER DATABASE [HRM] SET CURSOR_DEFAULT GLOBAL
GO
ALTER DATABASE [HRM] SET CONCAT_NULL_YIELDS_NULL OFF
GO
ALTER DATABASE [HRM] SET NUMERIC_ROUNDABORT OFF
GO
ALTER DATABASE [HRM] SET QUOTED_IDENTIFIER OFF
GO
ALTER DATABASE [HRM] SET RECURSIVE_TRIGGERS OFF
GO
ALTER DATABASE [HRM] SET ENABLE_BROKER
GO
ALTER DATABASE [HRM] SET AUTO_UPDATE_STATISTICS_ASYNC OFF
GO
ALTER DATABASE [HRM] SET DATE_CORRELATION_OPTIMIZATION OFF
GO
ALTER DATABASE [HRM] SET TRUSTWORTHY OFF
GO
ALTER DATABASE [HRM] SET ALLOW_SNAPSHOT_ISOLATION OFF
GO
ALTER DATABASE [HRM] SET PARAMETERIZATION SIMPLE
GO
ALTER DATABASE [HRM] SET READ_COMMITTED_SNAPSHOT ON
GO
ALTER DATABASE [HRM] SET HONOR_BROKER_PRIORITY OFF
GO
ALTER DATABASE [HRM] SET RECOVERY FULL
GO
ALTER DATABASE [HRM] SET MULTI_USER
GO
ALTER DATABASE [HRM] SET PAGE_VERIFY CHECKSUM
GO
ALTER DATABASE [HRM] SET DB_CHAINING OFF
GO
ALTER DATABASE [HRM] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF )
GO
ALTER DATABASE [HRM] SET TARGET_RECOVERY_TIME = 60 SECONDS
GO
ALTER DATABASE [HRM] SET DELAYED_DURABILITY = DISABLED
GO
ALTER DATABASE [HRM] SET ACCELERATED_DATABASE_RECOVERY = OFF
GO
EXEC sys.sp_db_vardecimal_storage_format N'HRM', N'ON'
GO
ALTER DATABASE [HRM] SET QUERY_STORE = OFF
GO

USE [HRM]
GO

-- ============================================
-- LƯU Ý QUAN TRỌNG:
-- ============================================
-- Script này chỉ tạo DATABASE. 
-- Để tạo các bảng (tables), bạn có 2 lựa chọn:
--
-- 1. Chạy Entity Framework Migrations (KHUYẾN NGHỊ):
--    docker run --rm --network hrms_solution_hrms-network \
--      -v "C:\Users\PC\Downloads\HRMS_Solution:/workspace" \
--      -w /workspace/SEP490_G161_Fall2025_HRMS \
--      -e ConnectionStrings__MyCnn="Server=sqlserver,1433;Database=HRM;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;" \
--      mcr.microsoft.com/dotnet/sdk:8.0 bash -c \
--      "dotnet tool install --global dotnet-ef --version 9.0.0 && /root/.dotnet/tools/dotnet-ef database update"
--
-- 2. Hoặc chạy phần CREATE TABLE từ script SSMS của bạn (nếu bạn muốn giữ dữ liệu hiện tại)
--    Nhưng cần đảm bảo bảng __EFMigrationsHistory được tạo và có đúng migration history
-- ============================================

PRINT '✓ Database HRM đã được cấu hình thành công!';
PRINT '';
PRINT '📝 Bước tiếp theo: Chạy Entity Framework migrations để tạo các bảng.';
GO





