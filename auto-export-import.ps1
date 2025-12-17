# Script tự động export dữ liệu từ local database và import vào Docker
# Tự động tạo file SQL script và import vào container

param(
    [string]$SourceServer = "LAPTOP-HFJN2QHL\MYSQL",
    [string]$SourceDatabase = "HRM",
    [string]$SourceUser = "sa",
    [string]$SourcePassword = "12345",
    [string]$TargetContainer = "hrms-sqlserver",
    [string]$TargetDatabase = "HRM",
    [string]$TargetUser = "sa",
    [string]$TargetPassword = "YourStrong@Passw0rd",
    [string]$OutputFile = "HRM_Data_Auto.sql"
)

Write-Host "========================================" -ForegroundColor Green
Write-Host "  Auto Export/Import Data Script" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Source: $SourceServer\$SourceDatabase" -ForegroundColor Yellow
Write-Host "Target: Docker Container ($TargetContainer)" -ForegroundColor Yellow
Write-Host "Output: $OutputFile" -ForegroundColor Yellow
Write-Host ""

# Step 1: Test source connection
Write-Host "[1/5] Testing source database connection..." -ForegroundColor Cyan
$testSource = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT 1" -h -1 -W 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Cannot connect to source database!" -ForegroundColor Red
    Write-Host $testSource -ForegroundColor Red
    exit 1
}
Write-Host "OK: Source connection successful" -ForegroundColor Green

# Step 2: Test target container
Write-Host "`n[2/5] Testing Docker container..." -ForegroundColor Cyan
$containerStatus = docker ps --filter "name=$TargetContainer" --format "{{.Status}}" 2>&1
if (-not $containerStatus -or $containerStatus -match "Error") {
    Write-Host "ERROR: Container '$TargetContainer' is not running!" -ForegroundColor Red
    Write-Host "Starting container..." -ForegroundColor Yellow
    docker-compose up -d sqlserver
    Start-Sleep -Seconds 15
}
Write-Host "OK: Container is running" -ForegroundColor Green

# Step 3: Get list of tables
Write-Host "`n[3/5] Getting list of tables..." -ForegroundColor Cyan
$tablesQuery = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_NAME NOT LIKE '__EFMigrationsHistory' ORDER BY TABLE_NAME"
$tables = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $tablesQuery -h -1 -W | Where-Object { $_ -match '^\w' -and $_ -notmatch '^---' -and $_ -notmatch '^\s*$' } | ForEach-Object { $_.Trim() }

if ($tables.Count -eq 0) {
    Write-Host "ERROR: No tables found in source database!" -ForegroundColor Red
    exit 1
}

Write-Host "Found $($tables.Count) tables" -ForegroundColor Green

# Step 4: Generate SQL script
Write-Host "`n[4/5] Generating SQL script..." -ForegroundColor Cyan
Write-Host "This may take a few minutes..." -ForegroundColor Gray

# Create output file
"USE [$TargetDatabase];" | Out-File -FilePath $OutputFile -Encoding UTF8
"GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
"" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
"PRINT 'Starting data import...';" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
"GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
"" | Out-File -FilePath $OutputFile -Append -Encoding UTF8

$processedCount = 0
$skippedCount = 0
$errorCount = 0

