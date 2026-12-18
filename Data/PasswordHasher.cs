// Хеширование паролей алгоритмом SHA-256
using System.Security.Cryptography;
using System.Text;

namespace InternetMagazinElektroniki
{
    // хеширование паролей алгоритмом SHA-256 перед сохранением в базу
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            // получаем байты пароля и считаем хеш
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            // переводим хеш в строку из шестнадцатеричных символов
            return Convert.ToHexString(bytes);
        }
    }
}
