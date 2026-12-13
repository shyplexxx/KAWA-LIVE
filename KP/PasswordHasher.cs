using System;
using System.Security.Cryptography;
using System.Text;

namespace KP // Укажите пространство имён вашего проекта
{
    public static class PasswordHasher
    {
        // Превращает обычный пароль в 64-символьный хэш SHA-256
        public static string HashPassword(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plainPassword);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder(64);
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        // Проверяет введённый пароль против значения из базы данных
        // Поддерживает и уже захэшированные пароли, и старые открытые (для плавной миграции)
        public static bool VerifyPassword(string enteredPlainPassword, string storedValueInDb, out bool needsRehash)
        {
            needsRehash = false;

            if (string.IsNullOrEmpty(enteredPlainPassword) || string.IsNullOrEmpty(storedValueInDb))
                return false;

            string enteredHash = HashPassword(enteredPlainPassword);

            // 1. Основная проверка: сравниваем хэш введённого пароля с хэшем в базе
            if (string.Equals(enteredHash, storedValueInDb, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // 2. Резервная проверка для старых нехэшированных аккаунтов (длиной меньше 64 символов)
            if (storedValueInDb.Length < 64 && enteredPlainPassword == storedValueInDb)
            {
                needsRehash = true; // Сигнал форме входа, что пароль пора обновить в БД на хэш
                return true;
            }

            return false;
        }
    }
}
