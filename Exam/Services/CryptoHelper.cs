using System;
using System.Text;

namespace Exam.Services
{
    public static class CryptoHelper
    {
        /// <summary>
        /// Обчислює MD5-хеш для заданого рядка.
        /// УВАГА: MD5 є криптографічно небезпечним для паролів.
        /// Для паролів використовуйте PasswordHasher.
        /// Цей метод залишено для сумісності з API та інших потреб.
        /// </summary>
        /// <param name="input">Вхідний рядок для хешування.</param>
        /// <returns>MD5-хеш у вигляді шістнадцяткового рядка.</returns>
        public static string GetMD5(string input)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);
            }
        }
    }
}