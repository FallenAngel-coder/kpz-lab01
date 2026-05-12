using System;
using System.Security.Cryptography;

namespace Exam.Services
{
    /// <summary>
    /// Сервіс для безпечного хешування та перевірки паролів.
    /// Використовує алгоритм PBKDF2 з HMACSHA256, 128-бітною сіллю та 256-бітним підключем.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // 128 біт
        private const int KeySize = 32;  // 256 біт
        private const int Iterations = 100000; // 100 000 ітерацій

        /// <summary>
        /// Хешує пароль з використанням PBKDF2.
        /// </summary>
        /// <param name="password">Пароль у відкритому вигляді.</param>
        /// <returns>Хеш пароля у форматі Base64(salt + key).</returns>
        public static string Hash(string password)
        {
            // Генеруємо криптографічно стійку сіль
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // Обчислюємо ключ через PBKDF2
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] key = deriveBytes.GetBytes(KeySize);

                // Об'єднуємо сіль і ключ в один масив
                byte[] result = new byte[SaltSize + KeySize];
                Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
                Buffer.BlockCopy(key, 0, result, SaltSize, KeySize);

                return Convert.ToBase64String(result);
            }
        }

        /// <summary>
        /// Перевіряє, чи відповідає пароль збереженому хешу.
        /// </summary>
        /// <param name="password">Пароль для перевірки.</param>
        /// <param name="hashedPassword">Збережений хеш пароля.</param>
        /// <returns>true, якщо пароль правильний; інакше false.</returns>
        public static bool Verify(string password, string hashedPassword)
        {
            try
            {
                // Декодуємо збережений хеш
                byte[] hashBytes = Convert.FromBase64String(hashedPassword);

                // Витягуємо сіль (перші SaltSize байт)
                byte[] salt = new byte[SaltSize];
                Buffer.BlockCopy(hashBytes, 0, salt, 0, SaltSize);

                // Витягуємо збережений ключ (решта байт)
                byte[] storedKey = new byte[KeySize];
                Buffer.BlockCopy(hashBytes, SaltSize, storedKey, 0, KeySize);

                // Обчислюємо ключ для введеного пароля з тією ж сіллю
                using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] computedKey = deriveBytes.GetBytes(KeySize);

                    // Порівнюємо ключі (захист від timing attacks)
                    return CryptographicOperations.FixedTimeEquals(computedKey, storedKey);
                }
            }
            catch
            {
                return false;
            }
        }
    }
}