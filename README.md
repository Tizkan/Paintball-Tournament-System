# Paintball League – Hệ Thống Quản Lý Giải Đấu Súng Sơn

Hệ thống web quản lý và điều hành giải đấu Paintball chuyên nghiệp xây dựng bằng **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, **MySQL 8.0**, tích hợp **Trợ lý ảo AI (Gemini API + dự phòng nội bộ từ DB)** với cơ chế tự động chuyển tiếp sang **Bộ phận CSND & Hỗ trợ**, đóng gói triển khai bằng **Docker Compose** và kiểm thử tự động (**CI/CD GitHub Actions**).

---

## 1. Tính năng chính theo 5 vai trò

| Vai trò | Chức năng chính |
|---|---|
| **Khách / Khán giả** | Xem trang chủ, danh sách giải đấu, lịch thi đấu, bảng xếp hạng, đội tuyển, điều lệ giải, quy định an toàn; gửi yêu cầu tổ chức giải mới; hỏi đáp với Trợ lý AI. |
| **Đội trưởng (Captain)** | Đăng ký tài khoản, tạo/sửa đội tuyển, quản lý danh sách vận động viên, gửi hồ sơ đăng ký giải đấu và theo dõi lịch thi đấu của đội. |
| **Ban Tổ Chức (Organizer)** | Xem tổng quan giải, duyệt/từ chối đội đăng ký (tự động chia bảng theo công thức chuẩn), quản lý và phân công trọng tài, xếp lịch sân/giờ (tự kiểm tra trùng lịch), duyệt/trả kết quả trận đấu. |
| **Trọng tài (Referee)** | Xem danh sách trận đấu được phân công, nhập tỷ số (lưu nháp hoặc gửi BTC phê duyệt). |
| **Admin hệ thống** | Duyệt/từ chối yêu cầu mở giải (tự động khởi tạo giải, chia bảng, sinh tài khoản BTC/Trọng tài và gửi email qua Gmail OAuth2), quản lý giải đấu, sân đấu, lịch thi đấu và tài khoản người dùng. |
| **Trợ lý ảo AI & CSND** | Widget chat nổi toàn trang trả lời trực tiếp dữ liệu giải đấu, công thức chia bảng, điều lệ, an toàn, kiến thức Paintball 3v3/5v5/X-Ball; tự động chuyển tiếp thẻ liên hệ **Bộ phận CSND** khi gặp khiếu nại, lỗi kỹ thuật, lệ phí hoặc sửa đội sau khi chốt lịch; từ chối lịch sự câu hỏi ngoài lề. |

---

## 2. Công nghệ sử dụng

- **Backend:** ASP.NET Core MVC (.NET 10), Entity Framework Core 9, Pomelo MySQL Provider
- **Database:** MySQL 8.0 (Code-First Migrations)
- **Bảo mật:** Cookie Authentication (`HttpOnly`, `SameSite=Strict`), `PasswordHasher`, Anti-Forgery Token (CSRF), Brute-force lockout (khóa tạm 15 phút sau 5 lần sai), ép đổi mật khẩu lần đầu cho tài khoản BTC/Trọng tài
- **Tích hợp ngoài:** Gmail API (OAuth2), Google Gemini API (`gemini-2.5-flash` + local DB fallback)
- **Kiểm thử:** xUnit – Unit Tests & Live HTTP Automation Tests
- **Triển khai & Giám sát:** Docker (multi-stage build), Docker Compose, GitHub Actions CI/CD, Health Check (`/health`), Structured Request Logging (`ILogger`)

---

## 3. Hướng dẫn triển khai & chạy hệ thống

### Cách 1: Chạy nhanh bằng Docker Compose *(Khuyên dùng cho triển khai)*

```bash
# 1. Tạo file biến môi trường từ mẫu (tùy chọn, có thể sửa mật khẩu / Gemini API key)
cp .env.example .env

# 2. Build và khởi chạy đồng thời Web (.NET 10) + MySQL 8.0
docker compose up --build -d

# 3. Kiểm tra trạng thái container và log
docker compose ps
docker compose logs -f web
```

- Ứng dụng chạy tại: **http://localhost:8080**
- Health check giám sát: **http://localhost:8080/health**
- Tài khoản Admin mặc định (khi bật `Database__SeedDefaultAdmin=true`): `admin` / `Admin@123`

Dừng hệ thống:
```bash
docker compose down
```

### Cách 2: Chạy Local (Development)

**Yêu cầu:** .NET 10 SDK và MySQL 8.0.

```powershell
# 1. Cấu hình chuỗi kết nối MySQL bằng User Secrets (không lưu mật khẩu trong code)
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=paintball;Uid=root;Pwd=YOUR_PASSWORD;"

# (Tùy chọn) Bật Gemini API thật cho Trợ lý ảo AI
dotnet user-secrets set "AiAssistant:ApiKey" "YOUR_GEMINI_API_KEY"

# 2. Áp dụng Migration tạo cơ sở dữ liệu
dotnet ef database update

# 3. Chạy ứng dụng
dotnet run
```

Truy cập: **http://localhost:5171** (hoặc **https://localhost:7188**).

---

## 4. Build, Configuration, Environment & Monitoring

- **Build & Publish bản phát hành:**
  ```bash
  dotnet restore Paintball.csproj
  dotnet build Paintball.csproj -c Release --no-restore
  dotnet publish Paintball.csproj -c Release -o ./publish --no-restore
  ```
- **Configuration & Environment:**
  - `appsettings.json`: cấu hình mặc định chung (`AiAssistant`, `Support`, `Logging`).
  - `appsettings.Production.json`: tối ưu log và bảo mật cho môi trường `Production`.
  - `.env.example`: mẫu biến môi trường cho Docker/Deployment (`ASPNETCORE_ENVIRONMENT`, `ConnectionStrings__Default`, `Security__RequireHttps`, `Database__AutoMigrate`, `AiAssistant__ApiKey`...).
- **Monitoring cơ bản:**
  - Endpoint `GET /health` trả JSON trạng thái `Healthy` (`200 OK`) hoặc `Unhealthy` (`503`) kèm trạng thái kết nối MySQL, môi trường chạy và thời gian hoạt động (`uptimeSeconds`).
  - `RequestMonitor` middleware ghi log thời gian xử lý (ms) và HTTP status cho mọi request động qua `ILogger`.

---

## 5. Kiểm thử (Unit Tests & Automation Tests)

```powershell
# Chạy toàn bộ Unit Tests (không cần MySQL)
dotnet test tests/Paintball.Tests/Paintball.Tests.csproj --filter "FullyQualifiedName!~Automation"

# Chạy toàn bộ cả Unit Tests + Automation Tests (cần MySQL cục bộ)
dotnet test tests/Paintball.Tests/Paintball.Tests.csproj
```

Tài liệu kiểm thử chi tiết nằm trong thư mục [`docs/`](docs/):
- `Paintball_TestPlan.docx`
- `Paintball_TestCases.xlsx`
- `Paintball_TestReport.docx`

---

## 6. Cấu trúc nhánh Gitflow

- `main`: Bản phát hành ổn định để nộp và triển khai.
- `dev`: Nhánh tích hợp chính trong quá trình phát triển.
- `feature/*`: Nhánh phát triển từng nhóm chức năng (`auth-and-layout`, `home-public-portal`, `admin-management`, `organizer-operations`, `captain-and-referee`, `ai-assistant`, `deployment-and-monitoring`).
- `test/*`: Nhánh kiểm thử tự động và kiểm thử đơn vị.
- `fix/*`: Nhánh sửa lỗi.
