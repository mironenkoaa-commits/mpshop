// Модель товара
namespace InternetMagazinElektroniki.Models
{
    // товар каталога
    public class Product
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        // название категории подставляется из БД для показа в таблице
        public string CategoryName { get; set; } = "";
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
