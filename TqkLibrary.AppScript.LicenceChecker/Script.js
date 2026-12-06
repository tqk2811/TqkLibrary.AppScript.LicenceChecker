const SHEET_ID = "<your sheet id>";
const USERS_SHEET_NAME = "Users";

var sheet = null;
var users = null;
function doPost(e) {
  let data = JSON.parse(e.postData.contents);
  let action = data.action;
  if (!action) {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "unknow command" }))
      .setMimeType(ContentService.MimeType.JSON);
  }

  sheet = SpreadsheetApp.openById(SHEET_ID);
  users = sheet.getSheetByName(USERS_SHEET_NAME);

  switch (action) {
    case "register":
      return WithLock(() => Register(e));
    case "changePass":
      return WithLock(() => ChangePass(e));
    case "verify":
      return Verify(e);

    default:
      return ContentService
        .createTextOutput(JSON.stringify({ success: false, message: "unknow command" }))
        .setMimeType(ContentService.MimeType.JSON);
  }
}
// Serialize writers so concurrent register/changePass requests cannot read the same lastRow
function WithLock(fn) {
  let lock = LockService.getScriptLock();
  lock.waitLock(30000);
  try {
    return fn();
  } finally {
    lock.releaseLock();
  }
}
function Register(e) {
  let data = JSON.parse(e.postData.contents);
  let username = data.username;
  let password = data.password;

  if (!username || username === '' || !password || password === '') {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "Username/Password rỗng" }))
      .setMimeType(ContentService.MimeType.JSON);
  }

  let lastRow = users.getLastRow();
  let usernames = users.getRange(`A3:A${lastRow}`).getValues().flat();
  let index = usernames.indexOf(username);
  if (index >= 0) {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "User đã đăng ký rồi" }))
      .setMimeType(ContentService.MimeType.JSON);
  }
  let userRow = lastRow + 1;
  users.getRange(`A${userRow}`).setNumberFormat("@").setValue(username);
  users.getRange(`B${userRow}`).setNumberFormat("@").setValue(password);

  let lastCol = users.getLastColumn();
  let permisionNames = users.getRange(2, 3, 1, lastCol - 3 + 1).getValues().flat()//C2 => {lastCol} 2
  for (let i = 0; i < permisionNames.length; i++) {
    if (permisionNames[i] !== '') {
      let col = i + 3;
      let cell = users.getRange(userRow, col);
      cell.insertCheckboxes();
    }
  }
  return ContentService
    .createTextOutput(JSON.stringify({ success: true, message: "Đăng ký thành công" }))
    .setMimeType(ContentService.MimeType.JSON);
}
function Verify(e) {
  let data = JSON.parse(e.postData.contents);
  let username = data.username;
  let password = data.password;
  let appName = data.app;

  if (!username || username === '' || !password || password === '' || !appName || appName === '') {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "Username/Password/App rỗng" }))
      .setMimeType(ContentService.MimeType.JSON);
  }


  let lastRow = users.getLastRow();
  let usernames = users.getRange(`A3:A${lastRow}`).getValues().flat();
  let index = usernames.indexOf(username);
  if (index == -1) {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "User không tồn tại/sai mật khẩu" }))
      .setMimeType(ContentService.MimeType.JSON);
  }

  let userRow = index + 3;

  let cellPasswordValue = users.getRange(`B${userRow}`).getValue();
  if (password !== cellPasswordValue) {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "User không tồn tại/sai mật khẩu" }))
      .setMimeType(ContentService.MimeType.JSON);
  }
  if (appName !== '') {
    let lastCol = users.getLastColumn();
    let permisionNames = users.getRange(2, 3, 1, lastCol - 3 + 1).getValues().flat()//C2 => {lastCol} 2
    for (let i = 0; i < permisionNames.length; i++) {
      if (permisionNames[i] === appName) {
        let col = i + 3;
        let cell = users.getRange(userRow, col);
        if (cell.getValue() === true) {
          return ContentService
            .createTextOutput(JSON.stringify({ success: true, message: "" }))
            .setMimeType(ContentService.MimeType.JSON);
        }
        break;
      }
    }
  }
  return ContentService
    .createTextOutput(JSON.stringify({ success: false, message: `User chưa được cấp quyền sử dụng "${appName}", vui lòng liên hệ quản lý` }))
    .setMimeType(ContentService.MimeType.JSON);
}
function ChangePass(e) {
  let data = JSON.parse(e.postData.contents);
  let username = data.username;
  let password = data.password;
  let newPassword = data.newPassword;

  if (!username || username === '' || !password || password === '') {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "Username/Password rỗng" }))
      .setMimeType(ContentService.MimeType.JSON);
  }
  if (!newPassword || newPassword === '') {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "Mật khẩu mới rỗng" }))
      .setMimeType(ContentService.MimeType.JSON);
  }

  let lastRow = users.getLastRow();
  let usernames = users.getRange(`A3:A${lastRow}`).getValues().flat();
  let index = usernames.indexOf(username);
  if (index == -1) {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "User không tồn tại/sai mật khẩu" }))
      .setMimeType(ContentService.MimeType.JSON);
  }

  let userRow = index + 3;

  let cellPasswordValue = users.getRange(`B${userRow}`).getValue();
  if (password !== cellPasswordValue) {
    return ContentService
      .createTextOutput(JSON.stringify({ success: false, message: "User không tồn tại/sai mật khẩu" }))
      .setMimeType(ContentService.MimeType.JSON);
  }

  users.getRange(`B${userRow}`).setNumberFormat("@").setValue(newPassword);
  return ContentService
    .createTextOutput(JSON.stringify({ success: true, message: `Đổi mật khẩu thành công` }))
    .setMimeType(ContentService.MimeType.JSON);
}