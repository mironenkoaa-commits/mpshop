// ViewModel «Мои заказы»: список заказов и отмена
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // раздел «Мои заказы»: список заказов покупателя и отмена нового заказа
    public class ClientOrdersViewModel : ViewModelBase
    {
        private readonly int _userId;
        private Order? _selectedOrder;
        private string _info = "";

        public ObservableCollection<Order> Orders { get; } = new();
        public ObservableCollection<OrderItem> Items { get; } = new();
        public ObservableCollection<OrderHistory> History { get; } = new();

        public Order? SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                if (SetProperty(ref _selectedOrder, value))
                {
                    // при выборе заказа показываем его состав и историю
                    LoadDetails();
                    Info = "";
                }
            }
        }

        public string Info
        {
            get => _info;
            private set => SetProperty(ref _info, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand CancelCommand { get; }

        public ClientOrdersViewModel(int userId)
        {
            _userId = userId;

            RefreshCommand = new RelayCommand(_ => Load(SelectedOrder?.Id));
            CancelCommand = new RelayCommand(_ => Cancel());

            Load();
        }

        // загружает заказы пользователя
        private void Load(int? keepId = null)
        {
            Orders.Clear();

            foreach (var order in Data.Orders.ForUser(_userId))
                Orders.Add(order);

            SelectedOrder = keepId is null
                ? Orders.FirstOrDefault()
                : Orders.FirstOrDefault(o => o.Id == keepId) ?? Orders.FirstOrDefault();

            LoadDetails();
        }

        // состав и история статусов выбранного заказа
        private void LoadDetails()
        {
            Items.Clear();
            History.Clear();

            if (SelectedOrder is null)
                return;

            foreach (var item in Data.Orders.Items(SelectedOrder.Id))
                Items.Add(item);

            foreach (var record in Data.Orders.History(SelectedOrder.Id))
                History.Add(record);
        }

        // отмена заказа покупателем
        private void Cancel()
        {
            Info = "";

            if (SelectedOrder is null)
            {
                Info = "Выберите заказ.";
                return;
            }

            var number = SelectedOrder.Number;

            try
            {
                Data.Orders.CancelByClient(SelectedOrder.Id, _userId);
                Load(SelectedOrder.Id);
                Info = $"Заказ №{number} отменён.";
            }
            catch (InvalidOperationException ex)
            {
                // например, заказ уже подтверждён менеджером
                Info = ex.Message;
            }
        }
    }
}
