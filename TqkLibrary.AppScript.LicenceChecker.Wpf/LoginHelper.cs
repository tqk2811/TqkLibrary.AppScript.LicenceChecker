using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TqkLibrary.AppScript.LicenceChecker.Wpf.UI;
using TqkLibrary.Net;
using static TqkLibrary.AppScript.LicenceChecker.AppScriptApi;

namespace TqkLibrary.AppScript.LicenceChecker.Wpf
{
    public static class LoginHelper
    {
        public static SocketsHttpHandler DisableFindIpV6(this SocketsHttpHandler handler)
        {
            handler.ConnectCallback = async (context, cancellationToken) =>
            {
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    await socket.ConnectAsync(context.DnsEndPoint.Host, context.DnsEndPoint.Port, cancellationToken);
                    return new NetworkStream(socket, true);
                }
                catch
                {
                    socket.Dispose();
                    throw;
                }
            };
            return handler;
        }
        public static Account? Login(string apiUrl, string app, Account? savedAccount = null)
        {
            using SocketsHttpHandler socketsHttpHandler = new SocketsHttpHandler().DisableFindIpV6();
            socketsHttpHandler.AllowAutoRedirect = false;
            using AppScriptApi spreadsheetsChecker = new AppScriptApi(apiUrl, socketsHttpHandler);
            LoginWindow loginWindow = new LoginWindow(savedAccount);
            savedAccount = null;
            bool isLoginBusy = false;
            loginWindow.OnLogin += async (account) =>
            {
                if (isLoginBusy) return;
                isLoginBusy = true;
                try
                {
                    loginWindow.Cursor = Cursors.Wait;
                    var result = await spreadsheetsChecker.VerifyAsync(account, app);
                    if (result.Success)
                    {
                        savedAccount = account;
                        loginWindow.Close();
                    }
                    else
                    {
                        MessageBox.Show(
                            result.Message,
                            "Lỗi",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                            );
                    }
                }
                catch (ApiException<string> apiex)
                {
                    MessageBox.Show($"{apiex.Message}\r\n\r\n{apiex.Body}", "ApiException<string>");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.GetType().FullName);
                }
                finally
                {
                    isLoginBusy = false;
                    loginWindow.Cursor = null;
                }
            };
            loginWindow.OnRegisterClick += () =>
            {
                RegisterWindow registerWindow = new RegisterWindow();
                bool isRegisterBusy = false;
                registerWindow.OnRegister += async (account) =>
                {
                    if (isRegisterBusy) return;
                    isRegisterBusy = true;
                    try
                    {
                        registerWindow.Cursor = Cursors.Wait;
                        var result = await spreadsheetsChecker.RegisterAsync(account);
                        MessageBox.Show(
                            result.Message,
                            result.Success ? "Thông báo" : "Lỗi",
                            MessageBoxButton.OK,
                            result.Success ? MessageBoxImage.Information : MessageBoxImage.Error
                            );

                        if (result.Success)
                            registerWindow.Close();
                    }
                    catch (ApiException<string> apiex)
                    {
                        MessageBox.Show($"{apiex.Message}\r\n\r\n{apiex.Body}", "ApiException<string>");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().FullName);
                    }
                    finally
                    {
                        isRegisterBusy = false;
                        registerWindow.Cursor = null;
                    }
                };
                registerWindow.ShowDialog();
            };
            loginWindow.ShowDialog();
            return savedAccount;
        }
    }
}
