using System.Security.Cryptography;
using System.Text;

namespace PasswordHasherLibrary
{
    /// <summary>
    /// Класс для хэширования паролей алгоритмом SHA256
    /// </summary>
    public class Sha256Hasher
    {
        /// <summary>
        /// Получение хэша пароля
        /// </summary>
        /// <param name="password">Исходный пароль</param>
        /// <returns>Хэш пароля в формате hex-строки</returns>
        public static string GetPasswordHash(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] sourceBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256Hash.ComputeHash(sourceBytes);

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    builder.Append(hashBytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}