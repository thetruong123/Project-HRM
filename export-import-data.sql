-- Script to export data from local database and import to Docker
-- Run this script in SSMS connected to LOCAL database (LAPTOP-HFJN2QHL\MYSQL)
-- Then run the generated INSERT statements on Docker database (localhost,1433)

-- ============================================
-- PART 1: EXPORT DATA (Run on LOCAL database)
-- ============================================

USE HRM;
GO

PRINT '=== Exporting data from local database ===';
GO

-- Export Users
PRINT 'Exporting Users...';
SELECT 'SET IDENTITY_INSERT Users ON;' UNION ALL
SELECT 'INSERT INTO Users (UserID, Username, PasswordHash, Email, FullName, CreatedAt, IsActive) VALUES (' +
       CAST(UserID AS VARCHAR) + ', ''' + 
       REPLACE(Username, '''', '''''') + ''', ''' + 
       REPLACE(PasswordHash, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(Email, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(FullName, '''', ''''''), '') + ''', ''' + 
       CONVERT(VARCHAR, CreatedAt, 120) + ''', ' + 
       CAST(CASE WHEN IsActive = 1 THEN '1' ELSE '0' END AS VARCHAR) + ');'
FROM Users
UNION ALL
SELECT 'SET IDENTITY_INSERT Users OFF;';
GO

-- Export Departments
PRINT 'Exporting Departments...';
SELECT 'SET IDENTITY_INSERT Departments ON;' UNION ALL
SELECT 'INSERT INTO Departments (DeptID, DeptName, DeptAbbreviation, ParentID, HeadEmpID, Status) VALUES (' +
       CAST(DeptID AS VARCHAR) + ', ''' + 
       REPLACE(DeptName, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(DeptAbbreviation, '''', ''''''), '') + ''', ' + 
       ISNULL(CAST(ParentID AS VARCHAR), 'NULL') + ', ' + 
       CASE WHEN HeadEmpID IS NULL THEN 'NULL' ELSE '''' + CAST(HeadEmpID AS VARCHAR(36)) + '''' END + ', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''');'
FROM Departments
UNION ALL
SELECT 'SET IDENTITY_INSERT Departments OFF;';
GO

-- Export Employees
PRINT 'Exporting Employees...';
SELECT 'SET IDENTITY_INSERT Employees OFF;' UNION ALL
SELECT 'INSERT INTO Employees (EmpID, UserID, EmpNo, FirstName, LastName, DOB, Gender, PhotoUrl, DeptID, Position, ManagerID, HireDate, Status, Email, PhoneNumber, Address, CitizenIdNumber) VALUES (' +
       '''' + CAST(EmpID AS VARCHAR(36)) + ''', ' + 
       ISNULL(CAST(UserID AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(EmpNo, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(FirstName, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(LastName, '''', ''''''), '') + ''', ' + 
       CASE WHEN DOB IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR, DOB, 120) + '''' END + ', ''' + 
       ISNULL(REPLACE(Gender, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(PhotoUrl, '''', ''''''), '') + ''', ' + 
       ISNULL(CAST(DeptID AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(Position, '''', ''''''), '') + ''', ' + 
       CASE WHEN ManagerID IS NULL THEN 'NULL' ELSE '''' + CAST(ManagerID AS VARCHAR(36)) + '''' END + ', ' + 
       CASE WHEN HireDate IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR, HireDate, 120) + '''' END + ', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Email, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(PhoneNumber, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Address, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(CitizenIdNumber, '''', ''''''), '') + ''');'
FROM Employees;
GO

-- Export Roles
PRINT 'Exporting Roles...';
SELECT 'SET IDENTITY_INSERT Roles ON;' UNION ALL
SELECT 'INSERT INTO Roles (RoleId, RoleName, Description, CreatedAt) VALUES (' +
       CAST(RoleId AS VARCHAR) + ', ''' + 
       REPLACE(RoleName, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(Description, '''', ''''''), '') + ''', ''' + 
       CONVERT(VARCHAR, CreatedAt, 120) + ''');'
FROM Roles
UNION ALL
SELECT 'SET IDENTITY_INSERT Roles OFF;';
GO

-- Export Permissions
PRINT 'Exporting Permissions...';
SELECT 'SET IDENTITY_INSERT Permissions ON;' UNION ALL
SELECT 'INSERT INTO Permissions (PermissionId, ResourceId, Action, Description) VALUES (' +
       CAST(PermissionId AS VARCHAR) + ', ' + 
       CAST(ResourceId AS VARCHAR) + ', ''' + 
       REPLACE(Action, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(Description, '''', ''''''), '') + ''');'
FROM Permissions
UNION ALL
SELECT 'SET IDENTITY_INSERT Permissions OFF;';
GO

-- Export UserRoles
PRINT 'Exporting UserRoles...';
SELECT 'INSERT INTO UserRoles (UserID, RoleID) VALUES (' +
       CAST(UserID AS VARCHAR) + ', ' + 
       CAST(RoleID AS VARCHAR) + ');'
FROM UserRoles;
GO

-- Export RolePermissions
PRINT 'Exporting RolePermissions...';
SELECT 'INSERT INTO RolePermissions (RoleId, PermissionId) VALUES (' +
       CAST(RoleId AS VARCHAR) + ', ' + 
       CAST(PermissionId AS VARCHAR) + ');'
FROM RolePermissions;
GO

-- Export Attendance
PRINT 'Exporting Attendance...';
SELECT 'SET IDENTITY_INSERT Attendance ON;' UNION ALL
SELECT 'INSERT INTO Attendance (AttID, EmpID, AttDate, CheckIn, CheckOut, TotalWorkingHours, WorkDayEquivalent, Status, Note, CheckedBy, LeaveType, Symbol) VALUES (' +
       CAST(AttID AS VARCHAR) + ', ''' + 
       CAST(EmpID AS VARCHAR(36)) + ''', ''' + 
       CONVERT(VARCHAR, AttDate, 120) + ''', ' + 
       CASE WHEN CheckIn IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR, CheckIn, 120) + '''' END + ', ' + 
       CASE WHEN CheckOut IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR, CheckOut, 120) + '''' END + ', ' + 
       ISNULL(CAST(TotalWorkingHours AS VARCHAR), 'NULL') + ', ' + 
       ISNULL(CAST(WorkDayEquivalent AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Note, '''', ''''''), '') + ''', ' + 
       CASE WHEN CheckedBy IS NULL THEN 'NULL' ELSE '''' + CAST(CheckedBy AS VARCHAR(36)) + '''' END + ', ' + 
       ISNULL(CAST(LeaveType AS VARCHAR), '0') + ', ''' + 
       ISNULL(REPLACE(Symbol, '''', ''''''), '') + ''');'
FROM Attendance
UNION ALL
SELECT 'SET IDENTITY_INSERT Attendance OFF;';
GO

-- Export Leaves
PRINT 'Exporting Leaves...';
SELECT 'SET IDENTITY_INSERT Leaves ON;' UNION ALL
SELECT 'INSERT INTO Leaves (LeaveID, EmpID, Type, StartDate, EndDate, Days, Status, ApproverID, RequestedAt, DecidedAt, RejectReason) VALUES (' +
       CAST(LeaveID AS VARCHAR) + ', ''' + 
       CAST(EmpID AS VARCHAR(36)) + ''', ''' + 
       ISNULL(REPLACE(Type, '''', ''''''), '') + ''', ''' + 
       ISNULL(CONVERT(VARCHAR, StartDate, 120), '') + ''', ''' + 
       ISNULL(CONVERT(VARCHAR, EndDate, 120), '') + ''', ' + 
       ISNULL(CAST(Days AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''', ' + 
       CASE WHEN ApproverID IS NULL THEN 'NULL' ELSE '''' + CAST(ApproverID AS VARCHAR(36)) + '''' END + ', ''' + 
       ISNULL(CONVERT(VARCHAR, RequestedAt, 120), '') + ''', ' + 
       CASE WHEN DecidedAt IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR, DecidedAt, 120) + '''' END + ', ' + 
       CASE WHEN RejectReason IS NULL THEN 'NULL' ELSE '''' + REPLACE(RejectReason, '''', '''''') + '''' END + ');'
FROM Leaves
UNION ALL
SELECT 'SET IDENTITY_INSERT Leaves OFF;';
GO

-- Export OvertimeRequests
PRINT 'Exporting OvertimeRequests...';
SELECT 'SET IDENTITY_INSERT OvertimeRequests ON;' UNION ALL
SELECT 'INSERT INTO OvertimeRequests (OTID, EmpID, RequestDate, OTDate, Hours, Reason, Status, ApproverID, ApprovedAt, RejectReason) VALUES (' +
       CAST(OTID AS VARCHAR) + ', ''' + 
       CAST(EmpID AS VARCHAR(36)) + ''', ''' + 
       ISNULL(CONVERT(VARCHAR, RequestDate, 120), '') + ''', ''' + 
       CONVERT(VARCHAR, OTDate, 120) + ''', ' + 
       CAST(Hours AS VARCHAR) + ', ''' + 
       ISNULL(REPLACE(Reason, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''', ' + 
       CASE WHEN ApproverID IS NULL THEN 'NULL' ELSE '''' + CAST(ApproverID AS VARCHAR(36)) + '''' END + ', ' + 
       CASE WHEN ApprovedAt IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR, ApprovedAt, 120) + '''' END + ', ' + 
       CASE WHEN RejectReason IS NULL THEN 'NULL' ELSE '''' + REPLACE(RejectReason, '''', '''''') + '''' END + ');'
FROM OvertimeRequests
UNION ALL
SELECT 'SET IDENTITY_INSERT OvertimeRequests OFF;';
GO

PRINT '=== Export completed! ===';
PRINT 'Copy the INSERT statements above and run them on Docker database (localhost,1433)';
GO





