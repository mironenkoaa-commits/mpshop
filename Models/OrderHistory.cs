// Модель записи истории статусов заказа
namespace InternetMagazinElektroniki.Models
{
    // запись истории статусов заказа
    public class OrderHistory
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Status { get; set; } = "";
        public string? Comment { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
