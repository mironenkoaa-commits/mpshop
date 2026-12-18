// Корзина покупателя: товары, количество, итоговая сумма
using InternetMagazinElektroniki.Models;

namespace InternetMagazinElektroniki.Data
{
    // корзина покупателя: товары, количество и итоговая сумма
    public static class Cart
    {
        // список товаров в корзине пользователя
        public static List<CartItem> Items(int userId) =>
            Db.Query("""
                SELECT ci.Id, ci.ProductId, p.Name, p.Brand, p.Price, ci.Quantity, p.Stock
                FROM CartItems ci
                JOIN Products p ON p.Id = ci.ProductId
                WHERE ci.UserId = $user
                ORDER BY ci.Id
                """,
                reader => new CartItem
                {
                    Id = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    Brand = Db.Text(reader, 3) ?? "",
                    Price = Db.Money(reader, 4),
                    Quantity = reader.GetInt32(5),
                    Stock = reader.GetInt32(6)
                },
                ("$user", userId));

        // добавляет товар в корзину, а если он уже есть — увеличивает количество
        public static void Add(int userId, int productId, int quantity) =>
            Db.Execute("""
                INSERT INTO CartItems (UserId, ProductId, Quantity)
                VALUES ($user, $product, $quantity)
                ON CONFLICT(UserId, ProductId) DO UPDATE SET Quantity = Quantity + excluded.Quantity
                """,
                ("$user", userId),
                ("$product", productId),
                ("$quantity", quantity));

        // меняет количество; если стало 0 или меньше — удаляет строку
        public static void UpdateQuantity(int cartItemId, int quantity)
        {
            if (quantity <= 0)
            {
                Remove(cartItemId);
                return;
            }

            Db.Execute("UPDATE CartItems SET Quantity = $quantity WHERE Id = $id",
                ("$quantity", quantity),
                ("$id", cartItemId));
        }

        // удаляет одну позицию корзины
        public static void Remove(int cartItemId) =>
            Db.Execute("DELETE FROM CartItems WHERE Id = $id", ("$id", cartItemId));

        // очищает всю корзину пользователя (после оформления заказа)
        public static void Clear(int userId) =>
            Db.Execute("DELETE FROM CartItems WHERE UserId = $user", ("$user", userId));

        // сколько штук этого товара уже лежит в корзине
        public static int QuantityInCart(int userId, int productId) =>
            Convert.ToInt32(Db.Scalar(
                "SELECT COALESCE(SUM(Quantity), 0) FROM CartItems WHERE UserId = $user AND ProductId = $product",
                ("$user", userId),
                ("$product", productId)));

        // общее количество единиц товара в корзине (для строки состояния)
        public static int Count(int userId) =>
            Convert.ToInt32(Db.Scalar(
                "SELECT COALESCE(SUM(Quantity), 0) FROM CartItems WHERE UserId = $user",
                ("$user", userId)));

        // общая стоимость корзины
        public static decimal Total(int userId)
        {
            var value = Db.Scalar("""
                SELECT COALESCE(SUM(p.Price * ci.Quantity), 0)
                FROM CartItems ci
                JOIN Products p ON p.Id = ci.ProductId
                WHERE ci.UserId = $user
                """,
                ("$user", userId));

            return value is null ? 0m : Convert.ToDecimal(value);
        }
    }
}
