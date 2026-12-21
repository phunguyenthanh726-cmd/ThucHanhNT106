# BÀI TẬP THỰC HÀNH CHƯƠNG 4: GIAO TIẾP VỚI WEB SERVER

> **Môn học:** Lập trình mạng căn bản  
> **Project:** `NetLabUI` (Windows Forms — .NET 8.0)  
> **Mục tiêu:** Tự hiện thực toàn bộ logic giao tiếp HTTP phía **Client** (chỉ dùng **`HttpClient`** hiện đại) và **Server** (`HttpListener`) trên hai giao diện đã thiết kế sẵn. Tài liệu này **chỉ mô tả yêu cầu và gợi ý tên lớp/thuộc tính/sự kiện**, sinh viên tự viết mã xử lý trong các file `.cs`.

---

## Cách mở hai bài thực hành

Chạy project `NetLabUI`, cửa sổ **NetLab UI Studio — Launcher** sẽ hiển thị hai nút trong mục **CHƯƠNG 4 — HTTP WEB SERVER**:

- **Bài 1 · HTTP Web Client** → mở `HttpClientLabForm` (`NetLabUI/HTTP/HttpClientLabForm.cs`)
- **Bài 2 · Mini HTTP Server** → mở `HttpServerLabForm` (`NetLabUI/HTTP/HttpServerLabForm.cs`)

---

## BÀI 1: HTTP WEB CLIENT STUDIO (`HttpClientLabForm`)

### 1. Mục tiêu kiến thức
Bám sát nội dung bài giảng Chương 4 theo hướng hiện đại trên .NET 8:
- Hiểu mô hình HTTP Request / HTTP Response và các phương thức (`GET`, `POST`, `HEAD`, `PUT`, `DELETE`, `OPTIONS`).
- Thành thạo bộ API **`HttpClient`** (và **`HttpClientHandler`**):
  - Khởi tạo `HttpRequestMessage`, `HttpMethod`, và đọc `HttpResponseMessage`.
  - Gửi dữ liệu bằng `StringContent` với `Content-Type` phù hợp.
  - Cấu hình `Timeout`, `AllowAutoRedirect`, `CookieContainer` và Request Headers.
  - Tải file bất đồng bộ bằng `GetByteArrayAsync` hoặc `GetStreamAsync` / `ReadAsStreamAsync` kết hợp `CopyToAsync`.
  - Xử lý ngoại lệ bằng `HttpRequestException` và `TaskCanceledException`.
- Hiển thị tài liệu HTML đã tải về bằng **`WebView2`** control (Chromium hiện đại, thay thế `WebBrowser` cũ).

### 2. Yêu cầu chi tiết

#### 2.1. Gửi HTTP Request (`GET`, `HEAD`, `OPTIONS`, ...) và hiển thị phản hồi
Khi nhấn nút **Send Request** (`btnSend_Click`):
1. Kiểm tra `txtUrl`: nếu rỗng hoặc không đúng định dạng URI tuyệt đối (`http://` / `https://`) thì thông báo cảnh báo cho người dùng và dừng xử lý.
2. Tạo đối tượng `HttpRequestMessage` với phương thức lấy từ `cboMethod` (`HttpMethod`) và địa chỉ từ `txtUrl`.
3. Gửi request bất đồng bộ qua `HttpClient.SendAsync(...)`, đồng thời đo thời gian phản hồi (bằng `Stopwatch`).
4. Cập nhật thanh thông tin phản hồi (**RESPONSE**):
   - `lblStatusBadge`: hiển thị mã trạng thái và cụm từ trạng thái (ví dụ `200 OK`, `404 Not Found`), đồng thời đổi màu nền/chữ theo nhóm mã trạng thái (`2xx` xanh lá, `3xx` xanh dương/vàng, `4xx`/`5xx` đỏ).
   - `lblServer`: tên máy chủ từ header `Server`.
   - `lblRespContentType`: giá trị `Content-Type` của `response.Content.Headers`.
   - `lblContentLength`: kích thước dữ liệu nhận được (theo byte hoặc KB).
   - `lblElapsedTime`: tổng thời gian xử lý tính bằng `ms`.
5. Đọc thân phản hồi (ví dụ `ReadAsStringAsync()` hoặc `ReadAsByteArrayAsync()` giải mã UTF-8) và hiển thị vào `rtbResponseBody` ở tab **Raw HTML / Body**.