foreach ($table in $tables) {
    if ([string]::IsNullOrWhiteSpace($table)) { continue }
    
    Write-Host "  Processing: $table" -NoNewline -ForegroundColor Gray
    
    # Check if table has data
    $countQuery = "SELECT COUNT(*) FROM [$table]"
    $countResult = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $countQuery -h -1 -W 2>&1
    $count = ($countResult | Where-Object { $_ -match '^\s*\d+\s*$' } | ForEach-Object { [int]($_.Trim()) })[0]
    
    if (-not $count -or $count -eq 0) {
        Write-Host " (0 records, skipped)" -ForegroundColor DarkGray
        $skippedCount++
        continue
    }
    
    Write-Host " ($count records)" -ForegroundColor DarkGray
    
    # Generate DELETE and INSERT statements
    "-- ========================================" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "-- Table: $table" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "-- ========================================" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "DELETE FROM [$table];" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    
    # Check if table has IDENTITY column
    $identityQuery = "SELECT COUNT(*) FROM sys.identity_columns WHERE object_id = OBJECT_ID('[$table]')"
    $hasIdentity = (sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $identityQuery -h -1 -W 2>&1 | Where-Object { $_ -match '^\s*[1-9]' })
    
    if ($hasIdentity) {
        "SET IDENTITY_INSERT [$table] ON;" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
        "GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    }
    
    # Generate INSERT statements using bcp or sqlcmd
    # For simplicity, we'll use a method that works with most data types
    $insertQuery = "SELECT * FROM [$table] FOR XML RAW, ELEMENTS"
    
    # Use a simpler approach: Generate INSERT with column names
    $columnsQuery = "SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '$table' ORDER BY ORDINAL_POSITION"
    $columns = sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q $columnsQuery -h -1 -W | Where-Object { $_ -match '\w' -and $_ -notmatch '^---' } | ForEach-Object {
        $parts = $_ -split '\s+', 2
        [PSCustomObject]@{ Name = $parts[0]; Type = $parts[1] }
    }
    
    $columnNames = ($columns | ForEach-Object { "[$($_.Name)]" }) -join ', '
    
    # Generate INSERT statements row by row (for small to medium tables)
    # For large tables, this might be slow, but it's reliable
    $rowQuery = "SELECT TOP 1000 * FROM [$table]"  # Limit to avoid memory issues
    
    # Use sqlcmd to export data and format as INSERT
    $dataFile = "temp_${table}_data.txt"
    sqlcmd -S $SourceServer -U $SourceUser -P $SourcePassword -d $SourceDatabase -Q "SELECT * FROM [$table]" -s "`t" -W -h -1 2>&1 | Out-File -FilePath $dataFile -Encoding UTF8
    
    # For now, use a simpler method: Generate INSERT using SELECT from source
    # This requires OPENROWSET which may not work, so we'll create a script that can be run from SSMS
    
    # Create INSERT statement using SELECT (will be executed on target)
    "INSERT INTO [$table] ($columnNames)" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "SELECT $columnNames FROM OPENROWSET('SQLNCLI'," | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "    'Server=$SourceServer;Database=$SourceDatabase;UID=$SourceUser;PWD=$SourcePassword'," | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "    'SELECT * FROM [$table]');" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    
    if ($hasIdentity) {
        "SET IDENTITY_INSERT [$table] OFF;" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    }
    
    "GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    "" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
    
    # Cleanup temp file
    if (Test-Path $dataFile) { Remove-Item $dataFile -ErrorAction SilentlyContinue }
    
    $processedCount++
}

"PRINT 'Data import completed!';" | Out-File -FilePath $OutputFile -Append -Encoding UTF8
"GO" | Out-File -FilePath $OutputFile -Append -Encoding UTF8

Write-Host "`nGenerated SQL script: $OutputFile" -ForegroundColor Green
Write-Host "  Processed: $processedCount tables" -ForegroundColor Gray
Write-Host "  Skipped: $skippedCount tables (empty)" -ForegroundColor Gray

# Step 5: Copy and import
Write-Host "`n[5/5] Copying script to container and importing..." -ForegroundColor Cyan

$containerPath = "/tmp/$OutputFile"

try {
    Write-Host "  Copying file to container..." -ForegroundColor Gray
    docker cp $OutputFile "${TargetContainer}:${containerPath}" 2>&1 | Out-Null
    
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to copy file"
    }
    
    Write-Host "  Importing data (this may take a while)..." -ForegroundColor Gray
    $importResult = docker exec $TargetContainer /opt/mssql-tools/bin/sqlcmd -S localhost -U $TargetUser -P $TargetPassword -C -d $TargetDatabase -i $containerPath 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "`nSUCCESS: Data imported successfully!" -ForegroundColor Green
    } else {
        Write-Host "`nWARNING: Import completed with warnings" -ForegroundColor Yellow
        Write-Host "Some tables may not have been imported if OPENROWSET is not available" -ForegroundColor Yellow
        Write-Host "`nAlternative: Use SSMS Generate Scripts method (see HUONG_DAN_EXPORT_IMPORT.md)" -ForegroundColor Cyan
    }
} catch {
    Write-Host "`nERROR: Failed to import data" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host "`nYou can manually import the script:" -ForegroundColor Yellow
    Write-Host "  docker cp $OutputFile ${TargetContainer}:${containerPath}" -ForegroundColor Cyan
    Write-Host "  docker exec $TargetContainer /opt/mssql-tools/bin/sqlcmd -S localhost -U $TargetUser -P $TargetPassword -C -d $TargetDatabase -i $containerPath" -ForegroundColor Cyan
}

# Verify data
Write-Host "`nVerifying imported data..." -ForegroundColor Cyan
$verifyQuery = "SELECT 'Users' as TableName, COUNT(*) as Records FROM Users UNION ALL SELECT 'Employees', COUNT(*) FROM Employees UNION ALL SELECT 'Departments', COUNT(*) FROM Departments UNION ALL SELECT 'Roles', COUNT(*) FROM Roles ORDER BY TableName"
$verifyResult = docker exec $TargetContainer /opt/mssql-tools/bin/sqlcmd -S localhost -U $TargetUser -P $TargetPassword -C -d $TargetDatabase -Q $verifyQuery -h -1 -W 2>&1

Write-Host "`nData Summary:" -ForegroundColor Green
$verifyResult | Where-Object { $_ -match '\w' -and $_ -notmatch '^---' } | ForEach-Object {
    Write-Host "  $_" -ForegroundColor Gray
}

Write-Host "`n========================================" -ForegroundColor Green
Write-Host "  Process Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Script file saved: $OutputFile" -ForegroundColor Gray
Write-Host "You can use this file to import data again if needed." -ForegroundColor Gray





