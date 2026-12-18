// Статусы заказа и допустимые переходы между ними
namespace InternetMagazinElektroniki.Data
{
    // статусы заказа и допустимые переходы между ними
    public static class Statuses
    {
        public const string New = "Новый";
        public const string Confirmed = "Подтверждён";
        public const string Assembled = "Собран";
        public const string Delivered = "Доставлен";
        public const string Cancelled = "Отменён";

        // доставленный или отменённый заказ уже закрыт
        public static bool IsClosed(string status) =>
            status == Delivered || status == Cancelled;

        // какие статусы доступны дальше из текущего
        public static List<string> Next(string status) => status switch
        {
            New => new() { Confirmed, Cancelled },
            Confirmed => new() { Assembled, Cancelled },
            Assembled => new() { Delivered, Cancelled },
            _ => new()
        };
    }
}
