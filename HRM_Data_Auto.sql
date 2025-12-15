USE [HRM];
GO

PRINT 'Starting data import...';
GO

-- ========================================
-- Table: Attendance
-- ========================================
DELETE FROM [Attendance];
GO

SET IDENTITY_INSERT [Attendance] ON;
GO
INSERT INTO [Attendance] ([AttID], [EmpID], [AttDate], [CheckIn], [CheckOut], [Status], [Note], [CheckedBy], [TotalWorkingHours], [WorkDayEquivalent], [LeaveType], [Symbol], [(12])
SELECT [AttID], [EmpID], [AttDate], [CheckIn], [CheckOut], [Status], [Note], [CheckedBy], [TotalWorkingHours], [WorkDayEquivalent], [LeaveType], [Symbol], [(12] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Attendance]');
SET IDENTITY_INSERT [Attendance] OFF;
GO

-- ========================================
-- Table: AuditLog
-- ========================================
DELETE FROM [AuditLog];
GO

SET IDENTITY_INSERT [AuditLog] ON;
GO
INSERT INTO [AuditLog] ([UserID], [Action], [EntityID], [Timestamp], [Id], [AffectedColumns], [IpAddress], [NewValues], [OldValues], [TableName], [UserAgent], [(11])
SELECT [UserID], [Action], [EntityID], [Timestamp], [Id], [AffectedColumns], [IpAddress], [NewValues], [OldValues], [TableName], [UserAgent], [(11] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [AuditLog]');
SET IDENTITY_INSERT [AuditLog] OFF;
GO

-- ========================================
-- Table: Departments
-- ========================================
DELETE FROM [Departments];
GO

SET IDENTITY_INSERT [Departments] ON;
GO
INSERT INTO [Departments] ([DeptID], [Name], [Abbreviation], [ParentID], [HeadEmpID], [Status], [(6])
SELECT [DeptID], [Name], [Abbreviation], [ParentID], [HeadEmpID], [Status], [(6] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Departments]');
SET IDENTITY_INSERT [Departments] OFF;
GO

-- ========================================
-- Table: DepartmentSummaryWorkUnits
-- ========================================
DELETE FROM [DepartmentSummaryWorkUnits];
GO

SET IDENTITY_INSERT [DepartmentSummaryWorkUnits] ON;
GO
INSERT INTO [DepartmentSummaryWorkUnits] ([Id], [DeptId], [Year], [Month], [TotalWorkUnits], [AcceptedByDirector], [IsLocked], [Status], [(8])
SELECT [Id], [DeptId], [Year], [Month], [TotalWorkUnits], [AcceptedByDirector], [IsLocked], [Status], [(8] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [DepartmentSummaryWorkUnits]');
SET IDENTITY_INSERT [DepartmentSummaryWorkUnits] OFF;
GO

-- ========================================
-- Table: EmployeeCertification
-- ========================================
DELETE FROM [EmployeeCertification];
GO

SET IDENTITY_INSERT [EmployeeCertification] ON;
GO
INSERT INTO [EmployeeCertification] ([Id], [EmpId], [CertificationName], [Type], [IssuingOrganization], [IssueDate], [ExpirationDate], [Description], [CredentialUrl], [CreatedAt], [(10])
SELECT [Id], [EmpId], [CertificationName], [Type], [IssuingOrganization], [IssueDate], [ExpirationDate], [Description], [CredentialUrl], [CreatedAt], [(10] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [EmployeeCertification]');
SET IDENTITY_INSERT [EmployeeCertification] OFF;
GO

-- ========================================
-- Table: EmployeeCertificationRaws
-- ========================================
DELETE FROM [EmployeeCertificationRaws];
GO

SET IDENTITY_INSERT [EmployeeCertificationRaws] ON;
GO
INSERT INTO [EmployeeCertificationRaws] ([Id], [EmpId], [ReviewerId], [CertificationName], [Type], [IssuingOrganization], [IssueDate], [ExpirationDate], [Description], [CredentialUrl], [Action], [CreatedAt], [UpdatedAt], [Status], [ReviewComment], [IsLocked], [TargetCertificationId], [(17])
SELECT [Id], [EmpId], [ReviewerId], [CertificationName], [Type], [IssuingOrganization], [IssueDate], [ExpirationDate], [Description], [CredentialUrl], [Action], [CreatedAt], [UpdatedAt], [Status], [ReviewComment], [IsLocked], [TargetCertificationId], [(17] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [EmployeeCertificationRaws]');
SET IDENTITY_INSERT [EmployeeCertificationRaws] OFF;
GO

-- ========================================
-- Table: EmployeeProfileRaws
-- ========================================
DELETE FROM [EmployeeProfileRaws];
GO

SET IDENTITY_INSERT [EmployeeProfileRaws] ON;
GO
INSERT INTO [EmployeeProfileRaws] ([Id], [EmpId], [ReviewerId], [FirstName], [LastName], [Dob], [CitizenIdNumber], [Address], [PhoneNumber], [Email], [Gender], [Status], [ReviewComment], [CreatedAt], [UpdatedAt], [IsLocked], [EducationLevel], [Ethnicity], [HealthStatus], [Major], [NativePlace], [Religion], [TrainingType], [(23])
SELECT [Id], [EmpId], [ReviewerId], [FirstName], [LastName], [Dob], [CitizenIdNumber], [Address], [PhoneNumber], [Email], [Gender], [Status], [ReviewComment], [CreatedAt], [UpdatedAt], [IsLocked], [EducationLevel], [Ethnicity], [HealthStatus], [Major], [NativePlace], [Religion], [TrainingType], [(23] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [EmployeeProfileRaws]');
SET IDENTITY_INSERT [EmployeeProfileRaws] OFF;
GO

-- ========================================
-- Table: EmployeeRaw
-- ========================================
DELETE FROM [EmployeeRaw];
GO

SET IDENTITY_INSERT [EmployeeRaw] ON;
GO
INSERT INTO [EmployeeRaw] ([Id], [EmpNo], [FirstName], [LastName], [Dob], [Gender], [CitizenIdNumber], [Address], [PhoneNumber], [Email], [DeptId], [CitizenIdIssueDate], [CitizenIdIssuePlace], [CurrentAddress], [EducationLevel], [Ethnicity], [HealthStatus], [Major], [NativePlace], [PartyEntryDate], [Religion], [TrainingType], [UnionEntryDate], [(23])
SELECT [Id], [EmpNo], [FirstName], [LastName], [Dob], [Gender], [CitizenIdNumber], [Address], [PhoneNumber], [Email], [DeptId], [CitizenIdIssueDate], [CitizenIdIssuePlace], [CurrentAddress], [EducationLevel], [Ethnicity], [HealthStatus], [Major], [NativePlace], [PartyEntryDate], [Religion], [TrainingType], [UnionEntryDate], [(23] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [EmployeeRaw]');
SET IDENTITY_INSERT [EmployeeRaw] OFF;
GO

-- ========================================
-- Table: Employees
-- ========================================
DELETE FROM [Employees];
GO

INSERT INTO [Employees] ([EmpID], [UserID], [EmpNo], [FirstName], [LastName], [DOB], [Gender], [PhotoUrl], [FaceEmbedding], [DeptID], [Position], [ManagerID], [HireDate], [Status], [CitizenIdNumber], [AllowanceId], [SalaryId], [remainingLeaveDays], [Address], [Email], [PhoneNumber], [EducationLevel], [Ethnicity], [HealthStatus], [Major], [NativePlace], [Religion], [TrainingType], [CitizenIdIssueDate], [CitizenIdIssuePlace], [PartyEntryDate], [PermanentAddress], [UnionEntryDate], [(33])
SELECT [EmpID], [UserID], [EmpNo], [FirstName], [LastName], [DOB], [Gender], [PhotoUrl], [FaceEmbedding], [DeptID], [Position], [ManagerID], [HireDate], [Status], [CitizenIdNumber], [AllowanceId], [SalaryId], [remainingLeaveDays], [Address], [Email], [PhoneNumber], [EducationLevel], [Ethnicity], [HealthStatus], [Major], [NativePlace], [Religion], [TrainingType], [CitizenIdIssueDate], [CitizenIdIssuePlace], [PartyEntryDate], [PermanentAddress], [UnionEntryDate], [(33] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Employees]');
GO

-- ========================================
-- Table: EmployeeSummaryWorkUnits
-- ========================================
DELETE FROM [EmployeeSummaryWorkUnits];
GO

SET IDENTITY_INSERT [EmployeeSummaryWorkUnits] ON;
GO
INSERT INTO [EmployeeSummaryWorkUnits] ([Id], [EmpId], [Year], [Month], [TotalWorkUnits], [AcceptedByManager], [AcceptedByDirector], [CheckedById], [DeptId], [isLocked], [isSubmitted], [(11])
SELECT [Id], [EmpId], [Year], [Month], [TotalWorkUnits], [AcceptedByManager], [AcceptedByDirector], [CheckedById], [DeptId], [isLocked], [isSubmitted], [(11] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [EmployeeSummaryWorkUnits]');
SET IDENTITY_INSERT [EmployeeSummaryWorkUnits] OFF;
GO

-- ========================================
-- Table: Group
-- ========================================
DELETE FROM [Group];
GO

SET IDENTITY_INSERT [Group] ON;
GO
INSERT INTO [Group] ([GroupId], [Name], [Description], [(3])
SELECT [GroupId], [Name], [Description], [(3] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Group]');
SET IDENTITY_INSERT [Group] OFF;
GO

-- ========================================
-- Table: HelpDeskLogs
-- ========================================
DELETE FROM [HelpDeskLogs];
GO

SET IDENTITY_INSERT [HelpDeskLogs] ON;
GO
INSERT INTO [HelpDeskLogs] ([LogID], [TicketID], [ChangedBy], [OldStatus], [NewStatus], [ChangedAt], [Note], [(7])
SELECT [LogID], [TicketID], [ChangedBy], [OldStatus], [NewStatus], [ChangedAt], [Note], [(7] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [HelpDeskLogs]');
SET IDENTITY_INSERT [HelpDeskLogs] OFF;
GO

-- ========================================
-- Table: HelpDeskTickets
-- ========================================
DELETE FROM [HelpDeskTickets];
GO

SET IDENTITY_INSERT [HelpDeskTickets] ON;
GO
INSERT INTO [HelpDeskTickets] ([TicketID], [EmpID], [Title], [Description], [Status], [CreatedAt], [UpdatedAt], [ITHandlerID], [PhotoUrl], [Comment], [Priority], [Rating], [(12])
SELECT [TicketID], [EmpID], [Title], [Description], [Status], [CreatedAt], [UpdatedAt], [ITHandlerID], [PhotoUrl], [Comment], [Priority], [Rating], [(12] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [HelpDeskTickets]');
SET IDENTITY_INSERT [HelpDeskTickets] OFF;
GO

-- ========================================
-- Table: Holidays
-- ========================================
DELETE FROM [Holidays];
GO

SET IDENTITY_INSERT [Holidays] ON;
GO
INSERT INTO [Holidays] ([HolidaysID], [Name], [Date], [Description], [(4])
SELECT [HolidaysID], [Name], [Date], [Description], [(4] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Holidays]');
SET IDENTITY_INSERT [Holidays] OFF;
GO

-- ========================================
-- Table: Leaves
-- ========================================
DELETE FROM [Leaves];
GO

SET IDENTITY_INSERT [Leaves] ON;
GO
INSERT INTO [Leaves] ([LeaveID], [EmpID], [Type], [StartDate], [EndDate], [Days], [Status], [ApproverID], [RequestedAt], [DecidedAt], [RejectReason], [(11])
SELECT [LeaveID], [EmpID], [Type], [StartDate], [EndDate], [Days], [Status], [ApproverID], [RequestedAt], [DecidedAt], [RejectReason], [(11] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Leaves]');
SET IDENTITY_INSERT [Leaves] OFF;
GO

-- ========================================
-- Table: NotificationReceivers
-- ========================================
DELETE FROM [NotificationReceivers];
GO

SET IDENTITY_INSERT [NotificationReceivers] ON;
GO
INSERT INTO [NotificationReceivers] ([Id], [NotiId], [ReceiverId], [IsRead], [ReadAt], [EmployeeEmpId], [(6])
SELECT [Id], [NotiId], [ReceiverId], [IsRead], [ReadAt], [EmployeeEmpId], [(6] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [NotificationReceivers]');
SET IDENTITY_INSERT [NotificationReceivers] OFF;
GO

-- ========================================
-- Table: Notifications
-- ========================================
DELETE FROM [Notifications];
GO

SET IDENTITY_INSERT [Notifications] ON;
GO
INSERT INTO [Notifications] ([NotiId], [SenderId], [ReceiverId], [DeptId], [Content], [Description], [CreateAt], [UpdateAt], [StartDate], [EndDate], [Prority], [Status], [(12])
SELECT [NotiId], [SenderId], [ReceiverId], [DeptId], [Content], [Description], [CreateAt], [UpdateAt], [StartDate], [EndDate], [Prority], [Status], [(12] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Notifications]');
SET IDENTITY_INSERT [Notifications] OFF;
GO

-- ========================================
-- Table: OvertimeRecords
-- ========================================
DELETE FROM [OvertimeRecords];
GO

SET IDENTITY_INSERT [OvertimeRecords] ON;
GO
INSERT INTO [OvertimeRecords] ([RecordID], [EmpID], [OTDate], [Hours], [Rate], [Amount], [PayrollID], [ApproveId], [Reason], [UpdatedAt], [UpdatedBy], [(11])
SELECT [RecordID], [EmpID], [OTDate], [Hours], [Rate], [Amount], [PayrollID], [ApproveId], [Reason], [UpdatedAt], [UpdatedBy], [(11] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [OvertimeRecords]');
SET IDENTITY_INSERT [OvertimeRecords] OFF;
GO

-- ========================================
-- Table: OvertimeRequests
-- ========================================
DELETE FROM [OvertimeRequests];
GO

SET IDENTITY_INSERT [OvertimeRequests] ON;
GO
INSERT INTO [OvertimeRequests] ([OTID], [EmpID], [RequestDate], [OTDate], [Reason], [Status], [ApproverID], [ApprovedAt], [RejectReason], [(9])
SELECT [OTID], [EmpID], [RequestDate], [OTDate], [Reason], [Status], [ApproverID], [ApprovedAt], [RejectReason], [(9] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [OvertimeRequests]');
SET IDENTITY_INSERT [OvertimeRequests] OFF;
GO

-- ========================================
-- Table: Permissions
-- ========================================
DELETE FROM [Permissions];
GO

SET IDENTITY_INSERT [Permissions] ON;
GO
INSERT INTO [Permissions] ([PermissionId], [ResourceId], [Action], [(3])
SELECT [PermissionId], [ResourceId], [Action], [(3] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Permissions]');
SET IDENTITY_INSERT [Permissions] OFF;
GO

-- ========================================
-- Table: Resources
-- ========================================
DELETE FROM [Resources];
GO

SET IDENTITY_INSERT [Resources] ON;
GO
INSERT INTO [Resources] ([ResourceId], [ResourceName], [ResourceType], [ResourcePath], [Description], [(5])
SELECT [ResourceId], [ResourceName], [ResourceType], [ResourcePath], [Description], [(5] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Resources]');
SET IDENTITY_INSERT [Resources] OFF;
GO

-- ========================================
-- Table: RolePermissions
-- ========================================
DELETE FROM [RolePermissions];
GO

INSERT INTO [RolePermissions] ([RoleId], [PermissionId], [(2])
SELECT [RoleId], [PermissionId], [(2] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [RolePermissions]');
GO

-- ========================================
-- Table: Roles
-- ========================================
DELETE FROM [Roles];
GO

SET IDENTITY_INSERT [Roles] ON;
GO
INSERT INTO [Roles] ([RoleId], [Name], [Description], [(3])
SELECT [RoleId], [Name], [Description], [(3] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Roles]');
SET IDENTITY_INSERT [Roles] OFF;
GO

-- ========================================
-- Table: TrainingParticipants
-- ========================================
DELETE FROM [TrainingParticipants];
GO

INSERT INTO [TrainingParticipants] ([TrainingID], [EmpID], [Status], [Score], [(4])
SELECT [TrainingID], [EmpID], [Status], [Score], [(4] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [TrainingParticipants]');
GO

-- ========================================
-- Table: Trainings
-- ========================================
DELETE FROM [Trainings];
GO

SET IDENTITY_INSERT [Trainings] ON;
GO
INSERT INTO [Trainings] ([TrainingID], [Title], [Description], [StartDate], [EndDate], [Location], [(6])
SELECT [TrainingID], [Title], [Description], [StartDate], [EndDate], [Location], [(6] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Trainings]');
SET IDENTITY_INSERT [Trainings] OFF;
GO

-- ========================================
-- Table: UserRoles
-- ========================================
DELETE FROM [UserRoles];
GO

INSERT INTO [UserRoles] ([UserID], [RoleID], [(2])
SELECT [UserID], [RoleID], [(2] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [UserRoles]');
GO

-- ========================================
-- Table: Users
-- ========================================
DELETE FROM [Users];
GO

SET IDENTITY_INSERT [Users] ON;
GO
INSERT INTO [Users] ([UserID], [Username], [PasswordHash], [Email], [Status], [CreatedAt], [(6])
SELECT [UserID], [Username], [PasswordHash], [Email], [Status], [CreatedAt], [(6] FROM OPENROWSET('SQLNCLI',
    'Server=LAPTOP-HFJN2QHL\MYSQL;Database=HRM;UID=sa;PWD=12345',
    'SELECT * FROM [Users]');
SET IDENTITY_INSERT [Users] OFF;
GO

PRINT 'Data import completed!';
GO
