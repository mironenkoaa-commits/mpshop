// Заполнение базы демонстрационными пользователями, категориями и товарами
namespace InternetMagazinElektroniki.Data
{
    // начальное заполнение базы демонстрационными данными
    public static class Seed
    {
        public static void Ensure()
        {
            // пользователи по умолчанию
            if (Count("Users") == 0)
            {
                Users.Add("Администратор магазина", "+7 900 000-00-01", "admin", "Admin123!", Roles.Admin);
                Users.Add("Менеджер заказов", "+7 900 000-00-02", "manager", "Manager123!", Roles.Manager);
                Users.Add("Иванов Иван Иванович", "+7 900 000-00-03", "user", "User123!", Roles.Buyer);
            }

            // категории товаров
            if (Count("Categories") == 0)
            {
                Categories.Add("Смартфоны", "Мобильные телефоны и смартфоны");
                Categories.Add("Ноутбуки", "Ноутбуки для работы, учёбы и игр");
                Categories.Add("Телевизоры", "Современные телевизоры и Smart TV");
                Categories.Add("Наушники", "Наушники и гарнитуры");
                Categories.Add("Периферия", "Клавиатуры, мыши, мониторы");
            }

            // товары каталога
            if (Count("Products") == 0)
            {
                var categories = Categories.All().ToDictionary(c => c.Name, c => c.Id);

                Products.Add(categories["Смартфоны"], "Galaxy A55 5G 8/256 ГБ", "Samsung",
                    34990m, 8, "Смартфон с AMOLED-экраном 6,6\", камерой 50 Мп и аккумулятором 5000 мА·ч.");
                Products.Add(categories["Смартфоны"], "Redmi Note 13 8/256 ГБ", "Xiaomi",
                    19990m, 15, "Смартфон с экраном 120 Гц, камерой 108 Мп и быстрой зарядкой 33 Вт.");
                Products.Add(categories["Смартфоны"], "iPhone 15 128 ГБ", "Apple",
                    79990m, 4, "Смартфон с дисплеем Super Retina XDR, чипом A16 Bionic и разъёмом USB-C.");

                Products.Add(categories["Ноутбуки"], "IdeaPad Slim 3 15IAH8", "Lenovo",
                    45990m, 6, "Ноутбук для учёбы и офисных задач: 15,6\", 16 ГБ ОЗУ, SSD 512 ГБ.");
                Products.Add(categories["Ноутбуки"], "Vivobook 16 M1605YA", "ASUS",
                    58990m, 5, "Ноутбук с экраном 16\", процессором Ryzen 7 и SSD 512 ГБ.");
                Products.Add(categories["Ноутбуки"], "MacBook Air 13 M3 8/256 ГБ", "Apple",
                    119990m, 3, "Лёгкий ноутбук с чипом M3, дисплеем Liquid Retina и автономностью до 18 часов.");

                Products.Add(categories["Телевизоры"], "55UR78006LK 55\" 4K", "LG",
                    49990m, 4, "Смарт-телевизор 4K UHD с поддержкой HDR10 Pro и webOS.");
                Products.Add(categories["Телевизоры"], "UE50CU7100UXRU 50\" 4K", "Samsung",
                    44990m, 6, "Смарт-телевизор Crystal UHD 4K с процессором Crystal Processor.");

                Products.Add(categories["Наушники"], "Tune 520BT", "JBL",
                    3490m, 20, "Беспроводные накладные наушники с автономностью до 57 часов.");
                Products.Add(categories["Наушники"], "WH-CH720N", "Sony",
                    9990m, 9, "Беспроводные наушники с активным шумоподавлением и лёгкой конструкцией.");

                Products.Add(categories["Периферия"], "MX Master 3S", "Logitech",
                    8990m, 11, "Беспроводная мышь для работы с сенсором 8000 DPI и бесшумными кнопками.");
                Products.Add(categories["Периферия"], "Alloy Origins Core", "HyperX",
                    7490m, 7, "Компактная механическая клавиатура с подсветкой RGB.");
                Products.Add(categories["Периферия"], "UltraSharp U2723QE 27\"", "Dell",
                    54990m, 2, "27-дюймовый 4K-монитор для профессиональной работы с цветом.");
            }
        }

        // количество строк в таблице
        private static long Count(string table) =>
            Convert.ToInt64(Db.Scalar($"SELECT COUNT(*) FROM {table}"));
    }
}
