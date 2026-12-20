# Paintball League: Tài liệu tổng quan, cài đặt và hướng dẫn hệ thống

## 1. Thông tin dự án

| Hạng mục | Nội dung |
|---|---|
| Tên đề tài | Hệ thống quản lý và tổ chức giải đấu bắn súng sơn Paintball (Paintball League) |
| Đơn vị đào tạo | Trường Đại học Quy Nhơn |
| Học phần | Thực hành Chuyên ngành Công nghệ phần mềm |
| Giảng viên hướng dẫn | TS. Phạm Văn Việt |
| Sinh viên thực hiện | Võ Trọng Tín (MSSV: 4651050275) |
| Phiên bản phát hành | 1.0.0 |
| Kho mã nguồn | https://github.com/Tizkan/Paintball-Tournament-System |
| Nhánh phát hành chính | `main` |

## 2. Giới thiệu tổng quan

Paintball League là ứng dụng web số hóa toàn bộ vòng đời tổ chức giải đấu súng sơn (Paintball), từ lúc người dùng gửi yêu cầu tạo giải mới đến khi hoàn tất lịch thi đấu, chốt tỷ số và tuyên bố kết thúc giải.

Hệ thống thay thế quy trình quản lý rời rạc bằng bảng tính hay nhóm nhắn tin bằng một nền tảng tập trung:

- Công khai thông tin giải đấu, lịch thi đấu, bảng xếp hạng, đội tuyển, điều lệ giải và quy định an toàn sân bắn.
- Phân quyền rõ ràng cho năm nhóm người dùng: Khách (Guest), Đội trưởng (Captain), Ban Tổ Chức giải (Organizer), Trọng tài (Referee) và Quản trị viên hệ thống (Admin).
- Tự động tính số bảng đấu và số trận dựa trên số đội đăng ký, chia đội vào bảng cân bằng, sinh cặp đấu vòng tròn và kiểm tra chống trùng giờ trên cùng sân hoặc cùng đội.
- Tích hợp Trợ lý ảo AI theo cơ chế lai (Google Gemini API kết hợp bộ đọc dữ liệu trực tiếp từ MySQL) kèm cơ chế tự động chuyển tiếp các yêu cầu phức tạp sang Bộ phận CSND.
- Đóng gói sẵn bằng Docker Compose, tích hợp kiểm thử tự động trên GitHub Actions (CI/CD) và cung cấp endpoint giám sát sức khỏe ứng dụng `/health`.

## 3. Công nghệ sử dụng và cấu trúc mã nguồn

### 3.1 Ngăn xếp công nghệ (Tech Stack)

| Thành phần | Công nghệ / Phiên bản | Vai trò trong hệ thống |
|---|---|---|
| Nền tảng Web | ASP.NET Core MVC (.NET 10) | Định tuyến, Controller, Razor Views, xác thực Cookie, chống CSRF. |
| ORM & Migration | Entity Framework Core 9 + Pomelo.EntityFrameworkCore.MySql | Truy vấn LINQ, ánh xạ thực thể và quản lý lược đồ Code-First. |
| Cơ sở dữ liệu | MySQL 8.0 | Lưu trữ quan hệ 18 bảng nghiệp vụ kèm khóa ngoại, index và ràng buộc `CHECK`. |
| Giao diện (Frontend) | Razor Views, Bootstrap 5, Custom Dark CSS, Vanilla JS | Giao diện nền tối đồng nhất có video nền, modal xác nhận, thông báo và widget chat AI. |
| Tích hợp ngoài | Gmail API (OAuth2), Google Gemini API (`gemini-2.5-flash`) | Gửi email cấp tài khoản BTC/Trọng tài khi duyệt giải; trả lời hội thoại AI. |
| Kiểm thử tự động | xUnit, EF Core InMemory, `LiveAppFixture` (HTTP E2E) | 267 Unit Tests và Automation Tests kiểm tra toàn hệ thống. |
| Triển khai & Giám sát | Docker, Docker Compose, GitHub Actions, `/health`, `ILogger` | Đóng gói container, CI/CD tự động, kiểm tra kết nối DB và ghi log thời gian phản hồi. |

