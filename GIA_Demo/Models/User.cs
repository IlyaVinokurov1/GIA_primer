using GIA_Demo;

namespace GIA_BU_Demo.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }  // Admin, Manager, Client, Guest

        public bool IsAdmin => Role == "Admin";
        public bool IsManager => Role == "Manager" || Role == "Admin";
    }

    // Глобальное состояние текущего пользователя
    public static class AppState
    {
        public static User CurrentUser { get; set; }

        public static void Logout()
        {
            CurrentUser = null;
            MainWindow.Instance.AppFrame.Navigate(new Views.LoginPage());
        }
    }
}