#### 2.2. Gửi dữ liệu với HTTP `POST` / `PUT`
Khi `cboMethod` chọn `POST` (hoặc `PUT`):
1. Lấy giá trị `Content-Type` từ `cboContentType` (mặc định `application/x-www-form-urlencoded`, có thể chọn `application/json` hoặc `text/plain; charset=utf-8`).
2. Đọc nội dung dữ liệu cần gửi từ `rtbRequestBody` (tab **Body (POST / Upload)**).
3. Đóng gói body vào `StringContent` với mã hóa UTF-8 và kiểu MIME tương ứng, gán vào `request.Content` trước khi gọi `SendAsync`.
4. Đọc và hiển thị phản hồi trả về giống mục 2.1.

#### 2.3. Cấu hình Headers, Options & đọc Response Headers, Cookies
Ở tab **Headers & Options**:
- Thiết lập trên `HttpClientHandler`:
  - `AllowAutoRedirect` theo trạng thái của `chkAutoRedirect` (cho phép tự động đi theo phản hồi chuyển hướng `3xx`).
  - `CookieContainer` để lưu và quản lý cookie nhận được từ server.
- Thiết lập trên `HttpClient` / `HttpRequestMessage`:
  - `Timeout` lấy từ `nudTimeout` (đơn vị giây, quy đổi bằng `TimeSpan.FromSeconds(...)`).
  - `User-Agent` từ `txtUserAgent` và `Accept` từ `txtAccept`.
  - Đọc thêm các dòng tùy chỉnh trong `txtCustomHeaders` (mỗi dòng có định dạng `Key: Value`), bỏ qua dòng trống và thêm vào `request.Headers` (hoặc `content.Headers` nếu là content header).

Ở kết quả trả về:
- Tab **Response Headers** (`dgvResponseHeaders`): duyệt cả `response.Headers` và `response.Content.Headers`, liệt kê vào 3 cột:
  - `colHeaderIndex` (**STT**): số thứ tự tăng dần từ 1.
  - `colHeaderName` (**Header**): tên header.
  - `colHeaderValue` (**Value**): giá trị header.
- Tab **Cookies** (`dgvCookies`): trích xuất cookie từ `CookieContainer` (theo URI phản hồi) hoặc từ header `Set-Cookie` trong `response.Headers`, điền vào 5 cột: `colCookieName`, `colCookieValue`, `colCookieDomain`, `colCookiePath`, `colCookieExpires`.

#### 2.4. Tải file về máy cục bộ bằng `HttpClient`
- Khi nhấn **Browse...** (`btnBrowseSave_Click`) ở tab **Download / Save File**: mở `SaveFileDialog` cho phép người dùng chọn nơi lưu và tên file, sau đó gán đường dẫn đã chọn vào `txtSavePath`.
- Khi nhấn **Download File** (`btnDownloadFile_Click`):
  1. Kiểm tra `txtUrl` và `txtSavePath` không được rỗng.
  2. Dùng `HttpClient` gửi yêu cầu tải (ví dụ `GetAsync` kèm `HttpCompletionOption.ResponseHeadersRead` hoặc `GetStreamAsync` / `GetByteArrayAsync`) và ghi dữ liệu xuống file cục bộ bằng `FileStream` + `CopyToAsync`.
  3. Hiển thị thông báo khi tải thành công (tương tự Slide 41: `"File downloaded"`).
  4. Có thể hiển thị phần nội dung văn bản (nếu là HTML/JSON/Text) lên `rtbResponseBody`.

#### 2.5. Hiển thị trang web trực quan (`Web Preview`)
- Sau khi nhận được nội dung HTML (khi kiểu nội dung là `text/html`), gọi `EnsureCoreWebView2Async()` trên `webPreview` (`WebView2` ở tab **Web Preview**) rồi nạp nội dung bằng `CoreWebView2.NavigateToString(...)` hoặc điều hướng tới `Uri` qua thuộc tính `Source`.

#### 2.6. Xóa dữ liệu (`Clear`)
- Khi nhấn **Clear** (`btnClear_Click`): xóa `rtbResponseBody`, làm trống `dgvResponseHeaders` và `dgvCookies`, đặt lại nội dung `webPreview`, đồng thời đưa các nhãn trạng thái (`lblStatusBadge`, `lblServer`, `lblRespContentType`, `lblContentLength`, `lblElapsedTime`) về trạng thái ban đầu (`READY`, `—`).

