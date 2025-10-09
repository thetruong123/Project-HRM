using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class HrmContext : DbContext
{
    public HrmContext()
    {
    }

    public HrmContext(DbContextOptions<HrmContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeKpi> EmployeeKpis { get; set; }

    public virtual DbSet<HelpDeskLog> HelpDeskLogs { get; set; }

    public virtual DbSet<HelpDeskTicket> HelpDeskTickets { get; set; }

    public virtual DbSet<Kpi> Kpis { get; set; }

    public virtual DbSet<Leaf> Leaves { get; set; }

    public virtual DbSet<OvertimeRecord> OvertimeRecords { get; set; }

    public virtual DbSet<OvertimeRequest> OvertimeRequests { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<Payslip> Payslips { get; set; }

    public virtual DbSet<Penalty> Penalties { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Reward> Rewards { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Training> Trainings { get; set; }

    public virtual DbSet<TrainingParticipant> TrainingParticipants { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttId).HasName("PK__Attendan__29E012C04128E105");

            entity.ToTable("Attendance");

            entity.Property(e => e.AttId).HasColumnName("AttID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Emp).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__Attendanc__EmpID__3F466844");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__AuditLog__5E5499A811B218BB");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.Entity).HasMaxLength(100);
            entity.Property(e => e.EntityId).HasColumnName("EntityID");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__AuditLogs__UserI__5AEE82B9");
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

        modelBuilder.Entity<EmployeeKpi>(entity =>
        {
            entity.HasKey(e => new { e.EmpId, e.Kpiid, e.PeriodStart, e.PeriodEnd }).HasName("PK__Employee__ACB4657B9C166F3B");

            entity.ToTable("EmployeeKPIs");

            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Kpiid).HasColumnName("KPIID");
            entity.Property(e => e.Achieved).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Target).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmployeeKpiEmps)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeK__EmpID__5629CD9C");

            entity.HasOne(d => d.Kpi).WithMany(p => p.EmployeeKpis)
                .HasForeignKey(d => d.Kpiid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeK__KPIID__571DF1D5");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.EmployeeKpiReviewedByNavigations)
                .HasForeignKey(d => d.ReviewedBy)
                .HasConstraintName("FK__EmployeeK__Revie__5812160E");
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

        modelBuilder.Entity<Kpi>(entity =>
        {
            entity.HasKey(e => e.Kpiid).HasName("PK__KPIs__72E692819E07266E");

            entity.ToTable("KPIs");

            entity.Property(e => e.Kpiid).HasColumnName("KPIID");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.TargetType).HasMaxLength(100);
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
            entity.Property(e => e.Hours).HasColumnType("decimal(5, 2)");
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

        modelBuilder.Entity<Penalty>(entity =>
        {
            entity.HasKey(e => e.PenaltyId).HasName("PK__Penaltie__567E06E7E03F748A");

            entity.Property(e => e.PenaltyId).HasColumnName("PenaltyID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.PenaltyDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PenaltyApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK__Penalties__Appro__04E4BC85");

            entity.HasOne(d => d.Emp).WithMany(p => p.PenaltyEmps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__Penalties__EmpID__02FC7413");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PK__Permissi__EFA6FB0F82DC4379");

            entity.HasIndex(e => e.Code, "UQ__Permissi__A25C5AA702D58675").IsUnique();

            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<Reward>(entity =>
        {
            entity.HasKey(e => e.RewardId).HasName("PK__Rewards__8250159947F9D3D7");

            entity.Property(e => e.RewardId).HasColumnName("RewardID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.RewardDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.RewardApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK__Rewards__Approve__7F2BE32F");

            entity.HasOne(d => d.Emp).WithMany(p => p.RewardEmps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__Rewards__EmpID__7D439ABD");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3AE24DC5B3");

            entity.HasIndex(e => e.Name, "UQ__Roles__737584F60D6558F5").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasMany(d => d.Permissions).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "RolePermission",
                    r => r.HasOne<Permission>().WithMany()
                        .HasForeignKey("PermissionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__RolePermi__Permi__32E0915F"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__RolePermi__RoleI__31EC6D26"),
                    j =>
                    {
                        j.HasKey("RoleId", "PermissionId").HasName("PK__RolePerm__6400A18A2D3E5C19");
                        j.ToTable("RolePermissions");
                        j.IndexerProperty<int>("RoleId").HasColumnName("RoleID");
                        j.IndexerProperty<int>("PermissionId").HasColumnName("PermissionID");
                    });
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

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
