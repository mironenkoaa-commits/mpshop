// Работа с базой данных SQLite: подключение, запросы и чтение значений
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;

namespace InternetMagazinElektroniki
{
    // общие методы работы с базой данных SQLite (файл store.db рядом с exe)
    public static class Db
    {
        public static string FilePath { get; } =
            Path.Combine(AppContext.BaseDirectory, "store.db");

        public static string ConnectionString => new SqliteConnectionStringBuilder
        {
            DataSource = FilePath,
            ForeignKeys = true
        }.ToString();

        // открывает новое соединение с базой
        public static SqliteConnection Open()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        // выполняет INSERT / UPDATE / DELETE и возвращает число затронутых строк
        public static int Execute(string sql, params (string Name, object? Value)[] parameters)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);

            return command.ExecuteNonQuery();
        }

        // возвращает одно значение из первой строки запроса
        public static object? Scalar(string sql, params (string Name, object? Value)[] parameters)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);

            var result = command.ExecuteScalar();
            return result is DBNull ? null : result;
        }

        // вставляет запись и возвращает её Id
        public static long Insert(string sql, params (string Name, object? Value)[] parameters)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);

            command.ExecuteNonQuery();

            // узнаём Id только что добавленной строки
            using var idCommand = connection.CreateCommand();
            idCommand.CommandText = "SELECT last_insert_rowid()";
            return Convert.ToInt64(idCommand.ExecuteScalar());
        }

        // выполняет SELECT и превращает каждую строку в объект через map
        public static List<T> Query<T>(string sql, Func<SqliteDataReader, T> map,
            params (string Name, object? Value)[] parameters)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);

            using var reader = command.ExecuteReader();
            var list = new List<T>();
            while (reader.Read())
                list.Add(map(reader));
            return list;
        }

        // безопасное чтение значений из строки результата (NULL не роняет программу)
        public static int? Int(SqliteDataReader reader, int index) =>
            reader.IsDBNull(index) ? null : reader.GetInt32(index);

        public static string? Text(SqliteDataReader reader, int index) =>
            reader.IsDBNull(index) ? null : reader.GetString(index);

        public static decimal Money(SqliteDataReader reader, int index) =>
            Convert.ToDecimal(reader.GetDouble(index));

        // дата хранится в БД строкой в одном формате
        public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        public static string ToDb(DateTime value) =>
            value.ToString(DateFormat, CultureInfo.InvariantCulture);

        public static DateTime FromDb(string value) =>
            DateTime.ParseExact(value, DateFormat, CultureInfo.InvariantCulture);

        public static DateTime Date(SqliteDataReader reader, int index) =>
            FromDb(reader.GetString(index));

        public static DateTime? DateOrNull(SqliteDataReader reader, int index) =>
            reader.IsDBNull(index) ? null : FromDb(reader.GetString(index));
    }
}
