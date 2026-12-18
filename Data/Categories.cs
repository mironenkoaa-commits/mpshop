// Категории товаров: список, проверка названия, добавление и удаление
using InternetMagazinElektroniki.Models;

namespace InternetMagazinElektroniki.Data
{
    // работа с категориями товаров
    public static class Categories
    {
        // все категории + количество товаров в каждой
        public static List<Category> All() =>
            Db.Query("""
                SELECT c.Id, c.Name, c.Description,
                       (SELECT COUNT(*) FROM Products p WHERE p.CategoryId = c.Id) AS ProductCount
                FROM Categories c
                ORDER BY c.Name
                """,
                reader => new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = Db.Text(reader, 2),
                    ProductCount = reader.GetInt32(3)
                });

        // одна категория по Id
        public static Category? Get(int categoryId) =>
            All().FirstOrDefault(c => c.Id == categoryId);

        // проверка, есть ли уже категория с таким названием
        public static bool NameExists(string name, int exceptId = 0) =>
            All().Any(c => c.Id != exceptId &&
                string.Equals(c.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));

        // добавляет категорию
        public static int Add(string name, string? description) =>
            Convert.ToInt32(Db.Insert(
                "INSERT INTO Categories (Name, Description) VALUES ($name, $description)",
                ("$name", name.Trim()),
                ("$description", string.IsNullOrWhiteSpace(description) ? null : description.Trim())));

        // изменяет категорию
        public static void Update(int categoryId, string name, string? description) =>
            Db.Execute("UPDATE Categories SET Name = $name, Description = $description WHERE Id = $id",
                ("$name", name.Trim()),
                ("$description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()),
                ("$id", categoryId));

        // удаляет категорию
        public static void Delete(int categoryId) =>
            Db.Execute("DELETE FROM Categories WHERE Id = $id", ("$id", categoryId));
    }
}
