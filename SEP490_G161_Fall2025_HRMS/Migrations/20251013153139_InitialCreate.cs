using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Group",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Group", x => x.GroupId);
                });

            migrationBuilder.CreateTable(
                name: "KPIs",
                columns: table => new
                {
                    KPIID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TargetType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__KPIs__72E692819E07266E", x => x.KPIID);
                });

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    ResourceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ResourceType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResourcePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.ResourceId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Trainings",
                columns: table => new
                {
                    TrainingID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Training__E8D71DE2CD623912", x => x.TrainingID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__1788CCAC9C46B5BE", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.PermissionId);
                    table.ForeignKey(
                        name: "FK_Permissions_Resources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "Resources",
                        principalColumn: "ResourceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GroupRole",
                columns: table => new
                {
                    GroupsGroupId = table.Column<int>(type: "int", nullable: false),
                    RolesRoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupRole", x => new { x.GroupsGroupId, x.RolesRoleId });
                    table.ForeignKey(
                        name: "FK_GroupRole_Group_GroupsGroupId",
                        column: x => x.GroupsGroupId,
                        principalTable: "Group",
                        principalColumn: "GroupId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupRole_Roles_RolesRoleId",
                        column: x => x.RolesRoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    LogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Entity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EntityID = table.Column<int>(type: "int", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Detail = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__AuditLog__5E5499A811B218BB", x => x.LogID);
                    table.ForeignKey(
                        name: "FK__AuditLogs__UserI__5AEE82B9",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "GroupUser",
                columns: table => new
                {
                    GroupsGroupId = table.Column<int>(type: "int", nullable: false),
                    UsersUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupUser", x => new { x.GroupsGroupId, x.UsersUserId });
                    table.ForeignKey(
                        name: "FK_GroupUser_Group_GroupsGroupId",
                        column: x => x.GroupsGroupId,
                        principalTable: "Group",
                        principalColumn: "GroupId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupUser_Users_UsersUserId",
                        column: x => x.UsersUserId,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UserRole__AF27604FC7C0A76F", x => new { x.UserID, x.RoleID });
                    table.ForeignKey(
                        name: "FK__UserRoles__RoleI__2F10007B",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleId");
                    table.ForeignKey(
                        name: "FK__UserRoles__UserI__2E1BDC42",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "PermissionId");
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "Attendance",
                columns: table => new
                {
                    AttID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    AttDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CheckIn = table.Column<TimeOnly>(type: "time", nullable: true),
                    CheckOut = table.Column<TimeOnly>(type: "time", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Attendan__29E012C04128E105", x => x.AttID);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DeptID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ParentID = table.Column<int>(type: "int", nullable: true),
                    HeadEmpID = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Departme__0148818EA57E45C9", x => x.DeptID);
                    table.ForeignKey(
                        name: "FK__Departmen__Paren__35BCFE0A",
                        column: x => x.ParentID,
                        principalTable: "Departments",
                        principalColumn: "DeptID");
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmpID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    EmpNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DOB = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DeptID = table.Column<int>(type: "int", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ManagerID = table.Column<int>(type: "int", nullable: true),
                    HireDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Employee__AF2DBA794C6E310A", x => x.EmpID);
                    table.ForeignKey(
                        name: "FK__Employees__DeptI__3A81B327",
                        column: x => x.DeptID,
                        principalTable: "Departments",
                        principalColumn: "DeptID");
                    table.ForeignKey(
                        name: "FK__Employees__Manag__3B75D760",
                        column: x => x.ManagerID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__Employees__UserI__398D8EEE",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeKPIs",
                columns: table => new
                {
                    EmpID = table.Column<int>(type: "int", nullable: false),
                    KPIID = table.Column<int>(type: "int", nullable: false),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Target = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Achieved = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReviewedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Employee__ACB4657B9C166F3B", x => new { x.EmpID, x.KPIID, x.PeriodStart, x.PeriodEnd });
                    table.ForeignKey(
                        name: "FK__EmployeeK__EmpID__5629CD9C",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__EmployeeK__KPIID__571DF1D5",
                        column: x => x.KPIID,
                        principalTable: "KPIs",
                        principalColumn: "KPIID");
                    table.ForeignKey(
                        name: "FK__EmployeeK__Revie__5812160E",
                        column: x => x.ReviewedBy,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "HelpDeskTickets",
                columns: table => new
                {
                    TicketID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "Submitted"),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    ITHandlerID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HelpDesk__712CC627E721C739", x => x.TicketID);
                    table.ForeignKey(
                        name: "FK__HelpDeskT__EmpID__72C60C4A",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__HelpDeskT__ITHan__75A278F5",
                        column: x => x.ITHandlerID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "Leaves",
                columns: table => new
                {
                    LeaveID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Days = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ApproverID = table.Column<int>(type: "int", nullable: true),
                    RequestedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    DecidedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Leaves__796DB9791D1390FF", x => x.LeaveID);
                    table.ForeignKey(
                        name: "FK__Leaves__Approver__4316F928",
                        column: x => x.ApproverID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__Leaves__EmpID__4222D4EF",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "OvertimeRequests",
                columns: table => new
                {
                    OTID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    RequestDate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    OTDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Hours = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "Pending"),
                    ApproverID = table.Column<int>(type: "int", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Overtime__A934AF24BC19454E", x => x.OTID);
                    table.ForeignKey(
                        name: "FK__OvertimeR__Appro__6C190EBB",
                        column: x => x.ApproverID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__OvertimeR__EmpID__693CA210",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "Payrolls",
                columns: table => new
                {
                    PayrollID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: true),
                    PeriodEnd = table.Column<DateOnly>(type: "date", nullable: true),
                    Gross = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Net = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payrolls__99DFC692F45C5CB3", x => x.PayrollID);
                    table.ForeignKey(
                        name: "FK__Payrolls__EmpID__46E78A0C",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "Penalties",
                columns: table => new
                {
                    PenaltyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PenaltyDate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Penaltie__567E06E7E03F748A", x => x.PenaltyID);
                    table.ForeignKey(
                        name: "FK__Penalties__Appro__04E4BC85",
                        column: x => x.ApprovedBy,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__Penalties__EmpID__02FC7413",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "Rewards",
                columns: table => new
                {
                    RewardID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RewardDate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Rewards__8250159947F9D3D7", x => x.RewardID);
                    table.ForeignKey(
                        name: "FK__Rewards__Approve__7F2BE32F",
                        column: x => x.ApprovedBy,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__Rewards__EmpID__7D439ABD",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "TrainingParticipants",
                columns: table => new
                {
                    TrainingID = table.Column<int>(type: "int", nullable: false),
                    EmpID = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Score = table.Column<decimal>(type: "decimal(5,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Training__6225C645CC683EA3", x => new { x.TrainingID, x.EmpID });
                    table.ForeignKey(
                        name: "FK__TrainingP__EmpID__5165187F",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__TrainingP__Train__5070F446",
                        column: x => x.TrainingID,
                        principalTable: "Trainings",
                        principalColumn: "TrainingID");
                });

            migrationBuilder.CreateTable(
                name: "HelpDeskLogs",
                columns: table => new
                {
                    LogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketID = table.Column<int>(type: "int", nullable: true),
                    ChangedBy = table.Column<int>(type: "int", nullable: true),
                    OldStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HelpDesk__5E5499A8BDF8EF76", x => x.LogID);
                    table.ForeignKey(
                        name: "FK__HelpDeskL__Chang__797309D9",
                        column: x => x.ChangedBy,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__HelpDeskL__Ticke__787EE5A0",
                        column: x => x.TicketID,
                        principalTable: "HelpDeskTickets",
                        principalColumn: "TicketID");
                });

            migrationBuilder.CreateTable(
                name: "OvertimeRecords",
                columns: table => new
                {
                    RecordID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpID = table.Column<int>(type: "int", nullable: true),
                    OTDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Hours = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PayrollID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Overtime__FBDF78C9C9688673", x => x.RecordID);
                    table.ForeignKey(
                        name: "FK__OvertimeR__EmpID__6EF57B66",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__OvertimeR__Payro__6FE99F9F",
                        column: x => x.PayrollID,
                        principalTable: "Payrolls",
                        principalColumn: "PayrollID");
                });

            migrationBuilder.CreateTable(
                name: "Payslips",
                columns: table => new
                {
                    PayslipID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PayrollID = table.Column<int>(type: "int", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IssuedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payslips__6EDC7142A6FDBB09", x => x.PayslipID);
                    table.ForeignKey(
                        name: "FK__Payslips__Payrol__4AB81AF0",
                        column: x => x.PayrollID,
                        principalTable: "Payrolls",
                        principalColumn: "PayrollID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_EmpID",
                table: "Attendance",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserID",
                table: "AuditLogs",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_HeadEmpID",
                table: "Departments",
                column: "HeadEmpID");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_ParentID",
                table: "Departments",
                column: "ParentID");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeKPIs_KPIID",
                table: "EmployeeKPIs",
                column: "KPIID");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeKPIs_ReviewedBy",
                table: "EmployeeKPIs",
                column: "ReviewedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DeptID",
                table: "Employees",
                column: "DeptID");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ManagerID",
                table: "Employees",
                column: "ManagerID");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserID",
                table: "Employees",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "UQ__Employee__AF2D66D23D165940",
                table: "Employees",
                column: "EmpNo",
                unique: true,
                filter: "[EmpNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GroupRole_RolesRoleId",
                table: "GroupRole",
                column: "RolesRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupUser_UsersUserId",
                table: "GroupUser",
                column: "UsersUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HelpDeskLogs_ChangedBy",
                table: "HelpDeskLogs",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_HelpDeskLogs_TicketID",
                table: "HelpDeskLogs",
                column: "TicketID");

            migrationBuilder.CreateIndex(
                name: "IX_HelpDeskTickets_EmpID",
                table: "HelpDeskTickets",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_HelpDeskTickets_ITHandlerID",
                table: "HelpDeskTickets",
                column: "ITHandlerID");

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_ApproverID",
                table: "Leaves",
                column: "ApproverID");

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_EmpID",
                table: "Leaves",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRecords_EmpID",
                table: "OvertimeRecords",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRecords_PayrollID",
                table: "OvertimeRecords",
                column: "PayrollID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRequests_ApproverID",
                table: "OvertimeRequests",
                column: "ApproverID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRequests_EmpID",
                table: "OvertimeRequests",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_EmpID",
                table: "Payrolls",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_Payslips_PayrollID",
                table: "Payslips",
                column: "PayrollID");

            migrationBuilder.CreateIndex(
                name: "IX_Penalties_ApprovedBy",
                table: "Penalties",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Penalties_EmpID",
                table: "Penalties",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_ResourceId_Action",
                table: "Permissions",
                columns: new[] { "ResourceId", "Action" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rewards_ApprovedBy",
                table: "Rewards",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Rewards_EmpID",
                table: "Rewards",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingParticipants_EmpID",
                table: "TrainingParticipants",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleID",
                table: "UserRoles",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "UQ__Users__536C85E49571AACF",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK__Attendanc__EmpID__3F466844",
                table: "Attendance",
                column: "EmpID",
                principalTable: "Employees",
                principalColumn: "EmpID");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Head",
                table: "Departments",
                column: "HeadEmpID",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Head",
                table: "Departments");

            migrationBuilder.DropTable(
                name: "Attendance");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "EmployeeKPIs");

            migrationBuilder.DropTable(
                name: "GroupRole");

            migrationBuilder.DropTable(
                name: "GroupUser");

            migrationBuilder.DropTable(
                name: "HelpDeskLogs");

            migrationBuilder.DropTable(
                name: "Leaves");

            migrationBuilder.DropTable(
                name: "OvertimeRecords");

            migrationBuilder.DropTable(
                name: "OvertimeRequests");

            migrationBuilder.DropTable(
                name: "Payslips");

            migrationBuilder.DropTable(
                name: "Penalties");

            migrationBuilder.DropTable(
                name: "Rewards");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "TrainingParticipants");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "KPIs");

            migrationBuilder.DropTable(
                name: "Group");

            migrationBuilder.DropTable(
                name: "HelpDeskTickets");

            migrationBuilder.DropTable(
                name: "Payrolls");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Trainings");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Resources");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
