// Запуск приложения: создание таблиц базы данных и демо-данных
using System.Windows;
using Microsoft.Data.Sqlite;
using InternetMagazinElektroniki.Data;

namespace InternetMagazinElektroniki
{
    public partial class App : Application
    {
        // запускается первым при старте программы
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                // создаём таблицы базы данных, если их ещё нет
                Db.Execute("""
                    CREATE TABLE IF NOT EXISTS Users(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Phone TEXT,
                        Login TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL DEFAULT 'Покупатель'
                    );

                    CREATE TABLE IF NOT EXISTS Categories(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL UNIQUE,
                        Description TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Products(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CategoryId INTEGER NOT NULL,
                        Name TEXT NOT NULL,
                        Brand TEXT,
                        Price REAL NOT NULL DEFAULT 0,
                        Stock INTEGER NOT NULL DEFAULT 0,
                        Description TEXT,
                        CreatedAt TEXT NOT NULL,
                        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
                    );

                    CREATE TABLE IF NOT EXISTS CartItems(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        ProductId INTEGER NOT NULL,
                        Quantity INTEGER NOT NULL DEFAULT 1,
                        UNIQUE (UserId, ProductId),
                        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
                        FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS Orders(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Number INTEGER NOT NULL UNIQUE,
                        UserId INTEGER NOT NULL,
                        Status TEXT NOT NULL DEFAULT 'Новый',
                        Total REAL NOT NULL,
                        Address TEXT NOT NULL,
                        Comment TEXT,
                        ManagerId INTEGER,
                        CreatedAt TEXT NOT NULL,
                        UpdatedAt TEXT,
                        FOREIGN KEY (UserId) REFERENCES Users(Id),
                        FOREIGN KEY (ManagerId) REFERENCES Users(Id)
                    );

                    CREATE TABLE IF NOT EXISTS OrderItems(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderId INTEGER NOT NULL,
                        ProductId INTEGER NOT NULL,
                        ProductName TEXT NOT NULL,
                        Price REAL NOT NULL,
                        Quantity INTEGER NOT NULL,
                        FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
                        FOREIGN KEY (ProductId) REFERENCES Products(Id)
                    );

                    CREATE TABLE IF NOT EXISTS OrderHistory(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderId INTEGER NOT NULL,
                        Status TEXT NOT NULL,
                        Comment TEXT,
                        ChangedAt TEXT NOT NULL,
                        FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
                    );
                    """);

                // добавляем демо-пользователей, категории и товары
                Seed.Ensure();
            }
            catch (SqliteException ex)
            {
                // если база недоступна — показываем ошибку и закрываем программу
                MessageBox.Show("Ошибка базы данных:\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}
