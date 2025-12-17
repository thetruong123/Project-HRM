# Script để copy dữ liệu từ database local (LAPTOP) vào Docker database
# Sử dụng SQL Server Management Objects (SMO) hoặc sqlcmd

param(
    [string]$SourceServer = "LAPTOP-HFJN2QHL\MYSQL",
    [string]$SourceDatabase = "HRM",
    [string]$SourceUser = "sa",
    [string]$SourcePassword = "12345",
    [string]$TargetServer = "localhost,1433",
    [string]$TargetDatabase = "HRM",
    [string]$TargetUser = "sa",
    [string]$TargetPassword = "YourStrong@Passw0rd"
)

Write-Host "=== Copy dữ liệu từ Local Database sang Docker ===" -ForegroundColor Green
Write-Host "Nguồn: $SourceServer\$SourceDatabase" -ForegroundColor Yellow
Write-Host "Đích: $TargetServer\$TargetDatabase" -ForegroundColor Yellow
Write-Host ""

# Kiểm tra kết nối đến database nguồn
Write-Host "1. Kiểm tra kết nối đến database nguồn..." -ForegroundColor Cyan
$testSource = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT COUNT(*) FROM Users" -h -1 -W
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Không thể kết nối đến database nguồn!" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Kết nối thành công!" -ForegroundColor Green

# Kiểm tra kết nối đến database đích
Write-Host "`n2. Kiểm tra kết nối đến Docker database..." -ForegroundColor Cyan
$testTarget = sqlcmd -S $TargetServer -U $TargetUser -P $TargetPassword -d $TargetDatabase -Q "SELECT COUNT(*) FROM Users" -h -1 -W
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Không thể kết nối đến Docker database!" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Kết nối thành công!" -ForegroundColor Green

# Danh sách các bảng cần copy (theo thứ tự để tránh lỗi foreign key)
$tables = @(
    "Users",
    "Resources",
    "Permissions",
    "Roles",
    "RolePermissions",
    "Group",
    "GroupRole",
    "Departments",
    "Employees",
    "UserRoles",
    "GroupUser",
    "Salaries",
    "Allowances",
    "Attendance",
    "Leaves",
    "OvertimeRequests",
    "OvertimeRecords",
    "Payrolls",
    "Payslips",
    "HelpDeskTickets",
    "HelpDeskLogs",
    "Trainings",
    "TrainingParticipants",
    "Notifications",
    "NotificationReceivers",
    "Holidays",
    "EmployeeCertification",
    "EmployeeCertificationRaws",
    "EmployeeProfileRaws",
    "EmployeeRaw",
    "EmployeeSummaryWorkUnits",
    "DepartmentSummaryWorkUnits",
    "AdvanceRequests",
    "Advances",
    "Rewards",
    "Penalties",
    "AuditLog"
)

Write-Host "`n3. Bắt đầu copy dữ liệu..." -ForegroundColor Cyan
Write-Host "   Sẽ copy " -NoNewline
Write-Host $tables.Count -ForegroundColor Yellow -NoNewline
Write-Host " bảng" -ForegroundColor Cyan

$successCount = 0
$errorCount = 0

foreach ($table in $tables) {
    Write-Host "`n   Đang copy bảng: " -NoNewline
    Write-Host $table -ForegroundColor Yellow -NoNewline
    
    # Kiểm tra bảng có tồn tại không
    $checkTable = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '$table'" -h -1 -W
    if ($checkTable -eq "0") {
        Write-Host " (bảng không tồn tại, bỏ qua)" -ForegroundColor Gray
        continue
    }
    
    # Đếm số records
    $count = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT COUNT(*) FROM [$table]" -h -1 -W
    
    if ($count -eq "0") {
        Write-Host " (0 records, bỏ qua)" -ForegroundColor Gray
        continue
    }
    
    Write-Host " ($count records)" -ForegroundColor Gray
    
    # Xóa dữ liệu cũ trong bảng đích (nếu có)
    sqlcmd -S $TargetServer -U $TargetUser -P $TargetPassword -d $TargetDatabase -Q "DELETE FROM [$table]" -h -1 > $null 2>&1
    
    # Tạo script SQL để copy data
    $copyScript = @"
SET IDENTITY_INSERT [$table] ON;
INSERT INTO [$table] 
SELECT * FROM OPENROWSET('SQLNCLI', 'Server=$SourceServer;Database=$SourceDatabase;UID=$SourceUser;PWD=$SourcePassword', 'SELECT * FROM [$table]');
SET IDENTITY_INSERT [$table] OFF;
"@
    
    # Thử copy với OPENROWSET
    $result = sqlcmd -S $TargetServer -U $TargetUser -P $TargetPassword -d $TargetDatabase -Q $copyScript -h -1 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "     ✓ Thành công!" -ForegroundColor Green
        $successCount++
    } else {
        # Nếu OPENROWSET không hoạt động, dùng cách khác: export/import qua file
        Write-Host "     ⚠ OPENROWSET không hoạt động, thử cách khác..." -ForegroundColor Yellow
        
        # Export data ra file CSV tạm
        $tempFile = "$table_temp.csv"
        $exportQuery = "SELECT * FROM [$table]"
        
        # Export từ source
        sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $exportQuery -s "," -W -h -1 | Out-File -FilePath $tempFile -Encoding UTF8
        
        # Import vào target (cần xử lý phức tạp hơn với CSV)
        Write-Host "     ⚠ Cần xử lý thủ công hoặc dùng SSMS" -ForegroundColor Yellow
        $errorCount++
    }
}

Write-Host "`n=== Kết quả ===" -ForegroundColor Green
Write-Host "Thành công: $successCount bảng" -ForegroundColor Green
Write-Host "Lỗi/Bỏ qua: $errorCount bảng" -ForegroundColor $(if ($errorCount -gt 0) { "Yellow" } else { "Green" })

Write-Host "`n💡 Lưu ý:" -ForegroundColor Cyan
Write-Host "   Nếu một số bảng không copy được, bạn có thể:" -ForegroundColor Gray
Write-Host "   1. Dùng SSMS: Right-click database -> Tasks -> Generate Scripts -> Script Data" -ForegroundColor Gray
Write-Host "   2. Hoặc chạy script copy-data-script.sql đã được tạo" -ForegroundColor Gray





