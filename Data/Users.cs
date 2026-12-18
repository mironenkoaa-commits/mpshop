// Пользователи: вход, регистрация, профиль и роли
using InternetMagazinElektroniki.Models;

namespace InternetMagazinElektroniki.Data
{
    // работа с пользователями: вход, регистрация, роли и профиль
    public static class Users
    {
        // есть ли пользователь с таким логином
        public static bool LoginExists(string login) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM Users WHERE Login = $login", ("$login", login))) > 0;

        // проверка логина и пароля (пароль сравниваем в виде хеша)
        public static bool CheckPassword(string login, string password) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM Users WHERE Login = $login AND Password = $password",
                ("$login", login),
                ("$password", PasswordHasher.Hash(password)))) == 1;

        public static string? GetFullName(string login) =>
            Db.Scalar("SELECT FullName FROM Users WHERE Login = $login", ("$login", login)) as string;

        public static string? GetRole(string login) =>
            Db.Scalar("SELECT Role FROM Users WHERE Login = $login", ("$login", login)) as string;

        public static int? GetId(string login) =>
            Db.Scalar("SELECT Id FROM Users WHERE Login = $login", ("$login", login)) is { } value
                ? Convert.ToInt32(value)
                : null;

        // один пользователь по Id
        public static User? Get(int userId) =>
            Db.Query("SELECT Id, FullName, Phone, Login, Role FROM Users WHERE Id = $id",
                MapUser,
                ("$id", userId)).FirstOrDefault();

        // все пользователи (сначала по роли, потом по ФИО)
        public static List<User> All() =>
            Db.Query("SELECT Id, FullName, Phone, Login, Role FROM Users ORDER BY Role, FullName",
                MapUser);

        // меняет роль пользователя
        public static void SetRole(int userId, string role) =>
            Db.Execute("UPDATE Users SET Role = $r WHERE Id = $id",
                ("$r", role),
                ("$id", userId));

        // добавляет нового пользователя (пароль сразу хешируется)
        public static void Add(string fullName, string phone, string login, string password,
            string role = Roles.Buyer) =>
            Db.Execute(
                "INSERT INTO Users (FullName, Phone, Login, Password, Role) " +
                "VALUES ($fullName, $phone, $login, $password, $role)",
                ("$fullName", fullName),
                ("$phone", phone),
                ("$login", login),
                ("$password", PasswordHasher.Hash(password)),
                ("$role", role));

        // сохраняет ФИО и телефон в личном кабинете
        public static void UpdateProfile(int userId, string fullName, string phone) =>
            Db.Execute("UPDATE Users SET FullName = $fullName, Phone = $phone WHERE Id = $id",
                ("$fullName", fullName.Trim()),
                ("$phone", phone.Trim()),
                ("$id", userId));

        // проверка текущего пароля пользователя
        public static bool CheckPasswordById(int userId, string password) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM Users WHERE Id = $id AND Password = $p",
                ("$id", userId),
                ("$p", PasswordHasher.Hash(password)))) == 1;

        // установка нового пароля
        public static void ChangePassword(int userId, string newPassword) =>
            Db.Execute("UPDATE Users SET Password = $p WHERE Id = $id",
                ("$p", PasswordHasher.Hash(newPassword)),
                ("$id", userId));

        // превращает строку из БД в объект User
        private static User MapUser(Microsoft.Data.Sqlite.SqliteDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            FullName = reader.GetString(1),
            Phone = Db.Text(reader, 2),
            Login = reader.GetString(3),
            Role = reader.GetString(4)
        };
    }
}
