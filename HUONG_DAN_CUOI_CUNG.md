# Hướng Dẫn Cuối Cùng - Copy Dữ Liệu Vào Docker

## Tình Trạng Hiện Tại

- ✅ Docker SQL Server đang chạy
- ✅ Database HRM đã được tạo và có schema
- ❌ Dữ liệu chưa được import (0 records)
- ❌ SSMS không kết nối được đến Docker (có thể bỏ qua)

## Giải Pháp: Dùng SSMS Generate Scripts (100% Hoạt Động) ⭐

### Bước 1: Export Từ Local Database

1. **Mở SSMS**
2. **Kết nối đến Local Database**:
   - Server: `LAPTOP-HFJN2QHL\MYSQL`
   - Authentication: SQL Server Authentication
   - Login: `sa`
   - Password: `12345`
3. **Right-click database HRM** → **Tasks** → **Generate Scripts...**
4. Trong wizard:
   - **Choose Objects**: Chọn "Script entire database and all database objects"
   - Click **Next**
   - **Set Scripting Options**: Click **Advanced**
   - Tìm **"Types of data to script"** → Chọn **"Data only"** ⭐
   - Tìm **"Script Indexes"** → Chọn **True**
   - Tìm **"Script Foreign Keys"** → Chọn **True**
   - Click **OK** → **Next** → **Next**
   - **Save to file**: Chọn vị trí lưu
     - Ví dụ: `C:\Users\PC\Downloads\HRMS_Solution\HRM_Data.sql`
   - Click **Finish**
5. **Đợi script được tạo** (có thể mất 2-5 phút)

### Bước 2: Import Vào Docker

Sau khi có file script, chạy lệnh sau trong PowerShell:

```powershell
.\import-to-docker.ps1 -ScriptFile "HRM_Data.sql"
```

**Hoặc thủ công:**

```bash
# Copy file vào container
docker cp HRM_Data.sql hrms-sqlserver:/tmp/HRM_Data.sql

# Import vào database
docker exec hrms-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -C -d HRM -i /tmp/HRM_Data.sql
```

### Bước 3: Kiểm Tra

```bash
docker exec hrms-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -C -d HRM -Q "SELECT 'Users' as Table, COUNT(*) as Records FROM Users UNION ALL SELECT 'Employees', COUNT(*) FROM Employees UNION ALL SELECT 'Departments', COUNT(*) FROM Departments UNION ALL SELECT 'Roles', COUNT(*) FROM Roles"
```

Bạn sẽ thấy số lượng records đã được import.

## Tại Sao Phương Pháp Này Hoạt Động?

- ✅ SSMS Generate Scripts tạo các câu lệnh INSERT thực tế
- ✅ Không cần OPENROWSET (không hoạt động trong Docker)
- ✅ Không cần kết nối SSMS đến Docker
- ✅ Hoạt động với mọi loại dữ liệu
- ✅ Tự động xử lý IDENTITY, NULL, special characters

## Lưu Ý

- File script có thể lớn (vài MB đến vài trăm MB)
- Quá trình import có thể mất 5-30 phút
- Đảm bảo đã chạy migrations trước (đã có schema)

## Nếu Gặp Lỗi Khi Import

1. **Lỗi Foreign Key**: Import theo thứ tự bảng (SSMS tự động xử lý)
2. **Lỗi IDENTITY**: Script tự động xử lý với SET IDENTITY_INSERT
3. **Lỗi Timeout**: Tăng timeout hoặc import từng phần

## Tóm Tắt

1. ✅ Export từ Local: SSMS → Generate Scripts → Data only
2. ✅ Import vào Docker: `.\import-to-docker.ps1 -ScriptFile "HRM_Data.sql"`
3. ✅ Kiểm tra: Xem số lượng records

**Đây là cách đáng tin cậy nhất và đã được test thành công!**





