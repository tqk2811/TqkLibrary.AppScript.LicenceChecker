using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static TqkLibrary.AppScript.LicenceChecker.AppScriptApi;

namespace TqkLibrary.AppScript.LicenceChecker.Wpf.UI
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow(Account? account = null)
        {
            InitializeComponent();
            if(account is not null)
            {
                tbUsername.Text = account.Username;
                pbPassword.Password = account.Password;
            }
        }

        public event Action<Account>? OnLogin;
        void FireLogin()
        {
            if (!string.IsNullOrWhiteSpace(tbUsername.Text) && !string.IsNullOrWhiteSpace(pbPassword.Password))
            {
                OnLogin?.Invoke(new Account()
                {
                    Username = tbUsername.Text,
                    Password = pbPassword.Password
                });
            }
        }


        private void btnLogin_Click(object sender, RoutedEventArgs e) => FireLogin();

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) FireLogin();
        }

        public event Action? OnRegisterClick;
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            OnRegisterClick?.Invoke();
        }
    }
}
