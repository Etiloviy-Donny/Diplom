using System;

namespace CourseProject.Services
{
    public static class AuthState
    {
        private static ApiClient _apiClient;

        public static ApiClient ApiClient
        {
            get
            {
                if (_apiClient == null)
                    throw new InvalidOperationException("ApiClient не инициализирован. Вызовите AuthState.Initialize()");
                return _apiClient;
            }
        }

        public static string Token { get; private set; }
        public static int UserId { get; private set; }
        public static string FullName { get; private set; }
        public static string Role { get; private set; }
        public static string Login { get; private set; }
        public static bool IsAuthenticated => !string.IsNullOrEmpty(Token);

        public static void Initialize(string baseUrl)
        {
            _apiClient = new ApiClient(baseUrl);
        }

        public static void SetAuthData(string token, int userId, string fullName, string role, string login = null)
        {
            Token = token;
            UserId = userId;
            FullName = fullName;
            Role = role;
            Login = login;
            _apiClient?.SetToken(token);
        }

        public static void Logout()
        {
            Token = null;
            UserId = 0;
            FullName = null;
            Role = null;
            Login = null;
        }

        public static bool IsAdmin => Role?.Contains("Администратор") == true || Role?.Contains("Administrator") == true;
        public static bool IsManager => Role?.Contains("Менеджер") == true || Role?.Contains("Manager") == true;
        public static bool IsMaster => Role?.Contains("Мастер") == true || Role?.Contains("Master") == true;
        public static bool IsClient => !IsAdmin && !IsManager && !IsMaster;
    }
}