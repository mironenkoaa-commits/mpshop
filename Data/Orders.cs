// Заказы: оформление из корзины, статусы, отмена и история
using Microsoft.Data.Sqlite;
using InternetMagazinElektroniki.Models;

namespace InternetMagazinElektroniki.Data
{
    // заказы: оформление из корзины, смена статусов и история
    public static class Orders
    {
        // общий запрос: заказ + имя и телефон покупателя + имя менеджера
        private const string OrderSelect = """
            SELECT o.Id, o.Number, o.UserId, o.Status, o.Total, o.Address, o.Comment,
                   o.ManagerId, o.CreatedAt, o.UpdatedAt,
                   u.FullName, u.Phone, m.FullName
            FROM Orders o
            JOIN Users u ON u.Id = o.UserId
            LEFT JOIN Users m ON m.Id = o.ManagerId
            """;

        // заказы конкретного покупателя
        public static List<Order> ForUser(int userId) =>
            Db.Query(OrderSelect + " WHERE o.UserId = $user ORDER BY o.CreatedAt DESC, o.Id DESC",
                MapOrder,
                ("$user", userId));

        // все заказы (для менеджера)
        public static List<Order> All() =>
            Db.Query(OrderSelect + " ORDER BY o.CreatedAt DESC, o.Id DESC", MapOrder);

        // состав заказа
        public static List<OrderItem> Items(int orderId) =>
            Db.Query("""
                SELECT Id, OrderId, ProductId, ProductName, Price, Quantity
                FROM OrderItems
                WHERE OrderId = $order
                ORDER BY Id
                """,
                reader => new OrderItem
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    ProductName = reader.GetString(3),
                    Price = Db.Money(reader, 4),
                    Quantity = reader.GetInt32(5)
                },
                ("$order", orderId));

