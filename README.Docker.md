# Docker Setup Guide

## Yêu cầu
- Docker Desktop hoặc Docker Engine
- Docker Compose

## Cách sử dụng

### 1. Build và chạy tất cả services
```bash
docker-compose up -d
```

### 2. Chỉ build lại một service
```bash
docker-compose build backend
docker-compose up -d backend
```

### 3. Xem logs
```bash
# Tất cả services
docker-compose logs -f

# Chỉ backend
docker-compose logs -f backend

# Chỉ frontend
docker-compose logs -f frontend

# Chỉ SQL Server
docker-compose logs -f sqlserver
```

### 4. Dừng services
```bash
docker-compose down
```

### 5. Dừng và xóa volumes (xóa database)
```bash
docker-compose down -v
```

### 6. Rebuild từ đầu
```bash
docker-compose down -v
docker-compose build --no-cache
docker-compose up -d
```

## Services

### Backend API
- URL: http://localhost:5242
- Swagger: http://localhost:5242/swagger
- Port: 5242 (mapped to 8080 in container)

### Frontend MVC
- URL: http://localhost:8080
- HTTPS: https://localhost:8081
- Ports: 8080 (HTTP), 8081 (HTTPS)

### SQL Server
- Server: localhost,1433
- Username: sa
- Password: YourStrong@Passw0rd
- Database: HRM (cần tạo thủ công hoặc chạy migrations)

## Database Setup

### 1. Kết nối đến SQL Server
```bash
docker exec -it hrms-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd
```

### 2. Tạo database
```sql
CREATE DATABASE HRM;
GO
```

### 3. Chạy migrations (từ container backend)
```bash
docker exec -it hrms-backend dotnet ef database update --project /app
```

Hoặc từ máy local (nếu đã cài .NET SDK):
```bash
cd SEP490_G161_Fall2025_HRMS
dotnet ef database update
```

## Environment Variables

Có thể override các biến môi trường trong `docker-compose.override.yml`:

```yaml
services:
  backend:
    environment:
      - ConnectionStrings__MyCnn=Server=sqlserver,1433;Database=HRM;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;
```

## Troubleshooting

### Backend không kết nối được database
- Kiểm tra SQL Server đã chạy: `docker-compose ps`
- Kiểm tra connection string trong environment variables
- Đảm bảo database đã được tạo

### Frontend không kết nối được backend
- Kiểm tra `ApiSettings__PublicUrl` trong frontend environment
- Trong Docker, sử dụng service name: `http://backend:8080`
- Kiểm tra network: `docker network inspect hrms_solution_hrms-network`

### Port đã được sử dụng
- Thay đổi ports trong `docker-compose.yml`
- Hoặc dừng service đang dùng port đó

## CI/CD

Project đã được cấu hình với GitHub Actions:
- Tự động build và test khi push code
- Tự động build Docker images và push lên GitHub Container Registry
- Workflow files: `.github/workflows/ci-cd.yml` và `.github/workflows/docker-compose.yml`






