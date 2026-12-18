// Статистика для администратора: количество записей и выручка
namespace InternetMagazinElektroniki.Data
{
    // сводные показатели для страницы администратора
    public static class Statistics
    {
        public static int UsersCount() => Count("SELECT COUNT(*) FROM Users");

        public static int ProductsCount() => Count("SELECT COUNT(*) FROM Products");

        public static int OrdersCount() => Count("SELECT COUNT(*) FROM Orders");

        // заказы в работе: новые, подтверждённые и собранные
        public static int ActiveCount() => Count(
            "SELECT COUNT(*) FROM Orders WHERE Status IN ($new, $confirmed, $assembled)",
            ("$new", Statuses.New),
            ("$confirmed", Statuses.Confirmed),
            ("$assembled", Statuses.Assembled));

        public static int DeliveredCount() => Count(
            "SELECT COUNT(*) FROM Orders WHERE Status = $status",
            ("$status", Statuses.Delivered));

        public static int CancelledCount() => Count(
            "SELECT COUNT(*) FROM Orders WHERE Status = $status",
            ("$status", Statuses.Cancelled));

        public static int LowStockCount(int threshold) => Count(
            "SELECT COUNT(*) FROM Products WHERE Stock <= $threshold",
            ("$threshold", threshold));

        // сумма всех неотменённых заказов
        public static decimal Revenue()
        {
            var value = Db.Scalar(
                "SELECT COALESCE(SUM(Total), 0) FROM Orders WHERE Status <> $cancelled",
                ("$cancelled", Statuses.Cancelled));

            return value is null ? 0m : Convert.ToDecimal(value);
        }

        private static int Count(string sql, params (string Name, object? Value)[] parameters) =>
            Convert.ToInt32(Db.Scalar(sql, parameters));
    }
}
