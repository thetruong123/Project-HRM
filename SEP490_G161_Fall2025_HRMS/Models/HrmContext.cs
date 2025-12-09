using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Helpers.Models;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class HrmContext : DbContext
{
    private readonly ICurrentUserService _currentUserService;
    public HrmContext(DbContextOptions<HrmContext> options, ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }
    public virtual DbSet<EmployeeRaw> EmployeeRaws { get; set; }


    public virtual DbSet<HelpDeskLog> HelpDeskLogs { get; set; }

    public virtual DbSet<HelpDeskTicket> HelpDeskTickets { get; set; }


    public virtual DbSet<Leaf> Leaves { get; set; }

    public virtual DbSet<OvertimeRecord> OvertimeRecords { get; set; }

    public virtual DbSet<OvertimeRequest> OvertimeRequests { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<Payslip> Payslips { get; set; }

    public virtual DbSet<Holidays> Holidays { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }



    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<Resource> Resources { get; set; }

    public virtual DbSet<Training> Trainings { get; set; }

    public virtual DbSet<TrainingParticipant> TrainingParticipants { get; set; }
    public virtual DbSet<Group> Group { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Notifications> Notifications { get; set; }
    public virtual DbSet<AdvanceRequest> AdvanceRequests { get; set; } = null!;
    public virtual DbSet<Advance> Advances { get; set; } = null!;
    public virtual DbSet<Salary> Salaries { get; set; } = null!;
    public virtual DbSet<Allowance> Allowances { get; set; } = null!;
    public DbSet<EmployeeSummaryWorkUnit> EmployeeSummaryWorkUnits { get; set; }
    public DbSet<DepartmentSummaryWorkUnit> DepartmentSummaryWorkUnits { get; set; }
    public DbSet<EmployeeCertification> EmployeeCertifications { get; set; }
    public DbSet<EmployeeCertificationRaw> EmployeeCertificationRaws{ get; set; }
    public DbSet<EmployeeProfileRaw> EmployeeProfileRaws { get; set; }

    public virtual DbSet<NotificationReceiver> NotificationReceivers { get; set; } = null!;





    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttId).HasName("PK__Attendan__29E012C04128E105");

            entity.ToTable("Attendance");

            entity.Property(e => e.AttId).HasColumnName("AttID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.CheckedById).HasColumnName("CheckedBy");
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TotalWorkingHours);
            entity.Property(e => e.WorkDayEquivalent);

            entity.HasOne(d => d.Emp).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__Attendanc__EmpID__3F466844");
            entity.HasOne(d => d.CheckedBy)
                .WithMany()
                .HasForeignKey(d => d.CheckedById)
                .HasConstraintName("FK__Attendance__CheckedBy");
        });
        modelBuilder.Entity<Notifications>(entity =>
        {
            entity.HasKey(e => e.NotiId).HasName("PK__Notifications");

            entity.Property(e => e.Content).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.CreateAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(n => n.Sender)
                .WithMany(e => e.NotificationsSent)
                .HasForeignKey(n => n.SenderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Notifications_Sender");

            entity.HasOne(n => n.Receiver)
                .WithMany(e => e.NotificationsReceived)
                .HasForeignKey(n => n.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Notifications_Receiver");

            entity.HasOne(n => n.Department)
                .WithMany(d => d.Notifications)
                .HasForeignKey(n => n.DeptId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Notifications_Department");
        });
        modelBuilder.Entity<AuditLog>(entity =>
        {
            // 1. Đặt tên bảng (nếu muốn giữ tên bảng là AuditLog như cũ)
            entity.ToTable("AuditLog");

            // 2. Khóa chính (Sửa từ LogId -> Id)
            entity.HasKey(e => e.Id);

            // 3. Cấu hình các cột chi tiết
            entity.Property(e => e.Id)
                .UseIdentityColumn(); // Tự động tăng (Identity 1,1)

            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsRequired();

            // Thay thế cột Entity cũ bằng TableName
            entity.Property(e => e.TableName)
                .HasMaxLength(100)
                .IsRequired();

            // EntityId giờ là String để lưu được mọi loại ID
            entity.Property(e => e.EntityId)
                .HasMaxLength(100)
                .IsRequired()
                .HasColumnName("EntityID"); // Giữ convention tên cột viết hoa

            // Các trường lưu JSON (tự động mapping vào nvarchar(max))
            entity.Property(e => e.OldValues).IsUnicode(true);
            entity.Property(e => e.NewValues).IsUnicode(true);
            entity.Property(e => e.AffectedColumns).IsUnicode(true);

            // Thông tin truy vết
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .IsUnicode(false); // IP thì không cần Unicode

            entity.Property(e => e.UserAgent)
                .IsUnicode(true); // UserAgent có thể dài, để nvarchar(max) là an toàn nhất

            entity.Property(e => e.UserId)
                .HasColumnName("UserID");

            // 4. Cấu hình Khóa ngoại (Relationship)
            entity.HasOne(d => d.User)
                .WithMany(p => p.AuditLogs) // Bên Model User nhớ phải có: public virtual ICollection<AuditLog> AuditLogs { get; set; }
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull) // QUAN TRỌNG: Nếu xóa User, Log vẫn phải còn (UserId thành null), không được xóa mất Log.
                .HasConstraintName("FK_AuditLog_User");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__Departme__0148818EA57E45C9");

            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.HeadEmpId).HasColumnName("HeadEmpID");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");

            entity.HasOne(d => d.HeadEmp).WithMany(p => p.Departments)
                .HasForeignKey(d => d.HeadEmpId)
                .HasConstraintName("FK_Departments_Head");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK__Departmen__Paren__35BCFE0A");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("PK__Employee__AF2DBA794C6E310A");

            entity.HasIndex(e => e.EmpNo, "UQ__Employee__AF2D66D23D165940").IsUnique();

            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.EmpNo).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.ManagerId).HasColumnName("ManagerID");
            entity.Property(e => e.Position).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.HasOne(e => e.Salary)
                 .WithMany(s => s.Employees)
                 .HasForeignKey(e => e.SalaryId)
                 .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Allowance)
                .WithMany(a => a.Employees)
                .HasForeignKey(e => e.AllowanceId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.Dept).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK__Employees__DeptI__3A81B327");

            entity.HasOne(d => d.Manager).WithMany(p => p.InverseManager)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK__Employees__Manag__3B75D760");

            entity.HasOne(d => d.User).WithMany(p => p.Employees)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Employees__UserI__398D8EEE");
        });
        modelBuilder.Entity<EmployeeProfileRaw>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Emp)
                  .WithMany(emp => emp.ProfileRawRequests)
                  .HasForeignKey(e => e.EmpId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Reviewer)
                  .WithMany()
                  .HasForeignKey(e => e.ReviewerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<EmployeeCertificationRaw>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Emp)
                  .WithMany(emp => emp.CertificationRawRequests)
                  .HasForeignKey(e => e.EmpId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Reviewer)
                  .WithMany()
                  .HasForeignKey(e => e.ReviewerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<HelpDeskLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__HelpDesk__5E5499A8BDF8EF76");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NewStatus).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.OldStatus).HasMaxLength(50);
            entity.Property(e => e.TicketId).HasColumnName("TicketID");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.HelpDeskLogs)
                .HasForeignKey(d => d.ChangedBy)
                .HasConstraintName("FK__HelpDeskL__Chang__797309D9");

            entity.HasOne(d => d.Ticket).WithMany(p => p.HelpDeskLogs)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK__HelpDeskL__Ticke__787EE5A0");
        });

        modelBuilder.Entity<HelpDeskTicket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PK__HelpDesk__712CC627E721C739");

            entity.Property(e => e.TicketId).HasColumnName("TicketID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.IthandlerId).HasColumnName("ITHandlerID");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Submitted");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Emp).WithMany(p => p.HelpDeskTicketEmps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__HelpDeskT__EmpID__72C60C4A");

            entity.HasOne(d => d.Ithandler).WithMany(p => p.HelpDeskTicketIthandlers)
                .HasForeignKey(d => d.IthandlerId)
                .HasConstraintName("FK__HelpDeskT__ITHan__75A278F5");
        });


        modelBuilder.Entity<Leaf>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__Leaves__796DB9791D1390FF");

            entity.Property(e => e.LeaveId).HasColumnName("LeaveID");
            entity.Property(e => e.ApproverId).HasColumnName("ApproverID");
            entity.Property(e => e.Days).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DecidedAt).HasColumnType("datetime");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.RequestedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.Approver).WithMany(p => p.LeafApprovers)
                .HasForeignKey(d => d.ApproverId)
                .HasConstraintName("FK__Leaves__Approver__4316F928");

            entity.HasOne(d => d.Emp).WithMany(p => p.LeafEmps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__Leaves__EmpID__4222D4EF");
        });

        modelBuilder.Entity<OvertimeRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Overtime__FBDF78C9C9688673");

            entity.Property(e => e.RecordId).HasColumnName("RecordID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Hours).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Otdate).HasColumnName("OTDate");
            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");
            entity.Property(e => e.Rate).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Emp).WithMany(p => p.OvertimeRecords)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__OvertimeR__EmpID__6EF57B66");

            entity.HasOne(d => d.Payroll).WithMany(p => p.OvertimeRecords)
                .HasForeignKey(d => d.PayrollId)
                .HasConstraintName("FK__OvertimeR__Payro__6FE99F9F");
        });

        modelBuilder.Entity<OvertimeRequest>(entity =>
        {
            entity.HasKey(e => e.Otid).HasName("PK__Overtime__A934AF24BC19454E");

            entity.Property(e => e.Otid).HasColumnName("OTID");
            entity.Property(e => e.ApprovedAt).HasColumnType("datetime");
            entity.Property(e => e.ApproverId).HasColumnName("ApproverID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Otdate).HasColumnName("OTDate");
            entity.Property(e => e.Reason).HasMaxLength(255);
            entity.Property(e => e.RequestDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Approver).WithMany(p => p.OvertimeRequestApprovers)
                .HasForeignKey(d => d.ApproverId)
                .HasConstraintName("FK__OvertimeR__Appro__6C190EBB");

            entity.HasOne(d => d.Emp).WithMany(p => p.OvertimeRequestEmps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__OvertimeR__EmpID__693CA210");
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.HasKey(e => e.PayrollId).HasName("PK__Payrolls__99DFC692F45C5CB3");

            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Gross).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Net).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Tax).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Emp).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__Payrolls__EmpID__46E78A0C");
        });

        modelBuilder.Entity<Payslip>(entity =>
        {
            entity.HasKey(e => e.PayslipId).HasName("PK__Payslips__6EDC7142A6FDBB09");

            entity.Property(e => e.PayslipId).HasColumnName("PayslipID");
            entity.Property(e => e.FilePath).HasMaxLength(255);
            entity.Property(e => e.IssuedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");

            entity.HasOne(d => d.Payroll).WithMany(p => p.Payslips)
                .HasForeignKey(d => d.PayrollId)
                .HasConstraintName("FK__Payslips__Payrol__4AB81AF0");
        });



        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId);
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.HasIndex(e => new { e.ResourceId, e.Action }).IsUnique();

            entity.HasOne(d => d.Resource)
                .WithMany(p => p.Permissions)
                .HasForeignKey(d => d.ResourceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Resource>(entity =>
        {
            entity.HasKey(e => e.ResourceId);
            entity.Property(e => e.ResourceName).HasMaxLength(100);
        });



        modelBuilder.Entity<Role>()
            .HasMany(d => d.Permissions)
            .WithMany(p => p.Roles)
            .UsingEntity<Dictionary<string, object>>(
                "RolePermission",
                r => r.HasOne<Permission>().WithMany()
                    .HasForeignKey("PermissionId")
                    .OnDelete(DeleteBehavior.Cascade),
                l => l.HasOne<Role>().WithMany()
                    .HasForeignKey("RoleId")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("RoleId", "PermissionId");
                    j.ToTable("RolePermissions");
                });

        modelBuilder.Entity<Training>(entity =>
        {
            entity.HasKey(e => e.TrainingId).HasName("PK__Training__E8D71DE2CD623912");

            entity.Property(e => e.TrainingId).HasColumnName("TrainingID");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<TrainingParticipant>(entity =>
        {
            entity.HasKey(e => new { e.TrainingId, e.EmpId }).HasName("PK__Training__6225C645CC683EA3");

            entity.Property(e => e.TrainingId).HasColumnName("TrainingID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Emp).WithMany(p => p.TrainingParticipants)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TrainingP__EmpID__5165187F");

            entity.HasOne(d => d.Training).WithMany(p => p.TrainingParticipants)
                .HasForeignKey(d => d.TrainingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TrainingP__Train__5070F446");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC9C46B5BE");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E49571AACF").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UserRoles__RoleI__2F10007B"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UserRoles__UserI__2E1BDC42"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("PK__UserRole__AF27604FC7C0A76F");
                        j.ToTable("UserRoles");
                        j.IndexerProperty<int>("UserId").HasColumnName("UserID");
                        j.IndexerProperty<int>("RoleId").HasColumnName("RoleID");
                    });
        });
        modelBuilder.Entity<Advance>(entity =>
        {
            entity.HasKey(e => e.AdvanceId);

            entity.HasOne(e => e.Sender)
                .WithMany(emp => emp.SentAdvances)
                .HasForeignKey(e => e.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Receiver)
                .WithMany(emp => emp.ReceivedAdvances)
                .HasForeignKey(e => e.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<AdvanceRequest>(entity =>
        {
            entity.HasKey(e => e.AdvanceRequestId);

            entity.HasOne(e => e.Sender)
                .WithMany(emp => emp.AdvanceRequests)
                .HasForeignKey(e => e.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Salary>(entity =>
        {
            entity.HasKey(e => e.SalaryId);

            entity.Property(e => e.BaseSalary)
                .HasColumnType("decimal(18,2)");
        });
        modelBuilder.Entity<Allowance>(entity =>
        {
            entity.HasKey(e => e.AllowanceId);

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)");
        });
        modelBuilder.Entity<Holidays>(entity =>
        {
            entity.HasKey(e => e.HolidaysId).HasName("PK__Holidays__5B4C5C8F3D2E2C2F");
            entity.Property(e => e.HolidaysId).HasColumnName("HolidaysID");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Date).HasColumnType("date");
            entity.Property(e => e.Description).HasMaxLength(500);
        });
        // EmployeeSummaryWorkUnit
        modelBuilder.Entity<EmployeeSummaryWorkUnit>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Emp)
                  .WithMany(e => e.EmployeeSummaryWorkUnits)
                  .HasForeignKey(x => x.EmpId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.CheckedBy)
                  .WithMany()
                  .HasForeignKey(x => x.CheckedById)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.Dept)
                  .WithMany(d => d.EmployeeSummaryWorkUnits)
                  .HasForeignKey(x => x.DeptId)
                  .IsRequired(false) // nullable nếu muốn optional
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // DepartmentSummaryWorkUnit
        modelBuilder.Entity<DepartmentSummaryWorkUnit>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Dept)
                  .WithMany(d => d.DepartmentSummaryWorkUnits)
                  .HasForeignKey(x => x.DeptId)
                  .IsRequired() // non-nullable
                  .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<EmployeeCertification>(entity =>
        {
            entity.ToTable("EmployeeCertification");

            entity.HasKey(e => e.Id)
                  .HasName("PK_EmployeeCertification");

            entity.Property(e => e.CertificationName).HasMaxLength(200);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.IssuingOrganization).HasMaxLength(200);

            entity.HasOne(e => e.Emp)
                  .WithMany(e => e.EmployeeCertifications)
                  .HasForeignKey(e => e.EmpId)
                  .OnDelete(DeleteBehavior.Cascade)
                  .HasConstraintName("FK_EmployeeCertification_Employee");
        });

        modelBuilder.Entity<NotificationReceiver>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.ReadAt).IsRequired(false);

            entity.HasOne(nr => nr.Notification)
                .WithMany(n => n.NotificationReceivers) // cần thêm ICollection trong Notifications
                .HasForeignKey(nr => nr.NotiId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(nr => nr.Receiver)
                .WithMany() // hoặc thêm ICollection<NotificationReceiver> trong Employee nếu muốn
                .HasForeignKey(nr => nr.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<EmployeeRaw>(entity =>
        {
            entity.ToTable("EmployeeRaw");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd(); // tự tăng Identity

            entity.Property(e => e.EmpNo).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.CitizenIdNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(255);
        });

        modelBuilder.Entity<OvertimeRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Overtime__FBDF78C9C9688673");

            entity.Property(e => e.RecordId).HasColumnName("RecordID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Hours).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Otdate).HasColumnName("OTDate");
            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");
            entity.Property(e => e.Rate).HasColumnType("decimal(5, 2)");

            // Quan hệ với nhân viên làm OT
            entity.HasOne(d => d.Emp).WithMany(p => p.OvertimeRecords)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__OvertimeR__EmpID__6EF57B66");

            // Quan hệ với Approver (hiện đang thiếu)
            entity.HasOne(d => d.Approver)
                  .WithMany() // Employee không cần collection OvertimeApproved
                  .HasForeignKey(d => d.ApproveId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ với Payroll
            entity.HasOne(d => d.Payroll).WithMany(p => p.OvertimeRecords)
                .HasForeignKey(d => d.PayrollId)
                .HasConstraintName("FK__OvertimeR__Payro__6FE99F9F");
        });
        modelBuilder.Entity<OvertimeRecord>()
    .HasOne(o => o.Updater)      // navigation property
    .WithMany()                   // Employee có thể update nhiều record
    .HasForeignKey(o => o.UpdatedBy)
    .OnDelete(DeleteBehavior.Restrict); // tránh xóa cascade

        OnModelCreatingPartial(modelBuilder);

    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    //=======Hàm xử lý logic ghi log========//
    private List<AuditEntry> OnBeforeSaveChanges(string userId)
    {
        ChangeTracker.DetectChanges();
        var auditEntries = new List<AuditEntry>();

        foreach (var entry in ChangeTracker.Entries())
        {
            // Bỏ qua nếu là bảng AuditLog hoặc không có thay đổi, hoặc Detached
            if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                continue;

            var auditEntry = new AuditEntry(entry);
            auditEntry.TableName = entry.Entity.GetType().Name; // Lấy tên bảng
            auditEntry.UserId = userId;
            auditEntry.IpAddress = _currentUserService.IpAddress;
            auditEntry.UserAgent = _currentUserService.UserAgent;

            // --- [SỬA LẠI]: Đưa đoạn xác định Action ra ngoài vòng lặp Property ---
            // Lý do: Action thuộc về Entity, không phải thuộc về từng cột. 
            // Đặt ở đây để chắc chắn Action luôn có dữ liệu (Insert/Update/Delete).
            switch (entry.State)
            {
                case EntityState.Added:
                    auditEntry.Action = "Create";
                    break;
                case EntityState.Deleted:
                    auditEntry.Action = "Delete";
                    break;
                case EntityState.Modified:
                    auditEntry.Action = "Update";
                    break;
            }
            // ---------------------------------------------------------------------

            auditEntries.Add(auditEntry);

            foreach (var property in entry.Properties)
            {
                if (property.IsTemporary)
                {
                    // Giá trị tạm (ví dụ ID tự tăng chưa sinh ra), lưu lại để xử lý sau
                    auditEntry.TemporaryProperties.Add(property);
                    continue;
                }

                string propertyName = property.Metadata.Name;
                if (property.Metadata.IsPrimaryKey())
                {
                    auditEntry.KeyValues[propertyName] = property.CurrentValue;
                    continue;
                }

                // --- [SỬA LẠI]: Trong vòng lặp này chỉ lấy giá trị (Values) ---
                switch (entry.State)
                {
                    case EntityState.Added:
                        auditEntry.NewValues[propertyName] = property.CurrentValue;
                        // Đã xóa dòng auditEntry.Action = "Create"; (Vì đã gán ở trên)
                        break;

                    case EntityState.Deleted:
                        auditEntry.OldValues[propertyName] = property.OriginalValue;
                        // Đã xóa dòng auditEntry.Action = "Delete";
                        break;

                    case EntityState.Modified:
                        if (property.IsModified)
                        {
                            auditEntry.ChangedColumns.Add(propertyName);
                            auditEntry.OldValues[propertyName] = property.OriginalValue;
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                            // Đã xóa dòng auditEntry.Action = "Update";
                        }
                        break;
                }
            }
        }
        return auditEntries;
    }
    //==========Override SaveChangesAsync==========//
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Lấy UserId hiện tại
        var userId = _currentUserService.UserId;

        // B1: Chuẩn bị log trước khi lưu
        var auditEntries = OnBeforeSaveChanges(userId);

        // B2: Lưu dữ liệu chính vào DB
        var result = await base.SaveChangesAsync(cancellationToken);

        // B3: Xử lý Log sau khi đã có ID (với trường hợp Insert)
        if (auditEntries != null && auditEntries.Count > 0)
        {
            await OnAfterSaveChanges(auditEntries);
        }

        return result;
    }

    private async Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
    {
        // Bắt lỗi chặt ở đây để xem có ngoại lệ nào bị ẩn không
        try
        {
            foreach (var auditEntry in auditEntries)
            {
                foreach (var prop in auditEntry.TemporaryProperties)
                {
                    if (prop.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                    else
                    {
                        auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                }

                // --- DEBUG POINT 1: Kiểm tra đối tượng trước khi Add ---
                var logEntity = auditEntry.ToAudit();

                // Ép buộc trạng thái là Added để chắc chắn EF nhận diện
                Entry(logEntity).State = EntityState.Added;
                // Hoặc dùng: AuditLogs.Add(logEntity);
            }

            // --- DEBUG POINT 2: Hứng kết quả lưu ---
            // result = Số dòng bị ảnh hưởng. Nếu > 0 là thành công.
            int logResult = await base.SaveChangesAsync();

            if (logResult == 0)
            {
                // Nếu chạy vào đây nghĩa là EF Core không thấy có gì để lưu!
                System.Diagnostics.Debug.WriteLine("CẢNH BÁO: logResult = 0. Không có lệnh Insert nào được gửi đi.");
            }
        }
        catch (Exception ex)
        {
            // --- DEBUG POINT 3: Xem lỗi thật sự là gì ---
            // Đặt Breakpoint ở dòng dưới này
            var errorMessage = ex.Message;
            if (ex.InnerException != null)
            {
                var innerMessage = ex.InnerException.Message;
            }
            throw; // Ném lỗi ra để dừng chương trình
        }
    }
}
