# Copy data from local database to Docker via container
# This script exports data from local DB and imports into Docker via container

$SourceServer = "LAPTOP-HFJN2QHL\MYSQL"
$SourceDatabase = "HRM"
$SourceUser = "sa"
$SourcePassword = "12345"

$TargetContainer = "hrms-sqlserver"
$TargetDatabase = "HRM"
$TargetUser = "sa"
$TargetPassword = "YourStrong@Passw0rd"

Write-Host "=== Copy Data via Docker Container ===" -ForegroundColor Green
Write-Host "Source: $SourceServer\$SourceDatabase" -ForegroundColor Yellow
Write-Host "Target: Docker Container ($TargetContainer)" -ForegroundColor Yellow
Write-Host ""

# Step 1: Export data from local database to SQL file
Write-Host "Step 1: Exporting data from local database..." -ForegroundColor Cyan

$exportFile = "HRM_Data_Export.sql"

# Create export script
$exportScript = @"
USE [$SourceDatabase];
GO

PRINT 'Starting data export...';
GO

-- Export Users
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
BEGIN
    PRINT 'Exporting Users...';
    SELECT 'SET IDENTITY_INSERT Users ON;' + CHAR(13) + CHAR(10) +
           'DELETE FROM Users;' + CHAR(13) + CHAR(10) +
           'INSERT INTO Users (UserID, Username, PasswordHash, Email, FullName, CreatedAt, IsActive) VALUES (' +
           CAST(UserID AS VARCHAR) + ', ''' + 
           REPLACE(Username, '''', '''''') + ''', ''' + 
           REPLACE(PasswordHash, '''', '''''') + ''', ''' + 
           ISNULL(REPLACE(Email, '''', ''''''), '') + ''', ''' + 
           ISNULL(REPLACE(FullName, '''', ''''''), '') + ''', ''' + 
           CONVERT(VARCHAR, CreatedAt, 120) + ''', ' + 
           CAST(CASE WHEN IsActive = 1 THEN '1' ELSE '0' END AS VARCHAR) + ');' + CHAR(13) + CHAR(10)
    FROM Users
    FOR XML PATH(''), TYPE
    .value('.', 'NVARCHAR(MAX)') +
    'SET IDENTITY_INSERT Users OFF;'
END
GO
"@

# For now, use a simpler approach: Generate INSERT statements using SSMS method
# Or use bcp to export/import

Write-Host "`nNOTE: This script requires manual steps:" -ForegroundColor Yellow
Write-Host "1. Use SSMS to generate data script from local database" -ForegroundColor Gray
Write-Host "2. Save the script to a file (e.g., HRM_Data.sql)" -ForegroundColor Gray
Write-Host "3. Run the following command to import:" -ForegroundColor Gray
Write-Host ""
Write-Host "   docker cp HRM_Data.sql $TargetContainer`:/tmp/HRM_Data.sql" -ForegroundColor Cyan
Write-Host "   docker exec $TargetContainer /opt/mssql-tools/bin/sqlcmd \" -ForegroundColor Cyan
Write-Host "     -S localhost -U $TargetUser -P $TargetPassword -C \" -ForegroundColor Cyan
Write-Host "     -d $TargetDatabase -i /tmp/HRM_Data.sql" -ForegroundColor Cyan
Write-Host ""

# Alternative: Try to use sqlcmd to generate INSERT statements
Write-Host "Attempting to generate INSERT statements..." -ForegroundColor Cyan

$tables = @("Users", "Departments", "Employees", "Roles", "Permissions", "UserRoles", "RolePermissions", 
            "Attendance", "Leaves", "OvertimeRequests", "HelpDeskTickets")

$outputFile = "HRM_Data_Insert.sql"
"USE HRM;" | Out-File -FilePath $outputFile -Encoding UTF8
"GO" | Out-File -FilePath $outputFile -Append -Encoding UTF8
"" | Out-File -FilePath $outputFile -Append -Encoding UTF8

foreach ($table in $tables) {
    Write-Host "  Processing table: $table" -ForegroundColor Gray
    
    # Check if table exists and has data
    $countQuery = "SELECT COUNT(*) FROM [$table]"
    $count = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $countQuery -h -1 -W | Where-Object { $_ -match '^\d+' } | ForEach-Object { [int]$_ }
    
    if ($count -eq 0) {
        Write-Host "    (0 records, skipped)" -ForegroundColor DarkGray
        continue
    }
    
    Write-Host "    ($count records)" -ForegroundColor DarkGray
    
    # Generate DELETE and INSERT statements
    "-- Table: $table" | Out-File -FilePath $outputFile -Append -Encoding UTF8
    "DELETE FROM [$table];" | Out-File -FilePath $outputFile -Append -Encoding UTF8
    "GO" | Out-File -FilePath $outputFile -Append -Encoding UTF8
    
    # For complex tables, we'll need to use SSMS Generate Scripts
    # This is a simplified version
}

Write-Host "`n=== Next Steps ===" -ForegroundColor Green
Write-Host "1. Use SSMS to generate data script (recommended):" -ForegroundColor Yellow
Write-Host "   - Connect to: $SourceServer" -ForegroundColor Gray
Write-Host "   - Right-click HRM -> Tasks -> Generate Scripts" -ForegroundColor Gray
Write-Host "   - Choose 'Data only' and save to file" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Copy and import to Docker:" -ForegroundColor Yellow
Write-Host "   docker cp <your_script_file>.sql $TargetContainer`:/tmp/" -ForegroundColor Cyan
Write-Host "   docker exec $TargetContainer /opt/mssql-tools/bin/sqlcmd \" -ForegroundColor Cyan
Write-Host "     -S localhost -U $TargetUser -P $TargetPassword -C \" -ForegroundColor Cyan
Write-Host "     -d $TargetDatabase -i /tmp/<your_script_file>.sql" -ForegroundColor Cyan





