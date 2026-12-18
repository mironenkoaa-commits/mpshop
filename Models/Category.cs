// Модель категории товаров
namespace InternetMagazinElektroniki.Models
{
    // категория товаров
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }

        // количество товаров в категории (считается при выборке из БД)
        public int ProductCount { get; set; }
    }
}