### 3.2 Cấu trúc thư mục chính

```text
Paintball/
├── Controllers/                # 12 Controller phân tách theo vai trò (Home, Account, Admin, Organizer, Referee, Captain, Assistant...)
├── Data/                       # AppDbContext và cấu hình ràng buộc Fluent API
├── Migrations/                 # 6 bản EF Core Code-First Migrations
├── Models/
│   ├── Entities/               # Thực thể ánh xạ trực tiếp các bảng MySQL
│   ├── Enums/                  # Các kiểu liệt kê trạng thái và vai trò
│   └── ViewModels/             # Dữ liệu truyền tải riêng cho từng màn hình và biểu mẫu
├── Services/                   # AuthService, TournamentPlanner, GmailApiEmailSender, AiAssistantService
├── Views/                      # Giao diện Razor Views, bố cục chung _Layout.cshtml và _AssistantWidget.cshtml
├── wwwroot/                    # CSS, JS, thư viện Bootstrap và video nền paintball-shuffle.mp4
├── database/                   # paintball_schema.sql (cấu trúc chuẩn) và paintball_full.sql (18 bảng + dữ liệu mẫu)
├── tests/Paintball.Tests/      # Bộ kiểm thử Unit Tests và Live HTTP Automation Tests (267 ca)
├── scripts/                    # Configure-GoogleOAuth.ps1 hỗ trợ khai báo Gmail OAuth2
├── .github/workflows/ci.yml    # Pipeline CI/CD (build-and-test và docker-build)
├── Dockerfile                  # Đóng gói Multi-stage (.NET 10 SDK -> ASP.NET 10 Runtime)
├── docker-compose.yml          # Khởi chạy đồng bộ container MySQL 8.0 và Web
├── .env.example                # Mẫu biến môi trường cho Docker/Production
└── Program.cs                  # Điểm khởi động, cấu hình bảo mật, AutoMigrate, RequestMonitor và /health
```

## 4. Cơ sở dữ liệu MySQL 8.0

Cơ sở dữ liệu có tên mặc định là `paintball`, gồm 18 bảng quản lý qua 6 bản Migration trong `Migrations/`:

| Nhóm dữ liệu | Danh sách bảng | Chức năng chính |
|---|---|---|
| Tài khoản & Tích hợp | `users`, `gmailintegrations`, `auditlogs`, `notifications`, `__efmigrationshistory` | Lưu tài khoản 4 vai trò đăng nhập, trạng thái khóa, token Gmail mã hóa, nhật ký và lịch sử migration. |
| Giải đấu & Quy tắc | `tournaments`, `tournamentrequests`, `scoringrules`, `tiebreakcriteria` | Lưu yêu cầu mở giải chờ duyệt, thông tin giải, quy mô đội, điểm Thắng/Hòa/Thua và tiêu chí xếp hạng phụ. |
| Đội tuyển & Đăng ký | `teams`, `athletes`, `registrations` | Lưu đội tuyển, danh sách vận động viên và hồ sơ đăng ký (ràng buộc duy nhất mỗi đội chỉ đăng ký 1 lần cho 1 giải). |
| Bảng đấu, Sân & Lịch | `tournamentgroups`, `courts`, `timeslots`, `matches`, `matchresults`, `rankingentries` | Quản lý bảng đấu, sân, khung giờ, cặp đấu (chỉ công bố khi đủ sân và trọng tài qua `CK_Matches_Published`), kết quả và bảng xếp hạng. |

### Sử dụng các tệp SQL trong thư mục `database/`

- [`database/paintball_schema.sql`](database/paintball_schema.sql): Tệp SQL cấu trúc chuẩn (`--idempotent`) sinh trực tiếp từ EF Core Migrations, không chứa dữ liệu cá nhân, chạy lặp lại nhiều lần không báo lỗi.
- [`database/paintball_full.sql`](database/paintball_full.sql): Bản sao lưu đầy đủ 18 bảng kèm dữ liệu mẫu thực tế (giải đấu, sân, bảng đấu, đội, vận động viên, lịch và kết quả). Bảng `gmailintegrations` chỉ giữ khung bảng rỗng, không chứa dữ liệu OAuth token.

