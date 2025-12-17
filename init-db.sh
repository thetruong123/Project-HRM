#!/bin/bash
# Wait for SQL Server to be ready
until /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q "SELECT 1" -C 2>/dev/null
do
  echo "Waiting for SQL Server to start..."
  sleep 2
done

# Create database if it doesn't exist
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -C -Q "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HRM') CREATE DATABASE HRM" 2>/dev/null

echo "Database HRM initialized"






