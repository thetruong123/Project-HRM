using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Employee
{
    public Guid EmpId { get; set; }

    public int? UserId { get; set; }
    public int? SalaryId { get; set; }
    public int? AllowanceId { get; set; }

    public string? EmpNo { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public DateOnly? Dob { get; set; }
    public string? CitizenIdNumber { get; set; } // CCCD
    public DateOnly? CitizenIdIssueDate { get; set; } // Ngày cấp
    public string? CitizenIdIssuePlace { get; set; }  // Nơi cấp
    public string? Address { get; set; }
    // Trường 'Address' cũ sẽ dùng làm 'Nơi ở hiện nay'
    public string? PermanentAddress { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; } // email liên hệ,k phải mail công ty

    public string? Gender { get; set; }
    // Thông tin chính trị 
    public DateOnly? PartyEntryDate { get; set; }     // Ngày vào Đảng
    public DateOnly? UnionEntryDate { get; set; }   // Ngày vào Đoàn

    public string? PhotoUrl { get; set; }
    public byte[]? FaceEmbedding { get; set; }// vector 512 chiều (ArcFace)

    public int? DeptId { get; set; }

    public string? Position { get; set; }

    public Guid? ManagerId { get; set; }
    public int? remainingLeaveDays { get; set; }

    public DateOnly? HireDate { get; set; }

    public string? Status { get; set; }

    public string? NativePlace { get; set; }        // Nguyên quán
    public string? Ethnicity { get; set; }          // Dân tộc
    public string? EducationLevel { get; set; }     // Trình độ học vấn
    public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
    public string? Religion { get; set; }           // Tôn giáo
    public string? Major { get; set; }              // Chuyên môn
    public string? TrainingType { get; set; }       // Loại hình đào tạo


    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual Department? Dept { get; set; }

    public virtual ICollection<HelpDeskLog> HelpDeskLogs { get; set; } = new List<HelpDeskLog>();

    public virtual ICollection<HelpDeskTicket> HelpDeskTicketEmps { get; set; } = new List<HelpDeskTicket>();

    public virtual ICollection<HelpDeskTicket> HelpDeskTicketIthandlers { get; set; } = new List<HelpDeskTicket>();

    public virtual ICollection<Employee> InverseManager { get; set; } = new List<Employee>();

    public virtual ICollection<Leaf> LeafApprovers { get; set; } = new List<Leaf>();

    public virtual ICollection<Leaf> LeafEmps { get; set; } = new List<Leaf>();

    public virtual Employee? Manager { get; set; }

    public virtual ICollection<OvertimeRecord> OvertimeRecords { get; set; } = new List<OvertimeRecord>();

    public virtual ICollection<OvertimeRequest> OvertimeRequestApprovers { get; set; } = new List<OvertimeRequest>();

    public virtual ICollection<OvertimeRequest> OvertimeRequestEmps { get; set; } = new List<OvertimeRequest>();

    public virtual ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();


    public virtual ICollection<TrainingParticipant> TrainingParticipants { get; set; } = new List<TrainingParticipant>();
    public virtual ICollection<Notifications> NotificationsSent { get; set; } = new List<Notifications>();
    public virtual ICollection<Notifications> NotificationsReceived { get; set; } = new List<Notifications>();
    public virtual User? User { get; set; }
    public virtual ICollection<AdvanceRequest> AdvanceRequests { get; set; }
    public virtual ICollection<Advance> SentAdvances { get; set; }
    public virtual ICollection<Advance> ReceivedAdvances { get; set; }
    public virtual Salary? Salary { get; set; }
    public virtual Allowance? Allowance { get; set; }
    public virtual ICollection<EmployeeSummaryWorkUnit> EmployeeSummaryWorkUnits { get; set;} = new List<EmployeeSummaryWorkUnit>();
    public virtual ICollection<EmployeeCertification> EmployeeCertifications { get; set; } = new List<EmployeeCertification>();
    public virtual ICollection<EmployeeProfileRaw> ProfileRawRequests { get; set; } = new List<EmployeeProfileRaw>();
    public virtual ICollection<EmployeeCertificationRaw> CertificationRawRequests { get; set; } = new List<EmployeeCertificationRaw>();

    public virtual ICollection<NotificationReceiver> NotificationReceivers { get; set; } = new List<NotificationReceiver>();


}