Cách nạp nhanh vào MySQL cục bộ bằng dòng lệnh:

```powershell
# Nạp bản đầy đủ cấu trúc + dữ liệu mẫu (tự tạo database paintball):
mysql -u root -p --default-character-set=utf8mb4 < database/paintball_full.sql

# Hoặc chỉ tạo cấu trúc rỗng trên database paintball đã tạo sẵn:
mysql -u root -p --default-character-set=utf8mb4 paintball < database/paintball_schema.sql
```

## 5. Công thức chia bảng và dự toán thời gian (`TournamentPlanner`)

Khi người tổ chức nhập số đội tối đa `N` (từ 2 đến 64 đội), lớp `TournamentPlanner` tự động tính:

- Số bảng đấu `G`: Ưu tiên lũy thừa của 2 (`1, 2, 4, 8...`) sao cho mỗi bảng có từ 3 đến 5 đội (tối ưu 4 đội mỗi bảng).
- Số trận vòng bảng (`M_bảng`): Tổng số cặp đấu vòng tròn trong từng bảng theo công thức `n_i * (n_i - 1) / 2`.
- Số trận vòng loại trực tiếp (`M_knockout`): Lấy Top 2 mỗi bảng (`K = min(N, 2G)`) vào vòng loại trực tiếp, có trận tranh hạng 3 nên `M_knockout = K`. Tổng số trận cả giải là `M_tổng = M_bảng + M_knockout`.
- Tổng thời gian ước tính trên `S` sân chạy song song (tính trung bình 15 phút mỗi trận gồm thời gian thi đấu và đổi đội, nạp hơi, cộng 30 phút khai mạc và trao giải): `T_tổng = (M_tổng * 15) / S + 30` (phút).

| Số đội (N) | Phương án chia bảng | Số đội vào vòng trong (K) | Tổng số trận | Thời gian ước tính (1 sân) |
|---|---|---|---|---|
| 4 | 1 bảng 4 đội | 2 | 8 trận | ~2,5 giờ |
| 6 | 2 bảng (3 đội/bảng) | 4 | 10 trận | ~3 giờ |
| 8 | 2 bảng (4 đội/bảng) | 4 | 16 trận | ~4,5 giờ |
| 10 | 2 bảng (5 đội/bảng) | 4 | 24 trận | ~6,5 giờ |
| 12 | 4 bảng (3 đội/bảng) | 8 | 20 trận | ~5,5 giờ |
| 16 | 4 bảng (4 đội/bảng) | 8 | 32 trận | ~8,5 giờ (nên chạy 2 sân) |

## 6. Hướng dẫn sử dụng theo 5 vai trò

### 6.1 Bảng tổng hợp phân quyền và đường dẫn

| STT | Vai trò | Đường dẫn chính | Quyền hạn cốt lõi |
|---|---|---|---|
| 1 | Khách / Khán giả | `/`, `/Home/Privacy`, `/Home/Safety`, `/TournamentRequests/Create` | Xem giải đấu, lịch đấu công bố, bảng xếp hạng, đội tuyển, điều lệ, quy định an toàn và gửi yêu cầu mở giải. |
| 2 | Đội trưởng (Captain) | `/Captain/MyTeam`, `/Captain/Tournaments`, `/Captain/MyMatches` | Quản lý thông tin đội, thêm/sửa/xóa vận động viên, đăng ký dự giải và xem lịch thi đấu của đội. |
| 3 | Ban Tổ Chức (Organizer) | `/Organizer/Index`, `/Organizer/Teams`, `/Organizer/Referees`, `/Organizer/Matches`, `/Organizer/Courts` | Duyệt đội (tự chia bảng & sinh trận), quản lý trọng tài, xếp lịch chống trùng giờ, duyệt tỷ số và kết thúc giải. |
| 4 | Trọng tài (Referee) | `/Referee/MyMatches`, `/Referee/EnterScore/{id}` | Xem danh sách trận được phân công, nhập tỷ số dạng lưu nháp hoặc gửi BTC duyệt. |
| 5 | Quản trị viên (Admin) | `/Admin/Index`, `/Admin/Tournaments`, `/Admin/Courts`, `/Admin/Schedules`, `/Admin/Users`, `/GmailOAuth` | Kết nối Gmail OAuth2, duyệt yêu cầu tạo giải, quản lý sân, theo dõi lịch tổng hợp, đổi quyền hoặc khóa tài khoản. |