### 3. Bảng tra cứu Control & Sự kiện — Bài 1

| Nhóm | Tên Control | Loại | Vai trò |
| :--- | :--- | :--- | :--- |
| Header | `lblApiBadge` | `Label` | Huy hiệu cố định `HttpClient · .NET 8` |
| Thanh URL | `cboMethod` | `ComboBox` | Chọn `GET`, `POST`, `HEAD`, `PUT`, `DELETE`, `OPTIONS` |
| Thanh URL | `txtUrl` | `TextBox` | Địa chỉ URL đích |
| Thanh URL | `btnSend` | `Button` | Gửi request (`btnSend_Click`) |
| Thanh URL | `btnDownloadFile` | `Button` | Tải file từ URL (`btnDownloadFile_Click`) |
| Thanh URL | `btnClear` | `Button` | Xóa phản hồi cũ (`btnClear_Click`) |
| Tab Body | `cboContentType` | `ComboBox` | Kiểu MIME của body gửi lên |
| Tab Body | `rtbRequestBody` | `RichTextBox` | Nội dung body cho `POST` / `PUT` |
| Tab Headers | `txtUserAgent` | `TextBox` | Giá trị header `User-Agent` |
| Tab Headers | `txtAccept` | `TextBox` | Giá trị header `Accept` |
| Tab Headers | `chkAutoRedirect` | `CheckBox` | Bật/tắt `HttpClientHandler.AllowAutoRedirect` |
| Tab Headers | `nudTimeout` | `NumericUpDown` | Thời gian chờ tối đa (giây) |
| Tab Headers | `txtCustomHeaders` | `TextBox` | Danh sách header tùy chỉnh (`Key: Value`) |
| Tab Download | `txtSavePath` | `TextBox` | Đường dẫn file lưu trên máy |
| Tab Download | `btnBrowseSave` | `Button` | Chọn nơi lưu file (`btnBrowseSave_Click`) |
| Metadata | `lblStatusBadge` | `Label` | Mã trạng thái HTTP |
| Metadata | `lblServer` | `Label` | Giá trị header `Server` |
| Metadata | `lblRespContentType` | `Label` | Giá trị header `Content-Type` |
| Metadata | `lblContentLength` | `Label` | Độ dài nội dung phản hồi |
| Metadata | `lblElapsedTime` | `Label` | Thời gian phản hồi (ms) |
| Tab Response | `rtbResponseBody` | `RichTextBox` | Nội dung HTML / JSON / Text thô |
| Tab Response | `dgvResponseHeaders` | `DataGridView` | Cột: `colHeaderIndex`, `colHeaderName`, `colHeaderValue` |
| Tab Response | `dgvCookies` | `DataGridView` | Cột: `colCookieName`, `colCookieValue`, `colCookieDomain`, `colCookiePath`, `colCookieExpires` |
| Tab Response | `webPreview` | `WebView2` | Xem trang HTML đã render (Chromium) |

**Các hàm sự kiện có sẵn trong `HttpClientLabForm.cs`:**
- `btnSend_Click`
- `btnDownloadFile_Click`
- `btnBrowseSave_Click`
- `btnClear_Click`

### 4. Kịch bản kiểm thử đề xuất — Bài 1
1. Gửi `GET` tới `http://uit.edu.vn` hoặc `https://example.com` bằng `HttpClient`, kiểm tra mã trạng thái, thời gian, `Response Headers`, `Raw HTML / Body` và `Web Preview`.
2. Gửi `HEAD` tới cùng URL và kiểm tra phần body trả về rỗng nhưng `Response Headers` vẫn đầy đủ.
3. Gửi `GET` tới một đường dẫn không tồn tại để kiểm tra hiển thị mã `404 Not Found` (với `HttpClient`, lưu ý phản hồi lỗi HTTP vẫn được trả về trong `HttpResponseMessage` nếu không gọi `EnsureSuccessStatusCode()`).
4. Thử tải một trang HTML về thư mục cục bộ bằng nút **Browse...** và **Download File**, sau đó mở file kiểm tra nội dung.
5. Thử gửi `POST` kèm body `myField=some+text` (hoặc JSON) sang server tự dựng ở **Bài 2** (`http://localhost:8080/`).

