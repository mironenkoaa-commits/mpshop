// Товары: поиск, выборка, добавление, изменение и удаление
using Microsoft.Data.Sqlite;
using InternetMagazinElektroniki.Models;

namespace InternetMagazinElektroniki.Data
{
    // работа с товарами: выборка, поиск, добавление, изменение и удаление
    public static class Products
    {
        // общий запрос: товар + название его категории
        private const string SelectSql = """
            SELECT p.Id, p.CategoryId, c.Name, p.Name, p.Brand, p.Price, p.Stock, p.Description, p.CreatedAt
            FROM Products p
            JOIN Categories c ON c.Id = p.CategoryId
            """;

        // все товары по алфавиту
        public static List<Product> All() =>
            Db.Query(SelectSql + " ORDER BY c.Name, p.Name", MapProduct);

        // поиск по названию, бренду или описанию + фильтр по категории
        public static List<Product> Search(string? text, int? categoryId = null)
        {
            var sql = SelectSql + " WHERE 1 = 1";
            var parameters = new List<(string Name, object? Value)>();

            if (categoryId is > 0)
            {
                sql += " AND p.CategoryId = $category";
                parameters.Add(("$category", categoryId));
            }

            if (!string.IsNullOrWhiteSpace(text))
            {
                sql += " AND (p.Name LIKE $text OR p.Brand LIKE $text OR p.Description LIKE $text)";
                parameters.Add(("$text", "%" + text.Trim() + "%"));
            }

            sql += " ORDER BY c.Name, p.Name";
            return Db.Query(sql, MapProduct, parameters.ToArray());
        }

        // один товар по Id
        public static Product? Get(int productId) =>
            Db.Query(SelectSql + " WHERE p.Id = $id", MapProduct, ("$id", productId)).FirstOrDefault();

        // товары с остатком не больше порога
        public static List<Product> LowStock(int threshold) =>
            Db.Query(SelectSql + " WHERE p.Stock <= $threshold ORDER BY p.Stock, p.Name",
                MapProduct, ("$threshold", threshold));

        // есть ли товар в заказах (тогда удалять его нельзя)
        public static bool InOrders(int productId) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM OrderItems WHERE ProductId = $id",
                ("$id", productId))) > 0;

        // добавляет товар и возвращает его новый Id
        public static int Add(int categoryId, string name, string brand, decimal price,
            int stock, string? description) =>
            Convert.ToInt32(Db.Insert("""
                INSERT INTO Products (CategoryId, Name, Brand, Price, Stock, Description, CreatedAt)
                VALUES ($category, $name, $brand, $price, $stock, $description, $created)
                """,
                ("$category", categoryId),
                ("$name", name.Trim()),
                ("$brand", brand.Trim()),
                ("$price", (double)price),
                ("$stock", stock),
                ("$description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()),
                ("$created", Db.ToDb(DateTime.Now))));

        // сохраняет изменения товара
        public static void Update(int productId, int categoryId, string name, string brand,
            decimal price, int stock, string? description) =>
            Db.Execute("""
                UPDATE Products
                SET CategoryId = $category, Name = $name, Brand = $brand,
                    Price = $price, Stock = $stock, Description = $description
                WHERE Id = $id
                """,
                ("$category", categoryId),
                ("$name", name.Trim()),
                ("$brand", brand.Trim()),
                ("$price", (double)price),
                ("$stock", stock),
                ("$description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()),
                ("$id", productId));

        // удаляет товар
        public static void Delete(int productId) =>
            Db.Execute("DELETE FROM Products WHERE Id = $id", ("$id", productId));

        // превращает строку из БД в объект Product
        private static Product MapProduct(SqliteDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            CategoryId = reader.GetInt32(1),
            CategoryName = reader.GetString(2),
            Name = reader.GetString(3),
            Brand = Db.Text(reader, 4) ?? "",
            Price = Db.Money(reader, 5),
            Stock = reader.GetInt32(6),
            Description = Db.Text(reader, 7) ?? "",
            CreatedAt = Db.Date(reader, 8)
        };
    }
}
