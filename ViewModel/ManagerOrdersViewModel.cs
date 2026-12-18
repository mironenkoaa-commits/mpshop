// ViewModel заказов менеджера: детали и смена статусов
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // раздел менеджера: все заказы и смена их статусов
    public class ManagerOrdersViewModel : ViewModelBase
    {
        private readonly int _managerId;

        private Order? _selectedOrder;
        private string? _selectedNextStatus;
        private string _comment = "";
        private string _info = "";

        public ObservableCollection<Order> Orders { get; } = new();
        public ObservableCollection<OrderItem> Items { get; } = new();
        public ObservableCollection<OrderHistory> History { get; } = new();
        // статусы, доступные для выбранного заказа
        public ObservableCollection<string> NextStatuses { get; } = new();

        public Order? SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                if (SetProperty(ref _selectedOrder, value))
                {
                    Comment = "";
                    Info = "";
                    LoadDetails();
                }
            }
        }

        public string? SelectedNextStatus
        {
            get => _selectedNextStatus;
            set => SetProperty(ref _selectedNextStatus, value);
        }

        public string Comment
        {
            get => _comment;
            set => SetProperty(ref _comment, value);
        }

        public string Info
        {
            get => _info;
            private set => SetProperty(ref _info, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand ApplyCommand { get; }

        public ManagerOrdersViewModel(int managerId)
        {
            _managerId = managerId;

            RefreshCommand = new RelayCommand(_ => Load(SelectedOrder?.Id));
            ApplyCommand = new RelayCommand(_ => Apply());

            Load();
        }

        // загружает все заказы магазина
        private void Load(int? keepId = null)
        {
            Orders.Clear();

            foreach (var order in Data.Orders.All())
                Orders.Add(order);

            SelectedOrder = keepId is null
                ? Orders.FirstOrDefault()
                : Orders.FirstOrDefault(o => o.Id == keepId) ?? Orders.FirstOrDefault();

            LoadDetails();
        }

        // детали выбранного заказа и список следующих статусов
        private void LoadDetails()
        {
            Items.Clear();
            History.Clear();
            NextStatuses.Clear();

            if (SelectedOrder is null)
            {
                SelectedNextStatus = null;
                return;
            }

            foreach (var item in Data.Orders.Items(SelectedOrder.Id))
                Items.Add(item);

            foreach (var record in Data.Orders.History(SelectedOrder.Id))
                History.Add(record);

            foreach (var status in Statuses.Next(SelectedOrder.Status))
                NextStatuses.Add(status);

            SelectedNextStatus = NextStatuses.FirstOrDefault();
        }

        // применяет выбранный статус к заказу
        private void Apply()
        {
            Info = "";

            if (SelectedOrder is null)
            {
                Info = "Выберите заказ.";
                return;
            }

            if (SelectedNextStatus is null)
            {
                Info = Statuses.IsClosed(SelectedOrder.Status)
                    ? "Заказ уже закрыт, статус изменить нельзя."
                    : "Для этого статуса нет доступных действий.";
                return;
            }

            var next = SelectedNextStatus;
            var reason = Comment.Trim();

            // для отмены причина обязательна
            if (next == Statuses.Cancelled && reason.Length == 0)
            {
                Info = "Для отмены заказа укажите причину в поле «Комментарий».";
                return;
            }

            try
            {
                var number = SelectedOrder.Number;
                Data.Orders.UpdateStatus(SelectedOrder.Id, next, _managerId, reason.Length == 0 ? null : reason);
                Comment = "";
                Load(SelectedOrder.Id);
                Info = $"Заказ №{number}: статус изменён на «{next}».";
            }
            catch (InvalidOperationException ex)
            {
                Info = ex.Message;
            }
        }
    }
}