---

## BÀI 2: MINI HTTP WEB SERVER (`HttpServerLabForm`)

### 1. Mục tiêu kiến thức
Bám sát nội dung bài giảng Chương 4:
- Hiểu vai trò phần mềm của **Web Server** (lắng nghe URL, tiếp nhận HTTP Request, xử lý và trả về HTTP Response gồm Status Line, Headers, Body).
- Thực hành lớp `System.Net.HttpListener` (Slide 47–48): `Prefixes`, `AuthenticationSchemes`, `Start()`, `Stop()`, `Abort()` / `Close()`, `IsListening`, và chờ request bất đồng bộ hiện đại bằng **`GetContextAsync()`**.
- Thiết lập các HTTP Response headers (`Content-Type`, `Set-Cookie`, mã trạng thái) và phục vụ tài nguyên tĩnh từ thư mục.

### 2. Yêu cầu chi tiết

#### 2.1. Khởi động / Dừng `HttpListener`
- Khi nhấn **Start Server** (`btnStart_Click`):
  1. Kiểm tra `txtPrefix` hợp lệ (lưu ý `HttpListener` bắt buộc tiền tố kết thúc bằng dấu `/`, ví dụ `http://localhost:8080/`).
  2. Khởi tạo `HttpListener`, thêm prefix vào `Prefixes`.
  3. Thiết lập `AuthenticationSchemes` dựa theo lựa chọn ở `cboAuthScheme` (`Anonymous`, `Basic`, `Digest`, `NTLM`).
  4. Gọi `Start()`, cập nhật badge `lblServerStatus` sang trạng thái đang chạy (ví dụ `"● RUNNING"` màu xanh lá), khóa/mở các nút `btnStart`, `btnStop` và `txtPrefix` hợp lý.
  5. Ghi log khởi động vào `rtbServerLog` (tab **Server Console Log**).
  6. Bắt đầu vòng lặp chờ nhận request bất đồng bộ (không làm treo giao diện WinForms).
- Khi nhấn **Stop** (`btnStop_Click`):
  1. Dừng và đóng `HttpListener` an toàn (`Stop()` / `Close()`), xử lý trường hợp đang chờ `GetContextAsync` khi server bị dừng.
  2. Đưa `lblServerStatus` về `"● STOPPED"` màu đỏ và bật lại `btnStart`.
  3. Ghi log dừng server vào `rtbServerLog`.

#### 2.2. Tiếp nhận Request đến và ghi nhận lưu lượng
Mỗi khi có một HTTP Request gửi tới từ trình duyệt hoặc từ **Bài 1**:
1. Tăng bộ đếm request và cập nhật nhãn `lblRequestCount` (ví dụ `"3 requests"`).
2. Lưu thông tin chi tiết của request đó (Headers, Query string, nội dung Request Body nếu có) để phục vụ việc xem lại khi người dùng bấm chọn dòng.
3. Thêm một dòng mới vào bảng `dgvRequests` (**INCOMING HTTP REQUESTS**) với 6 cột:
   - `colReqId` (`#`): số thứ tự request.
   - `colReqTime` (`Time`): thời điểm nhận request.
   - `colReqMethod` (`Method`): `GET`, `POST`, ...
   - `colReqUrl` (`URL / Path`): đường dẫn + query string (`RawUrl`).
   - `colReqClient` (`Client IP`): địa chỉ IP/cổng phía client (`RemoteEndPoint`).
   - `colReqStatus` (`Status`): mã trạng thái HTTP đã trả về (ví dụ `200`, `404`).
4. Ghi dòng tóm tắt vào `rtbServerLog` (nhớ cập nhật UI đúng luồng chính bằng `Invoke`/`BeginInvoke` nếu đang ở thread nền).

#### 2.3. Tạo và gửi HTTP Response theo cấu hình
Ở khu vực **RESPONSE CONFIGURATION** bên trái:
- **Trường hợp 1 — Không chọn thư mục Web Root (`txtRootFolder` để trống):**
  - Lấy mã trạng thái từ `cboResponseStatus` (tách lấy phần số như `200`, `201`, `302`, `400`, `401`, `404`, `500`).
  - Lấy `Content-Type` từ `cboResponseContentType`.
  - Nếu `txtSetCookie` có nội dung, đính kèm header `Set-Cookie` vào response.
  - Gửi nội dung từ `rtbResponseTemplate` (mã hóa UTF-8) qua `OutputStream` và đóng response đúng cách.
