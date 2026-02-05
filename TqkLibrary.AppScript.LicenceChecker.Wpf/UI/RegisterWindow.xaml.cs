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
    /// Interaction logic for RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        public event Action<Account>? OnRegister;
        void FireRegister()
        {
            if (!string.IsNullOrWhiteSpace(tbUsername.Text) && !string.IsNullOrWhiteSpace(pbPassword.Password) && !string.IsNullOrWhiteSpace(pbPassword2.Password))
            {
                if (pbPassword.Password.Equals(pbPassword2.Password))
                {
                    OnRegister?.Invoke(new Account()
                    {
                        Username = tbUsername.Text,
                        Password = pbPassword.Password
                    });
                }
                else
                {
                    MessageBox.Show("Mật khẩu không khớp", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e) => FireRegister();

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void input_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter) FireRegister();
        }
    }
}
