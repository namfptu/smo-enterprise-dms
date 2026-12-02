# Kế Hoạch Setup Dự Án `SMR_API` Chạy Local (SQL Server + ReactJS Ant Design)

Tài liệu này mô tả từng bước để cấu hình dự án **SMR_API (.NET 8)** chạy ở môi trường local với **SQL Server**, dọn dẹp các file dư thừa và sẵn sàng kết nối với Frontend **ReactJS + Ant Design**.

---

## 1. Thông số mục tiêu (Local)
- **Database:** SQL Server (`MSMS`), sử dụng connection key `"Default"`:
  ```json
  {
    "ConnectionStrings": {
      "Default": "Server=localhost;Database=MSMS;User Id=sa;Password=123;TrustServerCertificate=True"
    }
  }
  ```
- **Backend URL (HTTP để tránh lỗi SSL với ReactJS local):** `http://localhost:5203` (và `https://localhost:4008`)
- **Swagger:** `http://localhost:5203/swagger`

---

## 2. Dọn dẹp các file & cấu hình dư thừa

Kiểm tra và xóa/gỡ bỏ các thành phần không cần thiết cho môi trường chạy local:

1. **File rỗng / file tạm:**
   - Xóa `DMS.API/output.txt` (hiện đang là file rỗng).
2. **File CI/CD & Docker (chỉ xóa nếu chỉ chạy local thuần, không deploy container/Jenkins):**
   - `Jenkinsfile`
   - `DMS.API/Dockerfile`
   - `.dockerignore`
3. **Code/Folder đã bị loại trừ khỏi build trong `DMS.BUSINESS/DMS.BUSINESS.csproj`:**
   - Kiểm tra xem các thư mục `DMS.BUSINESS/Common/SO/` và `DMS.BUSINESS/Dtos/API/` có tồn tại không (hiện đang bị `<Compile Remove=... />` trong `.csproj`); nếu không còn dùng thì xóa bỏ cho gọn.
4. **Package dư thừa trong `DMS.API/DMS.API.csproj` (tùy chọn):**
   - Kiểm tra `Hangfire.Oracle.Core` (dòng 27): dự án hiện kết nối **SQL Server** qua `UseSqlServer`, không dùng Oracle; có thể gỡ nếu không sử dụng Hangfire với Oracle.
5. **Controller không sử dụng (tùy chọn):**
   - Kiểm tra `DMS.API/Controllers/CM/DeepSeekController.cs`: nếu không tích hợp AI DeepSeek ở local thì có thể xóa hoặc giữ nguyên (không ảnh hưởng khi khởi động app).

---

## 3. Chỉnh sửa cấu hình trong Source Code

### 3.1. Đổi ConnectionString key từ `"Connection"` sang `"Default"`
- Mở file `DMS.BUSINESS/ServiceExtension.cs` (dòng 18):
  - **Hiện tại:**
    ```csharp
    services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("Connection")));
    ```
  - **Sửa thành:**
    ```csharp
    services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("Default")));
    ```

### 3.2. Kiểm tra `DMS.API/Properties/launchSettings.json`
- Hiện tại profile `http` đang trỏ `https://localhost:4008`, còn profile `https` chạy `https://localhost:4008;http://localhost:5203`.
- Sửa profile `http` thành `http://localhost:5203` (hoặc chạy bằng profile `https`) để FE ReactJS gọi trực tiếp qua HTTP mà không gặp lỗi chứng chỉ SSL tự ký trên trình duyệt.

### 3.3. Kiểm tra `DMS.API/Program.cs` (MinIO fallback khi chạy local)
- Hiện tại `Program.cs` (dòng 55–63) parse `Minio:Port` và `Minio:UseSSL` trực tiếp khi đăng ký `IMinioClient`.
- Chỉ cần khai báo đầy đủ section `Minio` trong `appsettings.json` (kể cả giá trị giả nếu chưa chạy MinIO server local) thì app sẽ khởi động bình thường. Chỉ các API upload/tải file MinIO mới cần MinIO server thật.

---

## 4. Tạo file `DMS.API/appsettings.json`

Do `.gitignore` đang chặn `*.json` nên repo chưa có `appsettings.json`. Tạo mới file `DMS.API/appsettings.json` với nội dung:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=MSMS;User Id=sa;Password=123;TrustServerCertificate=True"
  },
  "JWT": {
    "Key": "DMS_Local_Secret_Key_Must_Be_At_Least_32_Chars_Long_2026",
    "Issuer": "DMS_Local",
    "Audience": "DMS_Client",
    "Subject": "DMS_Auth",
    "ExpireToken": "60",
    "ExpireRefreshToken": "7"
  },
  "Minio": {
    "Endpoint": "localhost",
    "Port": "9000",
    "AccessKey": "minioadmin",
    "SecretKey": "minioadmin",
    "UseSSL": "false",
    "BucketName": "dms-local"
  },
  "NLog": {
    "throwConfigExceptions": true,
    "targets": {
      "console": {
        "type": "Console"
      }
    },
    "rules": [
      {
        "logger": "*",
        "minLevel": "Info",
        "writeTo": "console"
      }
    ]
  }
}
```

> **Lưu ý:** Nếu bạn muốn commit file cấu hình mẫu lên Git, hãy cân nhắc tạo thêm `DMS.API/appsettings.Example.json` hoặc điều chỉnh rule `*.json` trong `.gitignore` (tránh commit password thật).

---

## 5. Khởi tạo Database SQL Server (`MSMS`) & Seed Data

Chạy lệnh từ thư mục gốc `SMR_API`:

```bash
dotnet restore DMS.sln
dotnet build DMS.sln
dotnet ef database update --project DMS.CORE --startup-project DMS.API
```

- **Tài khoản đăng nhập mặc định:** `AppDbContext.OnModelCreating` hiện chưa seed sẵn user admin. Sau khi migrate thành công, cần kiểm tra bảng `tblAdAccount` (và các bảng phân quyền liên quan như `tblAdAccountGroup`, `tblAdRight`, `tblAdMenu`) để insert tối thiểu 1 tài khoản admin phục vụ đăng nhập từ FE.

---

## 6. Kiểm tra & Kết nối với Frontend ReactJS + Ant Design

1. **Chạy Backend:**
   ```bash
   dotnet run --project DMS.API --launch-profile https
   ```
   Mở trình duyệt vào `http://localhost:5203/swagger` để xác nhận API hoạt động.

2. **CORS:**
   - `Program.cs` đã mở sẵn `CorsPolicy` (`SetIsOriginAllowed(_ => true)`, `AllowAnyMethod`, `AllowAnyHeader`, `AllowCredentials`, expose `Content-Disposition`), **không cần sửa thêm** khi gọi từ ReactJS (`localhost:3000` / `localhost:5173`).

3. **Cấu hình phía FE ReactJS + Ant Design:**
   - Trỏ `baseURL` của Axios về `http://localhost:5203`.
   - Gắn header `Authorization: Bearer <accessToken>` trong request interceptor và xử lý refresh token khi nhận HTTP `401`.
   - Nếu dùng thông báo/cập nhật realtime, kết nối `@microsoft/signalr` tới `/Refresh` và `/NotificationHub`.
