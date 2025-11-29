using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly HrmContext _context;
        public AttendanceRepository(HrmContext context)
        {
            _context = context;
        }

        public async Task<Attendance?> GetAttendanceById(int attendanceId)
        {
            var attendance = await _context.Attendances.FindAsync(attendanceId);
            if (attendance == null)
                throw new Exception($"Attendance record with ID {attendanceId} not found.");
            return attendance;
        }
        public async Task<OperationResult> AddWorkUnits(Guid CheckedId ,int attId,float workUnits,string? reason)
        {
            var checker = await GetEmp(CheckedId);
            if (checker == null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }

            var att = await _context.Attendances
                        .FirstOrDefaultAsync(a => a.AttId == attId);
            if (att == null){
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }

            var emp = await GetEmp(att.EmpId.Value);
            if (emp == null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = "" 
                };
            }

            bool isCheckerAdmin = checker.User.Roles.Any(r => r.Name == "Admin");

            if (!isCheckerAdmin && checker.DeptId != emp.DeptId)// Nếu không phải Admin VÀ không cùng phòng ban
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }

            if ( att.WorkDayEquivalent != null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }

            if(workUnits < 0 || workUnits > 1)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }

            att.WorkDayEquivalent = workUnits;
            att.CheckedById = CheckedId;
            if (reason != null) { 
                att.Note = reason;
            }
            _context.Attendances.Update(att);
            await _context.SaveChangesAsync();
            return new OperationResult()
            {
                Success = true,
                Message = ""
            };
        }
        public async Task<OperationResult> UpdateWorkUnits(Guid CheckedId, int attId, float workUnits, string reason)
        {
            var checker = await GetEmp(CheckedId);
            if (checker == null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }

            var att = await _context.Attendances.FirstOrDefaultAsync(a => a.AttId == attId);
            if (att == null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }
            var emp = await GetEmp(att.EmpId.Value);
            if (emp == null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = "" 
                };
            }
            bool isCheckerAdmin = checker.User.Roles.Any(r => r.Name == "Admin");

            if (!isCheckerAdmin && checker.DeptId != emp.DeptId) // Nếu không phải Admin VÀ không cùng phòng ban
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = "" 
                };
            }

            //k thể update sau ngày điểm danh
            if (att.AttDate != DateOnly.FromDateTime(DateTime.Now))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "Không thể chỉnh sửa Work Units sau ngày điểm danh."
                };
            }

            if (workUnits < 0 || workUnits > 1)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }
            att.WorkDayEquivalent = workUnits;
            att.CheckedById = CheckedId;
            att.Note = reason;
            _context.Attendances.Update(att);
            await _context.SaveChangesAsync();
            return new OperationResult()
            {
                Success = true,
                Message = ""
            };
        }
        public async Task<List<DailyAttendanceDto>> GetDailyAttendancesByDepartment(Guid loggedInEmpId, DateOnly date)
        {
            // 1. Lấy thông tin phòng ban của người dùng đăng nhập
            var loggedInEmployee = await GetEmp(loggedInEmpId);

            if(loggedInEmployee.User.Roles.Select(r=>r.Name).Contains("Admin"))
            {
                // Nếu là Admin, trả về tất cả bản ghi Attendance trong ngày đã chọn
                var allRecords = await _context.Attendances
                    .Where(a => a.AttDate == date)
                    .Include(a => a.Emp)
                    .Include(a => a.CheckedBy)
                    .Select(a => new DailyAttendanceDto
                    {
                        Id = a.AttId,
                        EmpId = a.EmpId ?? Guid.Empty,
                        EmpNo = a.Emp != null ? a.Emp.EmpNo : "N/A",
                        EmpFullName = a.Emp != null ? $"{a.Emp.FirstName} {a.Emp.LastName}" : "N/A",
                        CheckInTime = a.CheckIn.HasValue ? a.CheckIn.Value.ToString(@"hh\:mm") : "N/A",
                        CheckOutTime = a.CheckOut.HasValue ? a.CheckOut.Value.ToString(@"hh\:mm") : "N/A",
                        AttendanceDate = a.AttDate.HasValue ? a.AttDate.Value.ToString("MM/dd/yyyy") : "N/A",
                        TotalWorkingHour = a.TotalWorkingHours ?? 0.0,
                        WorkUnits = a.WorkDayEquivalent,
                        CheckedByUserName = a.CheckedBy != null ? $"{a.CheckedBy.FirstName} {a.CheckedBy.LastName}" : "Null",
                        Reason = a.Note ?? "Null",
                        Status = a.Status ?? "Null"
                    })
                    .ToListAsync();
                return allRecords;
            }

            int departmentId = loggedInEmployee.DeptId.Value;

            // 2. Truy vấn tất cả bản ghi Attendance của nhân viên trong cùng phòng ban vào ngày đã chọn
            var query = _context.Attendances
                .Where(a => a.AttDate == date && a.Emp.DeptId == departmentId)
                .Include(a => a.Emp) // Để lấy thông tin nhân viên
                .Include(a => a.CheckedBy) // Để lấy thông tin người kiểm tra
                .AsQueryable();

            var result = await query
                .Select(a => new DailyAttendanceDto
                {
                    Id = a.AttId,
                    EmpId = a.EmpId ?? Guid.Empty,
                    EmpNo = a.Emp != null ? a.Emp.EmpNo : "N/A",
                    EmpFullName = a.Emp != null ? $"{a.Emp.FirstName} {a.Emp.LastName}" : "N/A",
                    CheckInTime = a.CheckIn.HasValue ? a.CheckIn.Value.ToString(@"hh\:mm") : "N/A",
                    CheckOutTime = a.CheckOut.HasValue ? a.CheckOut.Value.ToString(@"hh\:mm") : "N/A",
                    AttendanceDate = a.AttDate.HasValue ? a.AttDate.Value.ToString("MM/dd/yyyy") : "N/A",
                    TotalWorkingHour = a.TotalWorkingHours ?? 0.0,
                    WorkUnits = a.WorkDayEquivalent,
                    CheckedByUserName = a.CheckedBy != null ? $"{a.CheckedBy.FirstName} {a.CheckedBy.LastName}" : "Null",
                    Reason = a.Note ?? "Null"
                })
                .ToListAsync();

            return result;
        }
        public async Task<List<DailyAttendanceDto>> GetAttendanceByEmpId(Guid empId,int month,int year)
        {
            var emp = await GetEmp(empId);
            if(emp == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            }

            var records = await _context.Attendances.Include(a => a.Emp)
                .Where(a => a.EmpId == empId && a.AttDate.Value.Month == month && a.AttDate.Value.Year == year).OrderByDescending(a => a.AttId)
                .ToListAsync();
            var data = new List<DailyAttendanceDto>();
            foreach(var record in records)
            {
                var checker = await GetEmp(record.CheckedById ?? Guid.Empty);
                data.Add(new DailyAttendanceDto
                {
                    Id = record.AttId,
                    EmpId = record.EmpId ?? Guid.Empty,
                    EmpNo = record.Emp != null ? record.Emp.EmpNo : "N/A",
                    EmpFullName = record.Emp != null ? $"{record.Emp.FirstName} {record.Emp.LastName}" : "N/A",
                    CheckInTime = record.CheckIn.HasValue
                    ? record.CheckIn.Value.ToString("hh:mm tt")
                    : "N/A",

                    CheckOutTime = record.CheckOut.HasValue
                    ? record.CheckOut.Value.ToString("hh:mm tt")
                    : "N/A",
                    AttendanceDate = record.AttDate.HasValue ? record.AttDate.Value.ToString("MM/dd/yyyy") : "N/A",
                    TotalWorkingHour = record.TotalWorkingHours ?? 0.0,
                    WorkUnits = record.WorkDayEquivalent,
                    CheckedByUserName = checker != null ? $"{checker.FirstName} {checker.LastName}" : "N/A",
                    Reason = record.Note ?? "N/A",
                    Status = record.Status ?? "N/A"
                });
            }   

            return data;
        }

        public async Task CreateTodayAttendanceForAllAsync()
        {
            //Đánh dấu những bản ghi chưa checkout của ngày hôm trước
            await MarkNotCheckedOutAsync();
            //Bắt đầu tạo bản ghi mới cho hôm nay
            var today = DateOnly.FromDateTime(DateTime.Now);
            var employees = await _context.Employees.ToListAsync();

            foreach (var emp in employees)
            {
                bool exists = await _context.Attendances
                    .AnyAsync(a => a.EmpId.Equals(emp.EmpId )&& a.AttDate == today);

                if (!exists)
                {
                    var record = new Attendance
                    {
                        EmpId = emp.EmpId,
                        AttDate = today,
                        Status = "Absent"
                    };
                    _context.Attendances.Add(record);
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task MarkNotCheckedOutAsync()
        {
            // Lấy toàn bộ bản ghi chưa checkout trước hôm nay
            var today = DateOnly.FromDateTime(DateTime.Now);
            var notCheckedOut = await _context.Attendances
                .Where(a => a.AttDate < today && a.CheckOut == null)
                .ToListAsync();

            foreach (var a in notCheckedOut)
                a.Status = "NotCheckOut";

            await _context.SaveChangesAsync();
        }
        public async Task<(string EmpNo, TimeOnly CheckInTime)> CheckIn(string empNo)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);
            if (emp == null) throw new Exception(MessageProvider.GetContent("MSG18", empNo));

            //Check Time 
            var timeStart = new TimeOnly(7, 0); // 7:00 AM  
            var timeEnd = new TimeOnly(8, 15); // 8:15 AM
            var now = TimeOnly.FromDateTime(DateTime.Now);
            var today = DateOnly.FromDateTime(DateTime.Now);
            //Check existed
            var record = await _context.Attendances.FirstOrDefaultAsync(a => a.EmpId == emp.EmpId && a.AttDate == today);
            //if not, create new 
            if (record == null)
            {
                record = new Attendance { EmpId = emp.EmpId, AttDate = today };
                _context.Attendances.Add(record);
            }
            if (record.CheckIn != null)
            {
                throw new Exception(MessageProvider.GetContent("MSG36", record.CheckIn));
            }
            if (now < timeStart)
                throw new Exception(MessageProvider.GetContent("MSG37"));

            record.CheckIn = now;
            if(record.CheckIn.Value <= timeEnd)
            {
                record.Status = "On Time";
            }
            else
            {
                var late = record.CheckIn.Value - timeEnd;
                record.Status = $"Late {(int)late.TotalMinutes}m";
            }

            await _context.SaveChangesAsync();
            return (emp.EmpNo, record.CheckIn.Value);
        }
        public async Task<(string EmpNo, TimeOnly CheckOutTime,float TotalHours)> CheckOut(string empNo)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);
            if (emp == null) throw new Exception(MessageProvider.GetContent("MSG18", empNo));

            var now = TimeOnly.FromDateTime(DateTime.Now);
            var today = DateOnly.FromDateTime(DateTime.Now);
            var startValid = new TimeOnly(17, 0); // 5:00 PM


            var record = await _context.Attendances
                                .FirstOrDefaultAsync(a => a.EmpId == emp.EmpId && a.AttDate == today);
            if (record == null)
                throw new Exception(MessageProvider.GetContent("MSG38"));
            if (record.CheckOut != null)
                throw new Exception(MessageProvider.GetContent("MSG39", record.CheckOut)); 
            if (record.CheckIn == null)
                throw new Exception(MessageProvider.GetContent("MSG44")); // Chưa CheckIn thì không được CheckOut
            record.CheckOut = now;

            //Tính tổng số giờ làm
                //bắt đầu ca sáng
            var start = new TimeOnly(8, 0);
                //Kết thúc ca chiều
            var end = new TimeOnly(17, 0);
                //Kết thúc ca sáng
            var lunchStart = new TimeOnly(12, 0);
                //Bắt đầu ca chiều
            var lunchEnd = new TimeOnly(13, 0);
            
            var ci = record.CheckIn.Value;
                //Check in trước giờ bắt đầu ca sáng -> Tính giờ bắt đầu làm là giờ vào ca sáng
            if (ci < start) ci = start;
                //Checkin vào giờ nghỉ trưa -> Tính giờ bắt đầu làm là giờ vào làm ca chiều
            if (ci >= lunchStart && ci < lunchEnd) ci = lunchEnd;

            var co = record.CheckOut.Value;
                //Checkout sau giờ làm ca chiều -> Tính giờ kết thúc làm là giờ kết thúc ca chiều
            if (co > end) co = end;
                //Checkout vào giờ nghỉ trưa -> Tính giờ kết thúc làm là giờ kết thúc ca sáng
            if (co > lunchStart && co <= lunchEnd) co = lunchStart;

            if (co <= ci)
            {
                record.TotalWorkingHours = 0;
            }
            else
            {
                double total = (co - ci).TotalMinutes;
                //Trừ 2 tiêng nghỉ trưa
                if (ci < lunchStart && co > lunchEnd) total -= 120;
                record.TotalWorkingHours = (float)(total / 60);
            }

            //Cập nhật status
            if(now < end)
            {
                var early = (int)(end - now).TotalMinutes;
                record.Status += $", Early {early}m";
            }

            await _context.SaveChangesAsync();
            return (emp.EmpNo, record.CheckOut.Value, record.TotalWorkingHours.Value);
        }

        //===============Private Methods===============//
        private async Task<Employee?> GetEmp(Guid empId)
        {
            return await _context.Employees.Include(e => e.Dept)
                            .Include(e => e.User).ThenInclude(u => u.Roles)
                            .FirstOrDefaultAsync(e => e.EmpId == empId);

        }

    }
}
