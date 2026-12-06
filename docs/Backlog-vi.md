# Backlog

### [Vừa] Mật khẩu lưu và so sánh dạng plaintext

- **Vấn đề**: password ghi thẳng vào cột B và so sánh `password !== cellPasswordValue`; không hash, không giới hạn số lần thử.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/Script.js:53,92-93,146-153`
- **Vì sao**: ai xem được sheet là có toàn bộ mật khẩu; endpoint public dễ bị dò mật khẩu.
- **Ngày ghi**: 2026-11-30

### [Thấp] Sheet `Users` chưa có dòng user nào thì `A3:A{lastRow}` thành range ngược

- **Vấn đề**: `lastRow` = 2 (chỉ có header) làm `A3:A2` bị Sheets chuẩn hoá thành `A2:A3`, quét luôn dòng header; `lastRow` < 2 thì `Register` ghi vào `lastRow + 1` có thể đè header.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/Script.js` (Register, Verify, ChangePass: dòng `getRange(`A3:A${lastRow}`)`, và `userRow = lastRow + 1` trong Register)
- **Vì sao**: username trùng text header bị coi là đã tồn tại / đăng nhập nhầm dòng header.
- **Ngày ghi**: 2026-12-06
