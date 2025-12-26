# Models Directory

## File cần thiết

File `arcface_r100.onnx` (130.29 MB) là model machine learning cho tính năng nhận diện khuôn mặt.

**File này không được commit vào Git vì vượt quá giới hạn 100 MB của GitHub.**

## Cách tải file model

### Tùy chọn 1: Tải từ nguồn gốc
1. Tải model ArcFace từ các nguồn công khai (ví dụ: InsightFace, Model Zoo)
2. Đặt file vào thư mục `Models/` với tên `arcface_r100.onnx`

### Tùy chọn 2: Sử dụng Git LFS (nếu cần)
Nếu bạn muốn lưu file trong Git repository:
```bash
git lfs install
git lfs track "*.onnx"
git add .gitattributes
git add SEP490_G161_Fall2025_HRMS/Models/arcface_r100.onnx
git commit -m "Add model file with Git LFS"
```

### Tùy chọn 3: Lưu trữ riêng
- Lưu file trên Google Drive, OneDrive, hoặc dịch vụ lưu trữ khác
- Tạo script tự động tải khi deploy
- Sử dụng environment variable để chỉ định đường dẫn đến model

## Cấu trúc thư mục Models

```
Models/
├── arcface_r100.onnx          # Model nhận diện khuôn mặt (KHÔNG commit)
├── haarcascade_frontalface_default.xml  # Cascade classifier cho face detection
└── README.md                   # File này
```

## Lưu ý

- File `arcface_r100.onnx` phải có trong thư mục `Models/` khi chạy ứng dụng
- File này được sử dụng bởi `FaceEmbeddingService` để tạo embedding vector từ ảnh khuôn mặt
- Đảm bảo file tồn tại trước khi deploy ứng dụng

