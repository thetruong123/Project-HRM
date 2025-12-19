# Script để export dữ liệu từ database local vào Docker
# Database nguồn: LAPTOP-HFJN2QHL\MYSQL
# Database đích: localhost,1433 (Docker)

Write-Host "=== Export dữ liệu từ Database Local ===" -ForegroundColor Green

# Thông tin database nguồn (từ appsettings.json)
$sourceServer = "LAPTOP-HFJN2QHL\MYSQL"
$sourceDatabase = "HRM"
$sourceUser = "sa"
$sourcePassword = "12345"

# Thông tin database đích (Docker)
$targetServer = "localhost,1433"
$targetDatabase = "HRM"
$targetUser = "sa"
$targetPassword = "YourStrong@Passw0rd"

# File backup tạm thời
$backupFile = "HRM_backup_$(Get-Date -Format 'yyyyMMdd_HHmmss').bak"

Write-Host "`n1. Đang backup database từ: $sourceServer\$sourceDatabase" -ForegroundColor Yellow
Write-Host "   File backup: $backupFile" -ForegroundColor Yellow

# Backup database từ local
$backupScript = @"
BACKUP DATABASE [$sourceDatabase] 
TO DISK = '$backupFile' 
WITH FORMAT, INIT, COMPRESSION;
"@

try {
    sqlcmd -S $sourceServer -U $sourceUser -P $sourcePassword -Q $backupScript
    Write-Host "✓ Backup thành công!" -ForegroundColor Green
} catch {
    Write-Host "✗ Lỗi khi backup: $_" -ForegroundColor Red
    exit 1
}

Write-Host "`n2. Đang restore vào Docker database: $targetServer\$targetDatabase" -ForegroundColor Yellow

# Restore vào Docker
$restoreScript = @"
USE master;
ALTER DATABASE [$targetDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [$targetDatabase] 
FROM DISK = '$backupFile' 
WITH REPLACE, RECOVERY;
ALTER DATABASE [$targetDatabase] SET MULTI_USER;
"@

try {
    sqlcmd -S $targetServer -U $targetUser -P $targetPassword -Q $restoreScript
    Write-Host "✓ Restore thành công!" -ForegroundColor Green
} catch {
    Write-Host "✗ Lỗi khi restore: $_" -ForegroundColor Red
    Write-Host "  Lưu ý: File backup có thể cần được copy vào container" -ForegroundColor Yellow
    exit 1
}

Write-Host "`n✓ Hoàn tất! Dữ liệu đã được copy vào Docker database." -ForegroundColor Green
Write-Host "  File backup: $backupFile (có thể xóa sau)" -ForegroundColor Gray