### 6.2 Quy trình thao tác chính

1. **Khách / Khán giả:** Truy cập `/` để xem giải đấu nổi bật, thẻ tâm điểm vòng đấu, bốn chỉ số thống kê trực tiếp từ DB, bảng xếp hạng và lịch đấu công bố. Bấm mục Điều lệ giải đấu (`/Home/Privacy`) hoặc Quy định an toàn (`/Home/Safety`) ở chân trang để đọc quy định. Bấm Gửi yêu cầu tạo giải (`/TournamentRequests/Create`) để đề xuất tổ chức giải đấu mới.
2. **Đội trưởng (Captain):** Bấm nút Đăng ký (`/Account/Register`) cạnh nút Đăng nhập ở góc trên bên phải (mật khẩu tối thiểu 6 ký tự). Sau khi đăng nhập tại `/Account/Login`, vào `/Captain/MyTeam` để cập nhật tên đội và thêm vận động viên, sau đó vào `/Captain/Tournaments` để nộp hồ sơ dự giải và theo dõi kết quả duyệt cùng lịch đấu tại `/Captain/MyMatches`.
3. **Ban Tổ Chức giải (Organizer):** Đăng nhập bằng tài khoản được hệ thống gửi qua email sau khi Admin duyệt giải. Lần đăng nhập đầu tiên bắt buộc đổi mật khẩu mới tối thiểu 10 ký tự tại `/Account/ChangePassword`. BTC duyệt đội tại `/Organizer/Teams` (hệ thống tự xếp đội vào bảng cân bằng nhất và sinh cặp đấu vòng tròn), quản lý trọng tài tại `/Organizer/Referees`, xếp sân/ngày/giờ và trọng tài chính tại `/Organizer/Matches` (tự kiểm tra chống trùng lịch sân và đội; khi đủ sân và trọng tài trận sẽ tự công bố và khóa nút sửa), duyệt hoặc trả kết quả trọng tài gửi lên, và bấm Tuyên bố kết thúc giải tại `/Organizer/Index` khi hoàn tất.
4. **Trọng tài (Referee):** Đăng nhập bằng tài khoản trọng tài do hệ thống gửi email hoặc BTC tạo. Vào `/Referee/MyMatches`, bấm Nhập điểm (`/Referee/EnterScore/{id}`) để chọn Lưu nháp (`Draft`) hoặc Gửi BTC duyệt (`PendingApproval`). Khi BTC đã chốt (`Final`), biên bản bị khóa để giữ tính minh bạch.
5. **Quản trị viên (Admin):** Đăng nhập tài khoản quản trị, kết nối hộp thư gửi tự động tại `/GmailOAuth`, sau đó duyệt yêu cầu mở giải tại `/Admin/Tournaments` (hệ thống tự tạo giải, tạo bảng theo `TournamentPlanner`, tạo sân, sinh tài khoản BTC/Trọng tài và gửi email thông báo). Quản lý sân tại `/Admin/Courts`, xem lịch tổng hợp tại `/Admin/Schedules` và phân quyền/khóa tài khoản tại `/Admin/Users`.

## 7. Trợ lý ảo AI và cơ chế chuyển tiếp CSND

Nút **Trợ lý AI** hiển thị cố định ở góc dưới bên phải mọi trang (`POST /Assistant/Ask`). Trợ lý hoạt động theo cơ chế lai: nếu có `AiAssistant:ApiKey`, ứng dụng gọi mô hình `gemini-2.5-flash` kèm ngữ cảnh dữ liệu trực tiếp từ MySQL; nếu không cấu hình API key, bộ xử lý nội bộ vẫn trả lời trực tiếp dựa trên dữ liệu DB.

Hệ thống phân luồng chặt chẽ làm ba nhóm:

