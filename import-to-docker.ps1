# Script to import data into Docker SQL Server container
# Usage: .\import-to-docker.ps1 -ScriptFile "HRM_Data.sql"

param(
    [Parameter(Mandatory=$true)]
    [string]$ScriptFile,
    
    [string]$ContainerName = "hrms-sqlserver",
    [string]$Database = "HRM",
    [string]$User = "sa",
    [string]$Password = "YourStrong@Passw0rd"
)

Write-Host "=== Import Data to Docker Container ===" -ForegroundColor Green
Write-Host "Container: $ContainerName" -ForegroundColor Yellow
Write-Host "Database: $Database" -ForegroundColor Yellow
Write-Host "Script File: $ScriptFile" -ForegroundColor Yellow
Write-Host ""

# Check if script file exists
if (-not (Test-Path $ScriptFile)) {
    Write-Host "ERROR: Script file not found: $ScriptFile" -ForegroundColor Red
    Write-Host "Please provide the path to your SQL script file." -ForegroundColor Yellow
    exit 1
}

Write-Host "Step 1: Checking container status..." -ForegroundColor Cyan
$containerStatus = docker ps --filter "name=$ContainerName" --format "{{.Status}}"
if (-not $containerStatus) {
    Write-Host "ERROR: Container '$ContainerName' is not running!" -ForegroundColor Red
    Write-Host "Starting container..." -ForegroundColor Yellow
    docker-compose up -d sqlserver
    Start-Sleep -Seconds 10
}

Write-Host "OK: Container is running" -ForegroundColor Green

Write-Host "`nStep 2: Copying script file to container..." -ForegroundColor Cyan
$containerPath = "/tmp/$(Split-Path $ScriptFile -Leaf)"

try {
    docker cp $ScriptFile "${ContainerName}:${containerPath}"
    Write-Host "OK: File copied to container" -ForegroundColor Green
} catch {
    Write-Host "ERROR: Failed to copy file to container" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

Write-Host "`nStep 3: Importing data into database..." -ForegroundColor Cyan
Write-Host "This may take a few minutes depending on data size..." -ForegroundColor Gray

$importCommand = "docker exec $ContainerName /opt/mssql-tools/bin/sqlcmd -S localhost -U $User -P $Password -C -d $Database -i $containerPath"

try {
    Invoke-Expression $importCommand
    $exitCode = $LASTEXITCODE
    
    if ($exitCode -eq 0) {
        Write-Host "`nSUCCESS: Data imported successfully!" -ForegroundColor Green
    } else {
        Write-Host "`nWARNING: Import completed with exit code $exitCode" -ForegroundColor Yellow
        Write-Host "Please check the output above for any errors." -ForegroundColor Yellow
    }
} catch {
    Write-Host "ERROR: Failed to import data" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

Write-Host "`nStep 4: Verifying data..." -ForegroundColor Cyan
$verifyQuery = "SELECT 'Users' as TableName, COUNT(*) as Records FROM Users UNION ALL SELECT 'Employees', COUNT(*) FROM Employees UNION ALL SELECT 'Departments', COUNT(*) FROM Departments UNION ALL SELECT 'Roles', COUNT(*) FROM Roles ORDER BY TableName"

$verifyResult = docker exec $ContainerName /opt/mssql-tools/bin/sqlcmd -S localhost -U $User -P $Password -C -d $Database -Q $verifyQuery -h -1 -W

Write-Host "`nData Summary:" -ForegroundColor Green
$verifyResult | Where-Object { $_ -match '\w' } | ForEach-Object {
    Write-Host "  $_" -ForegroundColor Gray
}

Write-Host "`n=== Import Complete ===" -ForegroundColor Green
Write-Host "You can now connect to the database and verify the data." -ForegroundColor Gray