        // история смены статусов заказа
        public static List<OrderHistory> History(int orderId) =>
            Db.Query("""
                SELECT Id, OrderId, Status, Comment, ChangedAt
                FROM OrderHistory
                WHERE OrderId = $order
                ORDER BY ChangedAt, Id
                """,
                reader => new OrderHistory
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    Status = reader.GetString(2),
                    Comment = Db.Text(reader, 3),
                    ChangedAt = Db.Date(reader, 4)
                },
                ("$order", orderId));

        // оформляет заказ из корзины в одной транзакции:
        // проверяет остатки, создаёт заказ и позиции, списывает товар со склада и очищает корзину
        public static int CreateFromCart(int userId, string address, string? comment)
        {
            using var connection = Db.Open();
            using var transaction = connection.BeginTransaction();

            // сначала читаем корзину
            var cart = new List<(int ProductId, string Name, decimal Price, int Quantity, int Stock)>();
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = """
                    SELECT p.Id, p.Name, p.Price, c.Quantity, p.Stock
                    FROM CartItems c
                    JOIN Products p ON p.Id = c.ProductId
                    WHERE c.UserId = $user
                    ORDER BY c.Id
                    """;
                command.Parameters.AddWithValue("$user", userId);

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    cart.Add((
                        reader.GetInt32(0),
                        reader.GetString(1),
                        Convert.ToDecimal(reader.GetDouble(2)),
                        reader.GetInt32(3),
                        reader.GetInt32(4)));
                }
            }

            if (cart.Count == 0)
                throw new InvalidOperationException("Корзина пуста.");

            // проверяем, хватает ли товара на складе
            foreach (var item in cart)
            {
                if (item.Quantity > item.Stock)
                    throw new InvalidOperationException(
                        $"Недостаточно товара «{item.Name}» на складе: осталось {item.Stock} шт.");
            }

            var total = cart.Sum(x => x.Price * x.Quantity);
            var now = Db.ToDb(DateTime.Now);
            // номер следующего заказа: 1001, 1002 и т.д.
            var number = ScalarInt(connection, transaction,
                "SELECT COALESCE(MAX(Number), 1000) + 1 FROM Orders");

            // создаём сам заказ
            var orderId = Insert(connection, transaction, """
                INSERT INTO Orders (Number, UserId, Status, Total, Address, Comment, CreatedAt)
                VALUES ($number, $user, $status, $total, $address, $comment, $now)
                """,
                ("$number", number),
                ("$user", userId),
                ("$status", Statuses.New),
                ("$total", (double)total),
                ("$address", address.Trim()),
                ("$comment", string.IsNullOrWhiteSpace(comment) ? null : comment.Trim()),
                ("$now", now));

            // переносим товары из корзины в заказ и уменьшаем остатки
            foreach (var item in cart)
            {
                Exec(connection, transaction, """
                    INSERT INTO OrderItems (OrderId, ProductId, ProductName, Price, Quantity)
                    VALUES ($order, $product, $name, $price, $quantity)
                    """,
                    ("$order", orderId),
                    ("$product", item.ProductId),
                    ("$name", item.Name),
                    ("$price", (double)item.Price),
                    ("$quantity", item.Quantity));

                Exec(connection, transaction,
                    "UPDATE Products SET Stock = Stock - $quantity WHERE Id = $id",
                    ("$quantity", item.Quantity),
                    ("$id", item.ProductId));
            }

            // первая запись в истории статусов
            Exec(connection, transaction, """
                INSERT INTO OrderHistory (OrderId, Status, Comment, ChangedAt)
                VALUES ($order, $status, $comment, $now)
                """,
                ("$order", orderId),
                ("$status", Statuses.New),
                ("$comment", "Заказ оформлен"),
                ("$now", now));

            // очищаем корзину
            Exec(connection, transaction, "DELETE FROM CartItems WHERE UserId = $user", ("$user", userId));

            transaction.Commit();
            return number;
        }

        // покупатель может отменить только новый заказ
        public static void CancelByClient(int orderId, int userId)
        {
            var status = Db.Scalar(
                "SELECT Status FROM Orders WHERE Id = $id AND UserId = $user",
                ("$id", orderId),
                ("$user", userId)) as string;

            if (status is null)
                throw new InvalidOperationException("Заказ не найден.");

            if (status != Statuses.New)
                throw new InvalidOperationException(
                    "Отменить можно только новый заказ. Если заказ уже обрабатывается, обратитесь к менеджеру.");

            UpdateStatus(orderId, Statuses.Cancelled, null, "Отменён покупателем");
        }

        // менеджер меняет статус по цепочке «Новый → Подтверждён → Собран → Доставлен»;
        // при отмене товары возвращаются на склад
        public static void UpdateStatus(int orderId, string newStatus, int? managerId, string? comment)
        {
            using var connection = Db.Open();
            using var transaction = connection.BeginTransaction();

            // узнаём текущий статус заказа
            string current;
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "SELECT Status FROM Orders WHERE Id = $id";
                command.Parameters.AddWithValue("$id", orderId);
                current = command.ExecuteScalar() as string
                    ?? throw new InvalidOperationException("Заказ не найден.");
            }

            if (current == newStatus)
                throw new InvalidOperationException("У заказа уже этот статус.");

            if (!Statuses.Next(current).Contains(newStatus))
                throw new InvalidOperationException(
                    $"Нельзя перевести заказ из статуса «{current}» в «{newStatus}».");

            if (newStatus == Statuses.Cancelled)
            {
                // возврат товаров на склад при отмене заказа
                Exec(connection, transaction, """
                    UPDATE Products
                    SET Stock = Stock + (
                        SELECT oi.Quantity FROM OrderItems oi
                        WHERE oi.OrderId = $id AND oi.ProductId = Products.Id)
                    WHERE Id IN (SELECT ProductId FROM OrderItems WHERE OrderId = $id)
                    """,
                    ("$id", orderId));
            }

            // обновляем статус и менеджера
            Exec(connection, transaction, """
                UPDATE Orders
                SET Status = $status, ManagerId = COALESCE($manager, ManagerId), UpdatedAt = $now
                WHERE Id = $id
                """,
                ("$status", newStatus),
                ("$manager", managerId),
                ("$now", Db.ToDb(DateTime.Now)),
                ("$id", orderId));

            // пишем запись в историю
            Exec(connection, transaction, """
                INSERT INTO OrderHistory (OrderId, Status, Comment, ChangedAt)
                VALUES ($order, $status, $comment, $now)
                """,
                ("$order", orderId),
                ("$status", newStatus),
                ("$comment", string.IsNullOrWhiteSpace(comment) ? null : comment.Trim()),
                ("$now", Db.ToDb(DateTime.Now)));

            transaction.Commit();
        }

        // вспомогательные методы для работы внутри транзакции
        private static void Exec(SqliteConnection connection, SqliteTransaction transaction,
            string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;

            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);

            command.ExecuteNonQuery();
        }

        private static int ScalarInt(SqliteConnection connection, SqliteTransaction transaction,
            string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;

            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static int Insert(SqliteConnection connection, SqliteTransaction transaction,
            string sql, params (string Name, object? Value)[] parameters)
        {
            Exec(connection, transaction, sql, parameters);
            return ScalarInt(connection, transaction, "SELECT last_insert_rowid()");
        }

        // превращает строку из БД в объект Order
        private static Order MapOrder(SqliteDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Number = reader.GetInt32(1),
            UserId = reader.GetInt32(2),
            Status = reader.GetString(3),
            Total = Db.Money(reader, 4),
            Address = reader.GetString(5),
            Comment = Db.Text(reader, 6),
            ManagerId = Db.Int(reader, 7),
            CreatedAt = Db.Date(reader, 8),
            UpdatedAt = Db.DateOrNull(reader, 9),
            ClientName = reader.GetString(10),
            ClientPhone = Db.Text(reader, 11),
            ManagerName = Db.Text(reader, 12)
        };
    }
}
