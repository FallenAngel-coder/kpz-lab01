using System;
using System.Text;

namespace Exam.Services
{
    public static class CryptoHelper
    {
        /// <summary>
        /// Обчислює MD5-хеш для заданого рядка.
        /// УВАГА: MD5 є криптографічно небезпечним. 
        /// Для паролів слід використовувати bcrypt, Argon2 або PBKDF2.
        /// </summary>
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