-- Create HRM database if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HRM')
BEGIN
    CREATE DATABASE HRM;
END
GO






