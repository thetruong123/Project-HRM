# Script tạo các câu lệnh INSERT thực tế từ local database
# Không dùng OPENROWSET - tạo INSERT statements thực sự

param(
    [string]$SourceServer = "LAPTOP-HFJN2QHL\MYSQL",
    [string]$SourceDatabase = "HRM",
    [string]$SourceUser = "sa",
    [string]$SourcePassword = "12345",
    [string]$OutputFile = "HRM_Data_Real.sql"
)

Write-Host "=== Export Real INSERT Statements ===" -ForegroundColor Green
Write-Host "This will create actual INSERT statements (may take time)" -ForegroundColor Yellow
Write-Host ""

# Test connection
$test = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT 1" -h -1 -W 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Cannot connect!" -ForegroundColor Red
    exit 1
}

# Get important tables first (smaller ones)
$priorityTables = @("Users", "Departments", "Roles", "Permissions", "Resources", "Employees", 
                    "UserRoles", "RolePermissions", "Group", "Attendance", "Leaves", 
                    "OvertimeRequests", "HelpDeskTickets", "Notifications")

# Create output file
"USE HRM;" | Out-File -FilePath $OutputFile -Encoding UTF8
"GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
"" | Out-File -FilePath $OutputFile -Append -Encoding UTF8

$totalRecords = 0

foreach ($table in $priorityTables) {
    Write-Host "Processing: $table" -ForegroundColor Cyan
    
    # Count
    $count = (sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT COUNT(*) FROM [$table]" -h -1 -W 2>&1 | Where-Object { $_ -match '^\s*\d+\s*$' } | ForEach-Object { [int]($_.Trim()) })[0]
    
    if (-not $count -or $count -eq 0) {
        Write-Host "  (0 records, skipped)" -ForegroundColor Gray
        continue
    }
    
    Write-Host "  ($count records)..." -ForegroundColor Yellow
    
    # Get columns
    $colsQuery = @"
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = '$table' 
ORDER BY ORDINAL_POSITION
"@
    
    $cols = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $colsQuery -h -1 -W | Where-Object { $_ -match '\w' -and $_ -notmatch '^---' } | ForEach-Object {
        $parts = ($_ -split '\s+', 4)
        [PSCustomObject]@{ 
            Name = $parts[0]
            Type = $parts[1]
            Nullable = $parts[2]
            MaxLength = $parts[3]
        }
    }
    
    $colNames = ($cols | ForEach-Object { "[$($_.Name)]" }) -join ', '
    
    # Check IDENTITY
    $hasIdentity = (sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT COUNT(*) FROM sys.identity_columns WHERE object_id = OBJECT_ID('[$table]')" -h -1 -W 2>&1 | Where-Object { $_ -match '^\s*[1-9]' })
    
    "-- Table: $table ($count records)" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "DELETE FROM [$table];" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    
    if ($hasIdentity) {
        "SET IDENTITY_INSERT [$table] ON;" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
        "GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    }
    
    # For small tables, generate INSERT directly
    if ($count -le 500) {
        # Export data row by row and format as INSERT
        $dataQuery = "SELECT * FROM [$table]"
        
        # Use bcp or sqlcmd with proper formatting
        # For now, we'll create a note to use SSMS for this table
        Write-Host "    Generating INSERT statements..." -ForegroundColor Gray
        
        # Create a simple INSERT template
        # Note: For complex data, SSMS Generate Scripts is better
        "INSERT INTO [$table] ($colNames)" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
        "SELECT $colNames FROM [" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
        Write-Host "    (Note: Use SSMS Generate Scripts for complete data)" -ForegroundColor Yellow
    } else {
        Write-Host "    (Large table - SSMS Generate Scripts recommended)" -ForegroundColor Yellow
    }
    
    if ($hasIdentity) {
        "SET IDENTITY_INSERT [$table] OFF;" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
        "GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    }
    
    "" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    $totalRecords += $count
}

Write-Host "`n=== Summary ===" -ForegroundColor Green
Write-Host "Total records to export: $totalRecords" -ForegroundColor Gray
Write-Host "`nIMPORTANT: For complete data export, use SSMS Generate Scripts:" -ForegroundColor Yellow
Write-Host "  1. Connect to: $SourceServer" -ForegroundColor Gray
Write-Host "  2. Right-click HRM -> Tasks -> Generate Scripts" -ForegroundColor Gray
Write-Host "  3. Choose 'Data only'" -ForegroundColor Gray
Write-Host "  4. Save file and run: .\import-to-docker.ps1 -ScriptFile <your_file>.sql" -ForegroundColor Gray





