-- Script SQL để copy dữ liệu từ database local sang Docker
-- Chạy script này từ SSMS kết nối đến database local (LAPTOP-HFJN2QHL\MYSQL)
-- Sau đó chạy phần INSERT vào Docker database

-- ============================================
-- PHẦN 1: EXPORT DỮ LIỆU (Chạy trên database local)
-- ============================================

USE HRM;
GO

-- Export Users
SELECT 'INSERT INTO Users (UserID, Username, PasswordHash, Email, FullName, CreatedAt, IsActive) VALUES (' +
       CAST(UserID AS VARCHAR) + ', ''' + 
       REPLACE(Username, '''', '''''') + ''', ''' + 
       REPLACE(PasswordHash, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(Email, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(FullName, '''', ''''''), '') + ''', ''' + 
       CONVERT(VARCHAR, CreatedAt, 120) + ''', ' + 
       CAST(CASE WHEN IsActive = 1 THEN '1' ELSE '0' END AS VARCHAR) + ');'
FROM Users;

-- Export Departments
SELECT 'INSERT INTO Departments (DeptID, DeptName, DeptAbbreviation, ParentID, HeadEmpID, Status) VALUES (' +
       CAST(DeptID AS VARCHAR) + ', ''' + 
       REPLACE(DeptName, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(DeptAbbreviation, '''', ''''''), '') + ''', ' + 
       ISNULL(CAST(ParentID AS VARCHAR), 'NULL') + ', ' + 
       ISNULL(CAST(HeadEmpID AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''');'
FROM Departments;

-- Export Employees
SELECT 'INSERT INTO Employees (EmpID, UserID, EmpNo, FirstName, LastName, DOB, Gender, PhotoUrl, DeptID, Position, ManagerID, HireDate, Status, Email, PhoneNumber, Address, CitizenIdNumber) VALUES (' +
       '''' + CAST(EmpID AS VARCHAR(36)) + ''', ' + 
       ISNULL(CAST(UserID AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(EmpNo, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(FirstName, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(LastName, '''', ''''''), '') + ''', ''' + 
       ISNULL(CONVERT(VARCHAR, DOB, 120), '') + ''', ''' + 
       ISNULL(REPLACE(Gender, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(PhotoUrl, '''', ''''''), '') + ''', ' + 
       ISNULL(CAST(DeptID AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(Position, '''', ''''''), '') + ''', ' + 
       CASE WHEN ManagerID IS NULL THEN 'NULL' ELSE '''' + CAST(ManagerID AS VARCHAR(36)) + '''' END + ', ''' + 
       ISNULL(CONVERT(VARCHAR, HireDate, 120), '') + ''', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Email, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(PhoneNumber, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Address, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(CitizenIdNumber, '''', ''''''), '') + ''');'
FROM Employees;

-- Export Roles
SELECT 'INSERT INTO Roles (RoleId, RoleName, Description, CreatedAt) VALUES (' +
       CAST(RoleId AS VARCHAR) + ', ''' + 
       REPLACE(RoleName, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(Description, '''', ''''''), '') + ''', ''' + 
       CONVERT(VARCHAR, CreatedAt, 120) + ''');'
FROM Roles;

-- Export Permissions
SELECT 'INSERT INTO Permissions (PermissionId, ResourceId, Action, Description) VALUES (' +
       CAST(PermissionId AS VARCHAR) + ', ' + 
       CAST(ResourceId AS VARCHAR) + ', ''' + 
       REPLACE(Action, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(Description, '''', ''''''), '') + ''');'
FROM Permissions;

-- Export UserRoles
SELECT 'INSERT INTO UserRoles (UserID, RoleID) VALUES (' +
       CAST(UserID AS VARCHAR) + ', ' + 
       CAST(RoleID AS VARCHAR) + ');'
FROM UserRoles;

-- Export RolePermissions
SELECT 'INSERT INTO RolePermissions (RoleId, PermissionId) VALUES (' +
       CAST(RoleId AS VARCHAR) + ', ' + 
       CAST(PermissionId AS VARCHAR) + ');'
FROM RolePermissions;

-- Export Attendance
SELECT 'INSERT INTO Attendance (AttID, EmpID, AttDate, CheckIn, CheckOut, TotalWorkingHours, WorkDayEquivalent, Status, Note, CheckedBy, LeaveType, Symbol) VALUES (' +
       CAST(AttID AS VARCHAR) + ', ''' + 
       CAST(EmpID AS VARCHAR(36)) + ''', ''' + 
       CONVERT(VARCHAR, AttDate, 120) + ''', ''' + 
       ISNULL(CONVERT(VARCHAR, CheckIn, 120), '') + ''', ''' + 
       ISNULL(CONVERT(VARCHAR, CheckOut, 120), '') + ''', ' + 
       ISNULL(CAST(TotalWorkingHours AS VARCHAR), 'NULL') + ', ' + 
       ISNULL(CAST(WorkDayEquivalent AS VARCHAR), 'NULL') + ', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Note, '''', ''''''), '') + ''', ' + 
       CASE WHEN CheckedBy IS NULL THEN 'NULL' ELSE '''' + CAST(CheckedBy AS VARCHAR(36)) + '''' END + ', ' + 
       ISNULL(CAST(LeaveType AS VARCHAR), '0') + ', ''' + 
       ISNULL(REPLACE(Symbol, '''', ''''''), '') + ''');'
FROM Attendance;

-- Export Leaves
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
FROM Leaves;

-- Export OvertimeRequests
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
FROM OvertimeRequests;

-- Export HelpDeskTickets
SELECT 'INSERT INTO HelpDeskTickets (TicketID, EmpID, Title, Description, Status, CreatedAt, UpdatedAt, ITHandlerID, PhotoUrl, Comment, Priority, Rating) VALUES (' +
       CAST(TicketID AS VARCHAR) + ', ''' + 
       CAST(EmpID AS VARCHAR(36)) + ''', ''' + 
       REPLACE(Title, '''', '''''') + ''', ''' + 
       ISNULL(REPLACE(Description, '''', ''''''), '') + ''', ''' + 
       ISNULL(REPLACE(Status, '''', ''''''), '') + ''', ''' + 
       ISNULL(CONVERT(VARCHAR, CreatedAt, 120), '') + ''', ' + 
       CASE WHEN UpdatedAt IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR, UpdatedAt, 120) + '''' END + ', ' + 
       CASE WHEN ITHandlerID IS NULL THEN 'NULL' ELSE '''' + CAST(ITHandlerID AS VARCHAR(36)) + '''' END + ', ' + 
       CASE WHEN PhotoUrl IS NULL THEN 'NULL' ELSE '''' + REPLACE(PhotoUrl, '''', '''''') + '''' END + ', ' + 
       CASE WHEN Comment IS NULL THEN 'NULL' ELSE '''' + REPLACE(Comment, '''', '''''') + '''' END + ', ' + 
       ISNULL(CAST(Priority AS VARCHAR), 'NULL') + ', ' + 
       ISNULL(CAST(Rating AS VARCHAR), 'NULL') + ');'
FROM HelpDeskTickets;

-- ============================================
-- PHẦN 2: IMPORT DỮ LIỆU (Chạy trên Docker database)
-- ============================================
-- Copy các câu lệnh INSERT từ phần 1 và chạy trên Docker database
-- Kết nối đến: localhost,1433 với user: sa, password: YourStrong@Passw0rd

GO