- **Trường hợp 2 — Đã chọn thư mục Web Root (`txtRootFolder` có đường dẫn hợp lệ):**
  - Ánh xạ đường dẫn URL (ví dụ `/index.html`, `/style.css`, `/`, ...) tới file nằm trong thư mục Web Root (chú ý chặn truy cập vượt ra ngoài thư mục gốc như `..`).
  - Nếu file tồn tại: xác định `Content-Type` phù hợp theo phần mở rộng (`.html`, `.css`, `.js`, `.json`, `.png`, `.jpg`, ...), trả về mã `200` và ghi byte file vào `OutputStream`.
  - Nếu file không tồn tại: trả về mã `404 Not Found` cùng thông báo lỗi rõ ràng.

#### 2.4. Kiểm tra chi tiết Request khi chọn dòng
Khi người dùng chọn một dòng khác trong `dgvRequests` (`dgvRequests_SelectionChanged`):
1. Đổ toàn bộ **Request Headers** của request đó vào `dgvRequestHeaders` (2 cột: `colReqHeaderName`, `colReqHeaderValue`).
2. Hiển thị **Query String** (nếu có) và **Request Body** (đối với `POST`/`PUT`) vào `rtbRequestPayload` (tab **Request Body / Query**).

#### 2.5. Chọn Web Root và xóa log
- Khi nhấn **Browse...** (`btnBrowseFolder_Click`): mở `FolderBrowserDialog` để chọn thư mục chứa tài nguyên web tĩnh và gán vào `txtRootFolder`.
- Khi nhấn **Clear** (`btnClearLog_Click`): xóa danh sách request trong `dgvRequests`, làm trống danh sách lưu trữ nội bộ, xóa `dgvRequestHeaders`, `rtbRequestPayload`, `rtbServerLog`, và đưa `lblRequestCount` về `"0 requests"`.

### 3. Bảng tra cứu Control & Sự kiện — Bài 2

| Nhóm | Tên Control | Loại | Vai trò |
| :--- | :--- | :--- | :--- |
| Thanh điều khiển | `txtPrefix` | `TextBox` | Tiền tố lắng nghe (vd: `http://localhost:8080/`) |
| Thanh điều khiển | `cboAuthScheme` | `ComboBox` | `Anonymous`, `Basic`, `Digest`, `NTLM` |
| Thanh điều khiển | `btnStart` | `Button` | Khởi động server (`btnStart_Click`) |
| Thanh điều khiển | `btnStop` | `Button` | Dừng server (`btnStop_Click`) |
| Header | `lblServerStatus` | `Label` | Huy hiệu trạng thái `● STOPPED` / `● RUNNING` |
| Cấu hình Response | `txtRootFolder` | `TextBox` | Đường dẫn thư mục Web Root |
| Cấu hình Response | `btnBrowseFolder` | `Button` | Chọn thư mục Web Root (`btnBrowseFolder_Click`) |
| Cấu hình Response | `cboResponseStatus` | `ComboBox` | Mã trạng thái trả về |
| Cấu hình Response | `cboResponseContentType` | `ComboBox` | Kiểu MIME trả về |
| Cấu hình Response | `txtSetCookie` | `TextBox` | Giá trị header `Set-Cookie` tùy chọn |
| Cấu hình Response | `rtbResponseTemplate` | `RichTextBox` | Nội dung mẫu HTML / JSON / Text |
| Danh sách Request | `lblRequestCount` | `Label` | Bộ đếm số lượng request |
| Danh sách Request | `btnClearLog` | `Button` | Xóa log & bảng (`btnClearLog_Click`) |
| Danh sách Request | `dgvRequests` | `DataGridView` | Cột: `colReqId`, `colReqTime`, `colReqMethod`, `colReqUrl`, `colReqClient`, `colReqStatus` |
| Tab Inspector | `dgvRequestHeaders` | `DataGridView` | Cột: `colReqHeaderName`, `colReqHeaderValue` |
| Tab Inspector | `rtbRequestPayload` | `RichTextBox` | Query String và Request Body |
| Tab Inspector | `rtbServerLog` | `RichTextBox` | Nhật ký hoạt động của Server |

