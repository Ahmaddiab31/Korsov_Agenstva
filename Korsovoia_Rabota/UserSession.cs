using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Korsovoia_Rabota
{
    public static class UserSession
    {
        public static string Login { get; set; }
        public static string Role { get; set; }
        public static bool IsLoggedIn { get; set; }

        static UserSession()
        {
            // Инициализация при первом использовании
            Login = null;
            Role = null;
            IsLoggedIn = false;
        }

        public static void LoginUser(string login, string role)
        {
            Login = login;
            Role = role;
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            Login = null;
            Role = null;
            IsLoggedIn = false;
        }

        // Дополнительные методы для проверки прав
        public static bool IsAdmin()
        {
            return IsLoggedIn && Role == "Администратор";
        }

        public static bool IsOperator()
        {
            return IsLoggedIn && Role == "Оператор";
        }

        public static bool HasAccessToEmployees()
        {
            return IsLoggedIn && Role != "Оператор";
        }
    }
}