1. **Trong phạm vi (`NeedsSupport = false`, `OutOfScope = false`):** Tra cứu thông tin giải đấu, lịch đấu công bố, bảng xếp hạng, địa điểm sân, tính bảng/trận theo `TournamentPlanner`, hướng dẫn thao tác năm vai trò, điều lệ, quy định an toàn và kiến thức Paintball phổ thông (3v3, 5v5, X-Ball, đồ bảo hộ).
2. **Bắt buộc chuyển tiếp Bộ phận CSND (`NeedsSupport = true`):** Tự động kích hoạt khi người dùng hỏi về khiếu nại hoặc tranh chấp tỷ số đã chốt, báo lỗi kỹ thuật hay không nhận được email, thắc mắc lệ phí, hoàn tiền, tài trợ, yêu cầu sửa/gỡ đội sau khi chốt lịch, hoặc chủ động đề nghị gặp CSND/BTC. Giao diện hiện Thẻ chuyển tiếp CSND kèm nút gửi email điền sẵn câu hỏi và tài khoản, số Hotline và nút sao chép yêu cầu.
3. **Ngoài lề hoàn toàn (`OutOfScope = true`, `NeedsSupport = false`):** Các câu hỏi không liên quan hệ thống hoặc Paintball được từ chối lịch sự ngay trong khung chat và không chuyển sang Bộ phận CSND.

## 8. Hướng dẫn cài đặt và triển khai

### Yêu cầu môi trường

- Triển khai bằng Docker: Docker Desktop hoặc Docker Engine hỗ trợ `docker compose`.
- Chạy cục bộ (Local Development): .NET 10 SDK và MySQL Server 8.0 trở lên.

### Cách 1: Triển khai nhanh bằng Docker Compose (Khuyến nghị)

```bash
# 1. Tải mã nguồn về máy
git clone https://github.com/Tizkan/Paintball-Tournament-System.git
cd Paintball-Tournament-System

# 2. Tạo tệp biến môi trường .env từ tệp mẫu (chỉnh mật khẩu / Gemini API key nếu cần)
cp .env.example .env

# 3. Đóng gói image và khởi chạy đồng thời container MySQL 8.0 + Web (.NET 10)
docker compose up --build -d

# 4. Kiểm tra trạng thái container (chờ cả hai ở trạng thái healthy/running)
docker compose ps
```

- Ứng dụng web: `http://localhost:8080`
- Endpoint giám sát sức khỏe: `http://localhost:8080/health`
- Tài khoản quản trị mặc định: `admin` / `Admin@123` (có thể đổi bằng biến `Database__DefaultAdminPassword` trong `.env`)

Dừng hệ thống (dữ liệu MySQL được giữ bền vững trong volume `paintball_mysql_data`):

```bash
docker compose down
```

### Cách 2: Khởi chạy cục bộ (Local Development)

1. Tạo cơ sở dữ liệu trống tên `paintball` trên MySQL 8.0 (hoặc nạp luôn `database/paintball_full.sql`).
2. Cấu hình chuỗi kết nối bằng .NET User Secrets (không ghi mật khẩu vào mã nguồn):

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=paintball;Uid=root;Pwd=YOUR_PASSWORD;"
```

3. (Tùy chọn) Khai báo Gemini API key cho Trợ lý ảo AI:

```powershell
dotnet user-secrets set "AiAssistant:ApiKey" "YOUR_GEMINI_API_KEY"
```

4. (Tùy chọn) Cấu hình Google OAuth2 cho tính năng Admin gửi email duyệt giải bằng lệnh `.\scripts\Configure-GoogleOAuth.ps1`.
5. Tạo bảng bằng EF Core Migrations (bỏ qua nếu đã nạp `database/paintball_full.sql`):

```powershell
dotnet ef database update
```

6. Khởi chạy ứng dụng:

```powershell
dotnet run
```

Mở trình duyệt tại `http://localhost:5171` (HTTP) hoặc `https://localhost:7188` (HTTPS).

## 9. Cấu hình, môi trường và bảo mật

### 9.1 Biến môi trường chính (`.env.example`)