**Các hàm sự kiện có sẵn trong `HttpServerLabForm.cs`:**
- `btnStart_Click`
- `btnStop_Click`
- `btnBrowseFolder_Click`
- `btnClearLog_Click`
- `dgvRequests_SelectionChanged`

### 4. Kịch bản kiểm thử đề xuất — Bài 2 & Liên kết Bài 1 ↔ Bài 2
1. **Kiểm thử độc lập với trình duyệt:**
   - Khởi động server ở `http://localhost:8080/`, mở trình duyệt truy cập `http://localhost:8080/`.
   - Kiểm tra trang HTML mẫu hiển thị trên trình duyệt và dòng request mới xuất hiện trong `dgvRequests`.
   - Thử truy cập `http://localhost:8080/hello?name=UIT&class=NT106` và kiểm tra Query String hiển thị đúng ở tab **Request Body / Query**.
2. **Kiểm thử phục vụ file tĩnh:**
   - Tạo một thư mục tạm có file `index.html` (và tùy chọn `style.css`), chọn vào **Web Root**, mở lại `http://localhost:8080/index.html` và thử một đường dẫn không tồn tại để kiểm tra trả về `404`.
3. **Kiểm thử liên kết trực tiếp Bài 1 ↔ Bài 2:**
   - Mở đồng thời cả **Bài 2 (Server)** và **Bài 1 (Client)** từ cửa sổ Launcher.
   - Trên **Bài 2**: đặt `Set-Cookie` là `session_id=NETLAB01; Path=/` rồi nhấn **Start Server**.
   - Trên **Bài 1**: gửi `GET` tới `http://localhost:8080/` → kiểm tra `Cookies` có xuất hiện `session_id`, `Response Headers` có `Content-Type` đúng cấu hình, và `Web Preview` hiển thị trang HTML mẫu.
   - Trên **Bài 1**: đổi method sang `POST`, nhập body `mssv=24520001&ten=NguyenVanA`, nhấn **Send Request** → quay lại **Bài 2**, chọn dòng `POST` trong `dgvRequests` và kiểm tra tab **Request Body / Query** hiển thị đúng nội dung đã gửi.
   - Thử đổi `Status Code` bên **Bài 2** sang `404 Not Found` hoặc `500 Internal Server Error`, gửi lại từ **Bài 1** và xác nhận huy hiệu trạng thái bên **Bài 1** phản ánh đúng mã lỗi.

---

## Yêu cầu chung & Lưu ý kỹ thuật

1. **Không làm treo giao diện (UI freeze):** Các tác vụ mạng (gửi yêu cầu bằng `HttpClient`, tải file, vòng lặp chờ `HttpListener`) nên chạy bất đồng bộ (`async`/`await` hoặc thread nền). Khi cập nhật giao diện từ thread nền cần đảm bảo gọi trên UI thread.
2. **Xử lý ngoại lệ đầy đủ:** Bắt và hiển thị thông báo dễ hiểu cho các lỗi thường gặp (`HttpRequestException`, `TaskCanceledException` khi timeout, URL trống/sai định dạng, cổng đang được sử dụng, đường dẫn lưu file không hợp lệ, lỗi quyền khi dùng prefix không phải `localhost`).
3. **Quản lý tài nguyên:** Giải phóng đúng cách `HttpResponseMessage`, `HttpRequestMessage`, `Stream`, `FileStream`, `HttpListenerResponse`, và dừng `HttpListener` khi đóng form (`FormClosing`). Với `HttpClient`, nên tái sử dụng hợp lý thay vì tạo/hủy liên tục mỗi request (trừ khi thay đổi cấu hình `HttpClientHandler` như `AllowAutoRedirect`, `Timeout` hoặc `CookieContainer`).
4. **Quy tắc Prefix của `HttpListener`:** Luôn có dấu `/` ở cuối (ví dụ `http://localhost:8080/`). Khuyến nghị dùng `localhost` hoặc `127.0.0.1` khi chạy thực hành để tránh lỗi quyền Administrator trên Windows.
5. **Tôn trọng cấu trúc project:** Giữ nguyên các control và sự kiện đã thiết kế trong `*.Designer.cs`, chỉ bổ sung logic xử lý và helper method trong `HttpClientLabForm.cs` và `HttpServerLabForm.cs`.
