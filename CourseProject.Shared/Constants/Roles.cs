using System;
using System.Collections.Generic;
using System.Text;

namespace CourseProject.Shared.Constants
{
    public static class AppRoles
    {
        public const string Administrator = "Администратор";
        public const string Manager = "Менеджер";
        public const string Master = "Мастер";
        public const string Client = "Зарегистрированый пользователь";

        public static int GetRoleId(string roleName)
        {
            return roleName switch
            {
                Administrator => 1,
                Manager => 2,
                Master => 3,
                Client => 4,
                _ => 4
            };
        }
    }

    public static class RequestStatuses
    {
        public const string UnderReview = "На рассмотрении";
        public const string InProgress = "В работе";
        public const string Completed = "Выполнена";
        public const string Rejected = "Отклонена";
    }
}