| Biến môi trường | Giá trị mẫu | Ý nghĩa |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` | Chế độ vận hành (`Development`, `Staging`, `Production`). |
| `ConnectionStrings__Default` | `Server=db;Port=3306;Database=paintball;...` | Chuỗi kết nối MySQL 8.0. |
| `Security__RequireHttps` | `false` | Đặt `false` khi chạy HTTP nội bộ trong Docker; đặt `true` khi chạy sau HTTPS/Reverse Proxy. |
| `Database__AutoMigrate` | `true` | Tự động chạy EF Core Migration khi khởi động (tối đa 5 lần thử lại đợi MySQL sẵn sàng). |
| `Database__SeedDefaultAdmin` | `true` | Tự tạo tài khoản `admin` nếu chưa tồn tại. |
| `Database__DefaultAdminPassword` | `Admin@123` | Mật khẩu khởi tạo cho tài khoản `admin`. |
| `AiAssistant__ApiKey` | *(để trống)* | Khóa Gemini API; để trống sẽ dùng bộ xử lý cục bộ. |
| `AiAssistant__Model` | `gemini-2.5-flash` | Mô hình Gemini gọi qua API. |
| `Support__Email` | `btc@paintballleague.vn` | Email tiếp nhận yêu cầu từ Thẻ chuyển tiếp CSND. |
| `Support__Hotline` | `0900 123 456` | Đường dây nóng hỗ trợ hiển thị trên Thẻ chuyển tiếp CSND. |

### 9.2 Các cơ chế bảo mật áp dụng

- Băm mật khẩu an toàn bằng ASP.NET Core `PasswordHasher<UserAccount>`.
- Cookie phiên đăng nhập bật `HttpOnly`, `SameSite=Strict` và `SecurePolicy` thích ứng theo cấu hình HTTPS.
- Chống tấn công giả mạo yêu cầu (CSRF) bằng `[ValidateAntiForgeryToken]` trên toàn bộ biểu mẫu ghi dữ liệu.
- Chống dò mật khẩu (brute-force): tự khóa tạm tài khoản 15 phút sau 5 lần đăng nhập sai liên tiếp.
- Ép buộc đổi mật khẩu lần đầu cho tài khoản BTC/Trọng tài mới cấp và mã hóa Gmail Refresh Token bằng `IDataProtectionProvider`.
- Loại trừ tệp bí mật (`.env`, `appsettings.Development.json`) trong cả `.gitignore` và `.dockerignore`.

## 10. Build, Publish và CI/CD (GitHub Actions)

Biên dịch và đóng gói bản phát hành `Release`:

```bash
dotnet restore Paintball.csproj
dotnet build Paintball.csproj -c Release --no-restore
dotnet publish Paintball.csproj -c Release -o ./publish --no-restore
```

Pipeline CI/CD tại [`.github/workflows/ci.yml`](.github/workflows/ci.yml) tự chạy mỗi khi `push` hoặc tạo `pull_request` vào `dev` và `main` gồm hai job nối tiếp:

1. `build-and-test`: Chạy `dotnet restore`, `dotnet build -c Release`, toàn bộ Unit Tests (`--filter "FullyQualifiedName!~Automation"`) và `dotnet publish`.
2. `docker-build`: Chạy sau khi `build-and-test` thành công; xác minh đóng gói image qua `docker build -t paintball-web:ci .`.

## 11. Giám sát hệ thống cơ bản (Monitoring)

1. **Endpoint kiểm tra sức khỏe (`GET /health`):** Kiểm tra trạng thái máy chủ web và kết nối MySQL thực tế (`db.Database.CanConnectAsync()`), đồng thời được gắn trực tiếp vào `HEALTHCHECK` của `Dockerfile`.
   - Trả về `200 OK` khi ổn định:
     ```json
     {
       "status": "Healthy",
       "service": "Paintball League Web",
       "environment": "Production",
       "database": "Connected",
       "uptimeSeconds": 120,
       "timestampUtc": "2026-12-19T12:00:00Z"
     }
     ```
   - Trả về `503 Service Unavailable` (`"status": "Unhealthy"`, `"database": "Disconnected"`) khi mất kết nối MySQL.
2. **Nhật ký yêu cầu (`RequestMonitor`):** Middleware dùng `Stopwatch` ghi nhận từng request động theo định dạng `HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms`.
3. **Theo dõi container khi chạy Docker:**
   ```bash
   docker compose logs -f web
   docker stats
   ```

## 12. Kiểm thử tự động

Dự án kiểm thử tại `tests/Paintball.Tests/` gồm tổng cộng **267 ca kiểm thử (đạt 267/267, 0 lỗi)** chia thành hai tầng:

- **Unit Tests (`Unit/`):** Kiểm thử Domain (`MatchResult`, `Registration`, `TimeSlot`, `Tournament`, `TournamentPlanner`), Services (`AuthService`, `AiAssistantService`, `EmailDeliveryException`) và toàn bộ 12 Controllers trên EF Core InMemory.
- **Automation Tests (`Automation/`):** 48 kịch bản HTTP đầu cuối (`Auto_01` đến `Auto_48`) kiểm tra trang công khai, `/health`, Trợ lý AI 3 luồng, xác thực, phân quyền, CSRF và luồng nghiệp vụ thật của Admin, Organizer, Referee và Captain.

```powershell
# Chạy toàn bộ Unit Tests (không cần kết nối MySQL)
dotnet test tests/Paintball.Tests/Paintball.Tests.csproj --filter "FullyQualifiedName!~Automation"

