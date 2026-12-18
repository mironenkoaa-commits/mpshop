// ViewModel статистики магазина
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // страница статистики администратора
    public class StatsViewModel : ViewModelBase
    {
        private int _usersCount;
        private int _productsCount;
        private int _ordersCount;
        private int _activeCount;
        private int _deliveredCount;
        private int _cancelledCount;
        private int _lowStockCount;
        private decimal _revenue;
        private string _updatedAt = "";

        // товары, которые скоро закончатся
        public ObservableCollection<Product> LowStock { get; } = new();

        public int UsersCount { get => _usersCount; private set => SetProperty(ref _usersCount, value); }
        public int ProductsCount { get => _productsCount; private set => SetProperty(ref _productsCount, value); }
        public int OrdersCount { get => _ordersCount; private set => SetProperty(ref _ordersCount, value); }
        public int ActiveCount { get => _activeCount; private set => SetProperty(ref _activeCount, value); }
        public int DeliveredCount { get => _deliveredCount; private set => SetProperty(ref _deliveredCount, value); }
        public int CancelledCount { get => _cancelledCount; private set => SetProperty(ref _cancelledCount, value); }
        public int LowStockCount { get => _lowStockCount; private set => SetProperty(ref _lowStockCount, value); }
        public decimal Revenue { get => _revenue; private set => SetProperty(ref _revenue, value); }
        public string UpdatedAt { get => _updatedAt; private set => SetProperty(ref _updatedAt, value); }

        public ICommand RefreshCommand { get; }

        public StatsViewModel()
        {
            RefreshCommand = new RelayCommand(_ => Load());
            Load();
        }

        // собирает все показатели из базы
        private void Load()
        {
            const int threshold = 3;

            UsersCount = Data.Statistics.UsersCount();
            ProductsCount = Data.Statistics.ProductsCount();
            OrdersCount = Data.Statistics.OrdersCount();
            ActiveCount = Data.Statistics.ActiveCount();
            DeliveredCount = Data.Statistics.DeliveredCount();
            CancelledCount = Data.Statistics.CancelledCount();
            LowStockCount = Data.Statistics.LowStockCount(threshold);
            Revenue = Data.Statistics.Revenue();

            LowStock.Clear();
            foreach (var product in Data.Products.LowStock(threshold))
                LowStock.Add(product);

            UpdatedAt = "Обновлено: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }
    }
}
