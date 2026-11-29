# Backlog

### [Cao] `Register` cho đăng ký trùng user ở dòng đầu tiên

- **Vấn đề**: kiểm `if (index > 0)` thay vì `index >= 0`; user ở dòng 3 (index 0) đăng ký lại vẫn qua và bị thêm dòng mới.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/Script.js:46`
- **Vì sao**: trùng tài khoản; `Verify` chỉ dùng dòng đầu tìm thấy nên dữ liệu lệch.
- **Ngày ghi**: 2026-11-30

### [Cao] `Register` ghi username/password vào sheet active, không phải sheet `Users`

- **Vấn đề**: dùng `sheet.getRange(...)` (`sheet` là Spreadsheet; A1 notation không kèm tên sheet nên lấy sheet đầu/active) thay vì `users.getRange(...)`, trong khi `lastRow` và checkbox lại tính trên `users`.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/Script.js:52-53`
- **Vì sao**: sheet `Users` không phải sheet đầu thì tài khoản ghi nhầm chỗ, đăng ký báo thành công nhưng không đăng nhập được.
- **Ngày ghi**: 2026-11-30

### [Vừa] Mật khẩu lưu và so sánh dạng plaintext

- **Vấn đề**: password ghi thẳng vào cột B và so sánh `password !== cellPasswordValue`; không hash, không giới hạn số lần thử.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/Script.js:53,92-93,146-153`
- **Vì sao**: ai xem được sheet là có toàn bộ mật khẩu; endpoint public dễ bị dò mật khẩu.
- **Ngày ghi**: 2026-11-30

### [Vừa] `DisableFindIpV6` rò socket khi connect lỗi và bỏ qua cancellation

- **Vấn đề**: `socket.ConnectAsync(host, port)` không truyền `cancellationToken`; exception thì `Socket` không được `Dispose`.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker.Wpf/LoginHelper.cs:22-27`
- **Vì sao**: timeout/huỷ của HttpClient không cắt được kết nối đang treo; rò handle khi mạng lỗi.
- **Ngày ghi**: 2026-11-30

### [Thấp] Đăng ký không khoá đồng thời

- **Vấn đề**: `Register` đọc danh sách rồi ghi `lastRow + 1` không dùng `LockService`.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/Script.js:43-53`
- **Vì sao**: hai request cùng lúc ghi đè cùng một dòng hoặc tạo trùng user.
- **Ngày ghi**: 2026-11-30

### [Thấp] Nút đăng nhập/đăng ký không chặn bấm lặp khi đang gửi

- **Vấn đề**: handler `async` chỉ đổi `Cursor`, không disable nút/Enter; bấm nhiều lần gửi nhiều request song song.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker.Wpf/LoginHelper.cs:37-70,74-102`
- **Vì sao**: request thừa, MessageBox lặp, `Close()` gọi nhiều lần.
- **Ngày ghi**: 2026-11-30

### [Thấp] `RequestAsync` không dispose `HttpResponseMessage` đầu tiên

- **Vấn đề**: response POST (302) không nằm trong `using`.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/AppScriptApi.cs:49-63`
- **Vì sao**: giữ kết nối lâu hơn cần thiết.
- **Ngày ghi**: 2026-11-30