# Chạy đầy đủ 267 Unit Tests + Automation Tests (cần MySQL cục bộ đang chạy)
dotnet test tests/Paintball.Tests/Paintball.Tests.csproj
```

Tài liệu kiểm thử chi tiết lưu trong thư mục [`docs/`](docs/): `Paintball_TestPlan.docx`, `Paintball_TestCases.xlsx` và `Paintball_TestReport.docx`.

## 13. Cấu trúc nhánh Gitflow

- `main`: Nhánh sản phẩm ổn định dùng để phát hành và nộp bài.
- `dev`: Nhánh tích hợp chính trong giai đoạn phát triển.
- `feature/*`: Nhánh tính năng (`auth-and-layout`, `home-public-portal`, `admin-management`, `organizer-operations`, `captain-and-referee`, `ai-assistant`, `deployment-and-monitoring`).
- `test/*`: Nhánh bổ sung kiểm thử đơn vị và kiểm thử tự động theo từng phân hệ.
- `fix/*`: Nhánh xử lý lỗi phát sinh trong quá trình kiểm thử.

## 14. Xử lý các lỗi thường gặp (Troubleshooting)

| STT | Tình huống lỗi | Nguyên nhân phổ biến | Cách khắc phục |
|---|---|---|---|
| 1 | Báo "Tài khoản đã bị khóa tạm thời" | Nhập sai mật khẩu 5 lần liên tiếp. | Đợi 15 phút để tự mở lại hoặc nhờ Admin mở khóa tại `/Admin/Users`. |
| 2 | BTC không công bố được lịch đấu | Chưa chọn Sân khả dụng, chưa chọn Trọng tài chính, giờ kết thúc không lớn hơn giờ bắt đầu, hoặc trùng lịch sân/đội. | Kiểm tra trạng thái sân, chọn khung giờ hợp lệ không trùng và chọn đủ Trọng tài chính trước khi bấm Lưu lịch đấu. |
| 3 | Admin không duyệt được yêu cầu mở giải | Chưa kết nối hộp thư Gmail OAuth2 hoặc tên đăng nhập BTC bị trùng. | Xác thực hộp thư tại `/GmailOAuth` hoặc kiểm tra tên đăng nhập yêu cầu. |
| 4 | Ứng dụng không chạy ở local do thiếu chuỗi kết nối | Chưa thiết lập `ConnectionStrings:Default`. | Chạy `dotnet user-secrets set "ConnectionStrings:Default" ...` rồi chạy lại `dotnet run`. |
| 5 | Endpoint `/health` trả mã `503` | MySQL chưa khởi động hoặc sai thông tin đăng nhập CSDL. | Kiểm tra dịch vụ MySQL cục bộ hoặc chạy `docker compose ps` và `docker compose logs db`. |
