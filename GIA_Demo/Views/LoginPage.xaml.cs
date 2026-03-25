using GIA_BU_Demo.Models;
using GIA_Demo;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace GIA_BU_Demo.Views
{
    public partial class LoginPage : Page
    {
        private DatabaseHelper db = new DatabaseHelper();

        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            DataTable dt = db.Login(login, password);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                AppState.CurrentUser = new User
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Login = row["Login"].ToString(),
                    FullName = row["FullName"].ToString(),
                    Role = row["Role"].ToString()
                };

                MainWindow.Instance.AppFrame.Navigate(new ProductsPage());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            AppState.CurrentUser = new User
            {
                Id = 0,
                Login = "guest",
                FullName = "Гость",
                Role = "Guest"
            };

            MainWindow.Instance.AppFrame.Navigate(new ProductsPage());
        }
    }
}