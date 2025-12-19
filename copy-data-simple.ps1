# Simple script to copy data from local database to Docker
# Source: LAPTOP-HFJN2QHL\MYSQL
# Target: localhost,1433 (Docker)

$SourceServer = "LAPTOP-HFJN2QHL\MYSQL"
$SourceDatabase = "HRM"
$SourceUser = "sa"
$SourcePassword = "12345"

$TargetServer = "localhost,1433"
$TargetDatabase = "HRM"
$TargetUser = "sa"
$TargetPassword = "YourStrong@Passw0rd"

Write-Host "=== Copy Data from Local to Docker ===" -ForegroundColor Green
Write-Host "Source: $SourceServer\$SourceDatabase" -ForegroundColor Yellow
Write-Host "Target: $TargetServer\$TargetDatabase" -ForegroundColor Yellow
Write-Host ""

# Test source connection
Write-Host "1. Testing source connection..." -ForegroundColor Cyan
$testSource = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT 1" -h -1 -W
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Cannot connect to source database!" -ForegroundColor Red
    exit 1
}
Write-Host "OK: Source connection successful!" -ForegroundColor Green

# Test target connection
Write-Host "`n2. Testing target connection..." -ForegroundColor Cyan
$testTarget = sqlcmd -S $TargetServer -U $TargetUser -P $TargetPassword -d $TargetDatabase -Q "SELECT 1" -h -1 -W
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Cannot connect to target database!" -ForegroundColor Red
    exit 1
}
Write-Host "OK: Target connection successful!" -ForegroundColor Green

# Get list of tables
Write-Host "`n3. Getting list of tables..." -ForegroundColor Cyan
$tablesQuery = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_NAME NOT LIKE '__EFMigrationsHistory' ORDER BY TABLE_NAME"
$tables = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $tablesQuery -h -1 -W | Where-Object { $_ -match '^\w' }

Write-Host "Found $($tables.Count) tables to copy" -ForegroundColor Yellow

$successCount = 0
$errorCount = 0
$skipCount = 0

foreach ($table in $tables) {
    $table = $table.Trim()
    if ([string]::IsNullOrWhiteSpace($table)) { continue }
    
    Write-Host "`n   Copying table: $table" -NoNewline -ForegroundColor Yellow
    
    # Count records in source
    $countQuery = "SELECT COUNT(*) FROM [$table]"
    $count = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $countQuery -h -1 -W | Where-Object { $_ -match '^\d+' } | ForEach-Object { [int]$_ }
    
    if ($count -eq 0) {
        Write-Host " (0 records, skipped)" -ForegroundColor Gray
        $skipCount++
        continue
    }
    
    Write-Host " ($count records)" -ForegroundColor Gray
    
    # Clear target table
    sqlcmd -S $TargetServer -U $TargetUser -P $TargetPassword -d $TargetDatabase -Q "DELETE FROM [$table]" -h -1 > $null 2>&1
    
    # Try to copy using bcp (if available) or generate INSERT statements
    # For now, we'll use a simpler approach: generate INSERT statements
    
    $tempScript = "temp_$table.sql"
    
    # Generate INSERT statements from source
    $generateScript = @"
SET NOCOUNT ON;
SELECT 'INSERT INTO [$table] SELECT ' + 
    STUFF((
        SELECT ', ' + 
            CASE 
                WHEN DATA_TYPE IN ('varchar', 'nvarchar', 'char', 'nchar', 'text', 'ntext', 'date', 'datetime', 'datetime2', 'time', 'uniqueidentifier')
                THEN '''' + REPLACE(CAST(COLUMN_NAME AS VARCHAR), '''', '''''') + ''''
                ELSE CAST(COLUMN_NAME AS VARCHAR)
            END
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = '$table'
        FOR XML PATH('')
    ), 1, 2, '') + ' FROM [$table];'
"@
    
    # Simple approach: Use sqlcmd to export and import
    # Export to file
    $exportFile = "temp_${table}_export.txt"
    sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT * FROM [$table]" -s "`t" -W -h -1 | Out-File -FilePath $exportFile -Encoding UTF8 -ErrorAction SilentlyContinue
    
    # For complex data, we'll use a different method
    # Create a SQL script that uses linked server or direct INSERT
    
    # Try direct INSERT with SELECT from OPENROWSET (may not work if not configured)
    $insertScript = @"
SET IDENTITY_INSERT [$table] ON;
INSERT INTO [$table] 
SELECT * FROM OPENROWSET('SQLNCLI', 
    'Server=$SourceServer;Database=$SourceDatabase;UID=$SourceUser;PWD=$SourcePassword', 
    'SELECT * FROM [$table]');
SET IDENTITY_INSERT [$table] OFF;
"@
    
    $result = sqlcmd -S $TargetServer -U $TargetUser -P $TargetPassword -d $TargetDatabase -Q $insertScript -h -1 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "     SUCCESS!" -ForegroundColor Green
        $successCount++
    } else {
        Write-Host "     WARNING: OPENROWSET may not work. Try using SSMS Generate Scripts method." -ForegroundColor Yellow
        $errorCount++
    }
    
    # Cleanup temp files
    if (Test-Path $exportFile) { Remove-Item $exportFile -ErrorAction SilentlyContinue }
    if (Test-Path $tempScript) { Remove-Item $tempScript -ErrorAction SilentlyContinue }
}

Write-Host "`n=== Results ===" -ForegroundColor Green
Write-Host "Success: $successCount tables" -ForegroundColor Green
Write-Host "Skipped: $skipCount tables (empty)" -ForegroundColor Gray
Write-Host "Errors: $errorCount tables" -ForegroundColor $(if ($errorCount -gt 0) { "Yellow" } else { "Green" })

Write-Host "`nNote:" -ForegroundColor Cyan
Write-Host "If some tables failed, use SSMS Generate Scripts method (see HUONG_DAN_COPY_DU_LIEU.md)" -ForegroundColor Gray





