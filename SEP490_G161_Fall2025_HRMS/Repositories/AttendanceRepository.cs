using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Drawing;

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
                        EmpFullName = a.Emp != null ? $"{a.Emp.LastName} {a.Emp.FirstName}" : "N/A",
                        CheckInTime = a.CheckIn.HasValue ? a.CheckIn.Value.ToString(@"hh\:mm") : "N/A",
                        CheckOutTime = a.CheckOut.HasValue ? a.CheckOut.Value.ToString(@"hh\:mm") : "N/A",
                        AttendanceDate = a.AttDate.HasValue ? a.AttDate.Value.ToString("MM/dd/yyyy") : "N/A",
                        TotalWorkingHour = a.TotalWorkingHours ?? 0.0,
                        WorkUnits = a.WorkDayEquivalent,
                        CheckedByUserName = a.CheckedBy != null ? $"{a.CheckedBy.LastName} {a.CheckedBy.FirstName}" : "Null",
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
                    EmpFullName = a.Emp != null ? $"{a.Emp.LastName} {a.Emp.FirstName}" : "N/A",
                    CheckInTime = a.CheckIn.HasValue ? a.CheckIn.Value.ToString(@"hh\:mm") : "N/A",
                    CheckOutTime = a.CheckOut.HasValue ? a.CheckOut.Value.ToString(@"hh\:mm") : "N/A",
                    AttendanceDate = a.AttDate.HasValue ? a.AttDate.Value.ToString("MM/dd/yyyy") : "N/A",
                    TotalWorkingHour = a.TotalWorkingHours ?? 0.0,
                    WorkUnits = a.WorkDayEquivalent,
                    CheckedByUserName = a.CheckedBy != null ? $"{a.CheckedBy.LastName} {a.CheckedBy.FirstName}" : "Null",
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
                    EmpFullName = record.Emp != null ? $"{record.Emp.LastName} {record.Emp.FirstName}" : "N/A",
                    CheckInTime = record.CheckIn.HasValue
                    ? record.CheckIn.Value.ToString("hh:mm tt")
                    : "N/A",

                    CheckOutTime = record.CheckOut.HasValue
                    ? record.CheckOut.Value.ToString("hh:mm tt")
                    : "N/A",
                    AttendanceDate = record.AttDate.HasValue ? record.AttDate.Value.ToString("MM/dd/yyyy") : "N/A",
                    TotalWorkingHour = record.TotalWorkingHours ?? 0.0,
                    WorkUnits = record.WorkDayEquivalent,
                    CheckedByUserName = checker != null ? $"{checker.LastName} {checker.FirstName}" : "N/A",
                    Reason = record.Note ?? "N/A",
                    Status = record.Status ?? "N/A"
                });
            }   

            return data;
        }
        public async Task<List<MonthlySummaryDto>> GetMonthlySummary(Guid loggedInEmpId, int month, int year)
        {
            var loggedInUser = await GetEmp(loggedInEmpId);
            bool isAdmin = loggedInUser.User.Roles.Any(r => r.Name == "Admin");

            // 1. Lấy danh sách nhân viên cần hiển thị
            IQueryable<Employee> empQuery = _context.Employees
                .Include(e => e.Dept)
                .Include(e => e.User).ThenInclude(u => u.Roles); ; // Giả sử có cờ IsDeleted

            // Nếu không phải Admin thì chỉ lấy nhân viên cùng phòng ban
            if (!isAdmin)
            {
                empQuery = empQuery.Where(e => e.DeptId == loggedInUser.DeptId);
            }

            var employees = await empQuery.ToListAsync();

            // 2. Lấy dữ liệu chấm công trong tháng của các nhân viên đó
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var empIds = employees.Select(e => e.EmpId).ToList();

            var attendances = await _context.Attendances
                .Where(a => a.EmpId.HasValue &&
                            empIds.Contains(a.EmpId.Value) &&
                            a.AttDate >= startDate &&
                            a.AttDate <= endDate)
                .ToListAsync();

            // 3. Ghép dữ liệu (Mapping)
            var result = new List<MonthlySummaryDto>();

            foreach (var emp in employees)
            {
                bool isManager = emp.User?.Roles.Any(r => r.Name == "Manager") ?? false;
                string prefix = isManager ? "TP" : "NV";
                string positionAndDept = $"{prefix} {emp.Dept?.Name ?? ""}";

                var row = new MonthlySummaryDto
                {
                    EmpId = emp.EmpId,
                    EmpNo = emp.EmpNo,
                    EmpName = $"{emp.LastName} {emp.FirstName}",
                    DeptName = positionAndDept,
                    DailyData = new Dictionary<int, DayCellDto>()
                };

                // Lấy các record chấm công của nhân viên này
                var empAtts = attendances.Where(a => a.EmpId == emp.EmpId).ToList();

                // Duyệt từng ngày để điền vào bảng
                foreach (var att in empAtts)
                {
                    if (att.AttDate.HasValue)
                    {
                        int day = att.AttDate.Value.Day;

                        // Điền Symbol (Ký hiệu) vào ô ngày tương ứng
                        row.DailyData[day] = new DayCellDto
                        {
                            Symbol = att.Symbol ?? "", // Lấy từ cột Symbol mới thêm
                                                       // Logic màu sắc có thể tùy biến, ví dụ: "P" thì màu vàng, "KP" màu đỏ
                            Color = att.Symbol == "KP" ? "red" : (att.Symbol == "P" ? "orange" : "black")
                        };

                        // TÍNH TỔNG CHO 3 CỘT CUỐI (Dựa vào cột LeaveType mới thêm)
                        // Giả định: WorkDayEquivalent là số công (0.5 hoặc 1.0)
                        float cong = att.WorkDayEquivalent ?? 0;

                        switch (att.LeaveType)
                        {
                            case 1: // Hưởng lương (SalaryPaid)
                                row.TotalSalaryPaid += cong;
                                break;
                            case 2: // Không lương (Unpaid)
                                row.TotalUnpaid += cong;
                                break;
                            case 3: // BHXH (InsurancePaid)
                                row.TotalInsurance += cong;
                                break;
                            default:
                                // Mặc định nếu chưa phân loại nhưng có công thì cứ cộng vào Lương
                                if (cong > 0) row.TotalSalaryPaid += cong;
                                break;
                        }
                    }
                }
                result.Add(row);
            }

            return result;
        }
        public async Task<OperationResult> SaveWorkUnit(Guid loggedInUser, Guid targetEmpId, DateOnly date, float workUnits, string symbol, string reason)
        {
            // 1. Kiểm tra quyền hạn (Checker có quyền chấm cho TargetEmp không?)
            var checker = await GetEmp(loggedInUser);
            var targetEmp = await GetEmp(targetEmpId);

            if (checker == null || targetEmp == null)
                return new OperationResult { Success = false, Message = "Nhân viên không tồn tại." };

            bool isCheckerAdmin = checker.User.Roles.Any(r => r.Name == "Admin");
            if (!isCheckerAdmin && checker.DeptId != targetEmp.DeptId)
            {
                return new OperationResult { Success = false, Message = "Bạn không có quyền chấm công cho nhân viên này." };
            }
            // 1.5 Kiểm tra trạng thái bảng tổng hợp công của phòng ban trong tháng có bị chặn không
            if (targetEmp?.DeptId != null)
            {
                var deptSum = await _context.DepartmentSummaryWorkUnits
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.DeptId == targetEmp.DeptId
                                           && d.Month == date.Month
                                           && d.Year == date.Year);

                // Nếu bảng tổng hợp tháng đó đã Gửi, đã Duyệt, hoặc bị Khóa -> CHẶN
                if (deptSum != null && (deptSum.Status == "Submitted" || deptSum.Status == "Approved" || deptSum.IsLocked))
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = $"Bảng công tháng {date.Month}/{date.Year} đã được Gửi hoặc Duyệt. Bạn không thể chỉnh sửa nữa."
                    };
                }
            }
            // 2. Validate dữ liệu
            if (workUnits < 0 || workUnits > 1)
                return new OperationResult { Success = false, Message = "Công phải từ 0 đến 1." };

            // 3. Tìm bản ghi chấm công dựa trên EmpId và Date (Thay vì AttId)
            var att = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmpId == targetEmpId && a.AttDate == date);

            if (att == null)
            {
                // === TRƯỜNG HỢP CHƯA CÓ DỮ LIỆU: TẠO MỚI (INSERT) ===
                att = new Attendance
                {
                    EmpId = targetEmpId,
                    AttDate = date,
                    WorkDayEquivalent = workUnits,
                    Symbol = symbol,          // Lưu ký hiệu (X, P, KP...)
                    CheckedById = loggedInUser,
                    Note = reason,
                    LeaveType = DetermineLeaveType(symbol), // Hàm phụ trợ để xác định loại công
                    Status = "Manual" // Đánh dấu là chấm thủ công
                };
                await _context.Attendances.AddAsync(att);
            }
            else
            {
                // === TRƯỜNG HỢP ĐÃ CÓ DỮ LIỆU: CẬP NHẬT (UPDATE) ===
                // Validate chặn sửa quá khứ nếu cần (giống code cũ của bạn)
                // if (att.AttDate != DateOnly.FromDateTime(DateTime.Now) && !isCheckerAdmin) ...

                att.WorkDayEquivalent = workUnits;
                att.Symbol = symbol;
                att.CheckedById = loggedInUser;
                att.Note = reason;
                att.LeaveType = DetermineLeaveType(symbol);

                string currentStatus = att.Status ?? "";
                if (!currentStatus.Contains("Manual"))
                {
                    if (string.IsNullOrEmpty(currentStatus))
                        att.Status = "Manual";
                    else
                        att.Status = $"Manual, {currentStatus}";
                }
                _context.Attendances.Update(att);
            }

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "Lưu thành công." };
        }

        public async Task<byte[]> ExportMonthlySummaryToExcel(Guid loggedInEmpId, int month, int year)
        {
            var data = await GetMonthlySummary(loggedInEmpId, month, year); // Tận dụng hàm lấy dữ liệu cũ
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;


            using (var package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("BangChamCong");

                // 1. Thông tin công ty (Góc trên trái)
                sheet.Cells["A1"].Value = "Công ty: VMED Groups";
                sheet.Cells["A2"].Value = "Địa chỉ: ...................";
                sheet.Cells["A3"].Value = "ĐT: ........... | Web: ...........";

                // 2. Tiêu đề chính (Dòng 5)
                int daysInMonth = DateTime.DaysInMonth(year, month);
                int lastColIndex = 3 + daysInMonth + 1; // TT(1) + Tên(2) + Bộ phận(3) + Các ngày + Tổng công

                var titleCell = sheet.Cells[5, 1, 5, lastColIndex];
                titleCell.Merge = true;
                titleCell.Value = $"BẢNG CHẤM CÔNG THÁNG {month:D2}/{year}";
                titleCell.Style.Font.Bold = true;
                titleCell.Style.Font.Size = 16;
                titleCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                titleCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                titleCell.Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                // 3. Tạo Header Bảng (Dòng 7, 8, 9)
                // Merge các cột đầu
                sheet.Cells["A7:A9"].Merge = true; sheet.Cells["A7"].Value = "TT";
                sheet.Cells["B7:B9"].Merge = true; sheet.Cells["B7"].Value = "Họ và tên";
                sheet.Cells["C7:C9"].Merge = true; sheet.Cells["C7"].Value = "Chức vụ/Bộ phận";

                // Cột ngày
                sheet.Cells[7, 4, 7, 3 + daysInMonth].Merge = true;
                sheet.Cells[7, 4].Value = "Ngày trong tháng";
                sheet.Cells[7, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                string[] dayNames = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
                for (int d = 1; d <= daysInMonth; d++)
                {
                    int col = 3 + d;
                    DateTime date = new DateTime(year, month, d);

                    sheet.Cells[8, col].Value = d; // Dòng số ngày
                    sheet.Cells[9, col].Value = dayNames[(int)date.DayOfWeek]; // Dòng Thứ

                    // Tô màu vàng nếu là Chủ Nhật
                    if (date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        var sundayRange = sheet.Cells[7, col, 10 + data.Count, col];
                        sundayRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sundayRange.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    }
                }

                // Cột Tổng công
                int totalCol = 3 + daysInMonth + 1;
                sheet.Cells[7, totalCol, 8, totalCol].Merge = true;
                sheet.Cells[7, totalCol].Value = "Tổng cộng";
                sheet.Cells[9, totalCol].Value = "ngày công";

                // 4. Điền dữ liệu nhân viên (Bắt đầu từ dòng 10)
                int currentRow = 10;
                int stt = 1;
                foreach (var emp in data)
                {
                    sheet.Cells[currentRow, 1].Value = stt++;
                    sheet.Cells[currentRow, 2].Value = emp.EmpName;
                    sheet.Cells[currentRow, 3].Value = emp.DeptName; // Chứa chuỗi "TP/NV + Phòng"

                    for (int d = 1; d <= daysInMonth; d++)
                    {
                        if (emp.DailyData.ContainsKey(d))
                        {
                            sheet.Cells[currentRow, 3 + d].Value = emp.DailyData[d].Symbol;
                        }
                    }
                    sheet.Cells[currentRow, totalCol].Value = emp.TotalSalaryPaid;
                    currentRow++;
                }

                // 5. Dòng tổng số (Dưới cùng)
                sheet.Cells[currentRow, 1, currentRow, 3].Merge = true;
                sheet.Cells[currentRow, 1].Value = "Tổng số";
                sheet.Cells[currentRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                // (Bạn có thể thêm logic Sum các cột ngày ở đây nếu cần)

                // 6. Định dạng Border cho toàn bảng
                var tableRange = sheet.Cells[7, 1, currentRow, totalCol];
                tableRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                tableRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // 7. Chữ ký (Dòng cuối)
                int signRow = currentRow + 2;
                sheet.Cells[signRow, totalCol - 5].Value = $"Hà Nội, ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}";
                sheet.Cells[signRow + 1, 2].Value = "Giám đốc";
                sheet.Cells[signRow + 1, (int)(totalCol / 2)].Value = "Kế toán";
                sheet.Cells[signRow + 1, totalCol - 1].Value = "Người lập biểu";
                sheet.Cells[signRow + 1, 1, signRow + 1, totalCol].Style.Font.Bold = true;

                // ✅ 8. SET WIDTH THAY CHO AUTOFIT (GIỮ GẦN NHƯ Y NGUYÊN)
                sheet.Column(1).Width = 5;    // TT
                sheet.Column(2).Width = 26;   // Họ tên
                sheet.Column(3).Width = 32;   // Bộ phận

                for (int col = 4; col < totalCol; col++)
                {
                    sheet.Column(col).Width = 4.2; // ngày trong tháng
                }

                sheet.Column(totalCol).Width = 10; // Tổng công

                return await package.GetAsByteArrayAsync();
            }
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
            var today = DateOnly.FromDateTime(DateTime.Now);

            // Lấy các bản ghi của QUÁ KHỨ, chưa Check-out
            // QUAN TRỌNG: Thêm điều kiện a.CheckIn != null
            // (Chỉ đánh dấu "Quên Check-out" với những người ĐÃ Check-in. Còn người Absent thì kệ họ)
            var notCheckedOut = await _context.Attendances
                .Where(a => a.AttDate < today
                            && a.CheckIn != null      // Phải có Check-in
                            && a.CheckOut == null)    // Mà chưa Check-out
                .ToListAsync();

            foreach (var a in notCheckedOut)
            {
                // 1. Kiểm tra để tránh nối chuỗi nhiều lần nếu Job chạy lại
                string currentStatus = a.Status ?? "";
                if (currentStatus.Contains("Not Check Out"))
                    continue;

                // 2. Logic nối chuỗi (Append) thay vì ghi đè
                // Ví dụ: "Manual, On Time" -> "Manual, On Time, Not Check Out"
                if (string.IsNullOrEmpty(currentStatus))
                {
                    a.Status = "Not Check Out";
                }
                else
                {
                    a.Status = $"{currentStatus}, Not Check Out";
                }
            }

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
            string systemStatus = "";
            record.CheckIn = now;
            if(record.CheckIn.Value <= timeEnd)
            {
                systemStatus = "On Time";
            }
            else
            {
                var late = record.CheckIn.Value - timeEnd;
                systemStatus = $"Late {(int)late.TotalMinutes}m";
            }
            if (record.Status != null && record.Status.Contains("Manual"))
            {
                record.Status = $"Manual, {systemStatus}";
            }
            else
            {
                record.Status = systemStatus;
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
            // 1. Tính toán Status máy (System Status)
            // Cần lấy lại phần Late/OnTime từ lúc CheckIn để nối vào
            // Nhưng vì status cũ có thể dính chữ "Manual" nên ta phải cẩn thận.

            // Cách an toàn nhất: Tính lại từ đầu status Early
            string earlyStatus = "";
            //Cập nhật status
            if (now < end)
            {
                var early = (int)(end - now).TotalMinutes;
                earlyStatus = $", Early {early}m";
            }
            // Lấy phần status gốc (bỏ chữ Manual đi để xử lý)
            string currentStatusRaw = record.Status ?? "";
            bool isManual = currentStatusRaw.Contains("Manual");
            // Xóa chữ "Manual, " tạm thời để append chữ Early
            string statusBody = currentStatusRaw.Replace("Manual, ", "").Replace("Manual", "").Trim();
            // Nối thêm Early vào đuôi
            statusBody += earlyStatus;
            // 2. Gán lại Status cuối cùng
            if (isManual)
            {
                record.Status = $"Manual, {statusBody}";
            }
            else
            {
                record.Status = statusBody;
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
        // Hàm phụ trợ xác định loại công dựa trên ký hiệu 
        private int DetermineLeaveType(string symbol)
        {
            symbol = symbol?.ToUpper().Trim();
            if (symbol == "X" || symbol == "P" || symbol == "L") return 1; // Hưởng lương
            if (symbol == "KP" || symbol == "RO") return 2; // Không lương
            if (symbol == "OM" || symbol == "TS") return 3; // BHXH
            return 0;
        }

    }
}
