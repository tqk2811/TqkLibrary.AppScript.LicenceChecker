# Backlog

### [Vừa] Mật khẩu lưu và so sánh dạng plaintext

- **Vấn đề**: password ghi thẳng vào cột B và so sánh `password !== cellPasswordValue`; không hash, không giới hạn số lần thử.
- **Vị trí**: `TqkLibrary.AppScript.LicenceChecker/Script.js:53,92-93,146-153`
- **Vì sao**: ai xem được sheet là có toàn bộ mật khẩu; endpoint public dễ bị dò mật khẩu.
- **Ngày ghi**: 2026-11-30

