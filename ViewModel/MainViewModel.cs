// ViewModel главного окна: меню по роли и текущий раздел
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.ViewModel;

namespace InternetMagazinElektroniki.Mvvm
{
    // главное окно: меню, текущий раздел и информация о пользователе
    public class MainViewModel : ViewModelBase
    {
        private readonly int _userId;
        private string _currentSection = "";
        private object? _currentContent;
        private string _cartSummary = "";

        public string FullName { get; }
        public string Role { get; }
        public bool IsBuyer { get; }
        // пункты бокового меню (зависят от роли)
        public ObservableCollection<string> Menu { get; }

        public string CurrentSection
        {
            get => _currentSection;
            private set => SetProperty(ref _currentSection, value);
        }

        // ViewModel открытого сейчас раздела
        public object? CurrentContent
        {
            get => _currentContent;
            private set => SetProperty(ref _currentContent, value);
        }

        // краткая информация о корзине в верхней панели (только для покупателя)
        public string CartSummary
        {
            get => _cartSummary;
            private set => SetProperty(ref _cartSummary, value);
        }

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        // событие для перехода обратно к окну входа
        public event Action? LogoutRequested;

        public MainViewModel(int userId, string fullName, string role)
        {
            _userId = userId;
            FullName = fullName;
            Role = role;
            IsBuyer = role == Roles.Buyer;
            Menu = MenuItemsFor(role);

            NavigateCommand = new RelayCommand(p => Navigate(p as string ?? ""));
            LogoutCommand = new RelayCommand(_ => LogoutRequested?.Invoke());

            RefreshCart();
            // при входе открываем первый пункт меню
            Navigate(Menu.Count > 0 ? Menu[0] : "");
        }

        // открывает нужный раздел: создаёт его ViewModel и кладёт в CurrentContent
        private void Navigate(string section)
        {
            CurrentSection = section;

            CurrentContent = section switch
            {
                "Каталог" => new CatalogViewModel(_userId, RefreshCart),
                "Корзина" => new CartViewModel(_userId, RefreshCart),
                "Мои заказы" => new ClientOrdersViewModel(_userId),
                "Заказы" => new ManagerOrdersViewModel(_userId),
                "Статистика" => new StatsViewModel(),
                "Товары" => new AdminProductsViewModel(),
                "Категории" => new AdminCategoriesViewModel(),
                "Пользователи" => new UsersViewModel(_userId),
                "Личный кабинет" => new CabinetViewModel(_userId),
                _ => null
            };
        }

        // обновляет надпись о корзине в верхней панели
        private void RefreshCart()
        {
            if (!IsBuyer)
            {
                CartSummary = "";
                return;
            }

            var count = Cart.Count(_userId);
            CartSummary = count == 0
                ? "Корзина пуста"
                : $"В корзине: {count} шт. на {Cart.Total(_userId):N0} ₽";
        }

        // свой набор пунктов меню для каждой роли
        private static ObservableCollection<string> MenuItemsFor(string role) => role switch
        {
            Roles.Admin => new() { "Статистика", "Заказы", "Товары", "Категории", "Пользователи", "Личный кабинет" },
            Roles.Manager => new() { "Заказы", "Личный кабинет" },
            _ => new() { "Каталог", "Корзина", "Мои заказы", "Личный кабинет" }
        };
    }
}
