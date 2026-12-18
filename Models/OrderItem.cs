// Модель позиции заказа
namespace InternetMagazinElektroniki.Models
{
    // позиция заказа (товар, цена и количество на момент покупки)
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // сумма по позиции
        public decimal Sum => Price * Quantity;
    }
}
