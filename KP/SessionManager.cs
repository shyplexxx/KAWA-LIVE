using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KP
{
    public class SessionManager
    {
        public static string CurrentUserFullName { get; set; } = null;
        public static int CurrentUserId { get; set; }

        public static string Urole { get; set; } = null;

        public static bool IsGuest { get; set; } = false;

        // Параметр бездействия пользователя в секундах (по умолчанию 30)
        public static int InactivityTimeoutSeconds { get; set; } = 30;

        // Событие для сброса таймера в главной форме
        public static event Action OnUserActivity;

        // Вызывать этот метод при любом клике или нажатии клавиши
        public static void RegisterActivity()
        {
            OnUserActivity?.Invoke();
        }

        public static void Logout()
        {
            CurrentUserFullName = null;
            IsGuest = false;
        }

        public static string GetShortFullName(string fullName, int maxLength = 25)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "Не указан";

            // Разбиваем строку на слова (Фамилия, Имя, Отчество)
            string[] parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string result;

            if (parts.Length >= 3)
            {
                // Фамилия + инициалы имени и отчества
                result = $"{parts[0]} {char.ToUpper(parts[1][0])}. {char.ToUpper(parts[2][0])}.";
            }
            else if (parts.Length == 2)
            {
                // Фамилия + инициал имени
                result = $"{parts[0]} {char.ToUpper(parts[1][0])}.";
            }
            else
            {
                // Только одно слово
                result = parts[0];
            }

            // Страховка на случай сверхдлинной фамилии
            if (result.Length > maxLength)
            {
                result = result.Substring(0, maxLength - 3) + "...";
            }

            return result;
        }

        public static string GetTruncatedFullName(string fullName, int maxLength = 75)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "Не указан";

            // Убираем двойные пробелы по краям и внутри строки
            string cleanName = string.Join(" ", fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));

            if (cleanName.Length <= maxLength)
                return cleanName;

            return cleanName.Substring(0, maxLength - 3).TrimEnd() + "...";
        }


    }
}
