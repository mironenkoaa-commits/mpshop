// Модель заказа
using InternetMagazinElektroniki.Data;

namespace InternetMagazinElektroniki.Models
{
    // заказ покупателя
    public class Order
    {
        public int Id { get; set; }
        // номер заказа, который видит пользователь (1001, 1002, ...)
        public int Number { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; } = Statuses.New;
        public decimal Total { get; set; }
        public string Address { get; set; } = "";
        public string? Comment { get; set; }
        public int? ManagerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // дополнительные данные из связанных таблиц (для отображения)
        public string ClientName { get; set; } = "";
        public string? ClientPhone { get; set; }
        public string? ManagerName { get; set; }
    }
}
