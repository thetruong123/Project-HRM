# Giải Pháp Cuối Cùng: Copy Dữ Liệu Vào Docker

## Vấn Đề
OPENROWSET không hoạt động trong Docker SQL Server, nên cần phương pháp khác.

## Giải Pháp: Dùng SSMS Generate Scripts (100% Hoạt Động) ⭐

### Bước 1: Export Từ Local Database

1. **Mở SSMS**
2. **Kết nối đến**: `LAPTOP-HFJN2QHL\MYSQL`
   - User: `sa`, Password: `12345`
3. **Right-click database HRM** → **Tasks** → **Generate Scripts...**
4. Trong wizard:
   - **Choose Objects**: "Script entire database and all database objects"
   - **Next** → **Set Scripting Options** → **Advanced**
   - **"Types of data to script"**: Chọn **"Data only"** ⭐
   - **"Script Indexes"**: True
   - **"Script Foreign Keys"**: True
   - Click **OK** → **Next** → **Next**
   - **Save to file**: Chọn vị trí (ví dụ: `C:\Users\PC\Downloads\HRMS_Solution\HRM_Data.sql`)
   - Click **Finish**
5. Đợi script được tạo (có thể mất vài phút)

### Bước 2: Import Vào Docker

Sau khi có file script, chạy lệnh:

```powershell
.\import-to-docker.ps1 -ScriptFile "HRM_Data.sql"
```

Hoặc thủ công:

```bash
# Copy vào container
docker cp HRM_Data.sql hrms-sqlserver:/tmp/HRM_Data.sql

# Import
docker exec hrms-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P YourStrong@Passw0rd -C \
  -d HRM -i /tmp/HRM_Data.sql
```

### Bước 3: Kiểm Tra

```bash
docker exec hrms-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P YourStrong@Passw0rd -C \
  -d HRM -Q "SELECT 'Users' as Table, COUNT(*) as Records FROM Users UNION ALL SELECT 'Employees', COUNT(*) FROM Employees UNION ALL SELECT 'Departments', COUNT(*) FROM Departments"
```

## Tại Sao Phương Pháp Này Hoạt Động?

- ✅ SSMS Generate Scripts tạo các câu lệnh INSERT thực tế
- ✅ Không cần OPENROWSET
- ✅ Hoạt động với mọi loại dữ liệu
- ✅ Tự động xử lý IDENTITY columns
- ✅ Tự động escape special characters

## Lưu Ý

- File script có thể rất lớn (vài MB đến vài trăm MB)
- Quá trình import có thể mất 5-30 phút tùy dữ liệu
- Đảm bảo database HRM đã có schema (đã chạy migrations)





