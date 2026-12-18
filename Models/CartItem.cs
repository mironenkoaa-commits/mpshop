// Модель строки корзины
namespace InternetMagazinElektroniki.Models
{
    // одна строка корзины
    public class CartItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string Brand { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // остаток товара на складе (нужен для проверки количества)
        public int Stock { get; set; }

        // сумма по строке = цена * количество
        public decimal Sum => Price * Quantity;
    }
}
