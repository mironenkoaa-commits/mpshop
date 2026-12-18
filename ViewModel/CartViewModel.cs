// ViewModel корзины: количество, удаление и оформление заказа
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // корзина: список товаров, изменение количества и оформление заказа
    public class CartViewModel : ViewModelBase
    {
        private readonly int _userId;
        private readonly Action? _cartChanged;

        private CartItem? _selectedItem;
        private decimal _total;
        private string _address = "";
        private string _comment = "";
        private string _info = "";

        public ObservableCollection<CartItem> Items { get; } = new();

        public CartItem? SelectedItem
        {
            get => _selectedItem;
            set => SetProperty(ref _selectedItem, value);
        }

        public decimal Total
        {
            get => _total;
            private set => SetProperty(ref _total, value);
        }

        public string Address
        {
            get => _address;
            set => SetProperty(ref _address, value);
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
        public ICommand IncreaseCommand { get; }
        public ICommand DecreaseCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand CheckoutCommand { get; }

        public CartViewModel(int userId, Action? cartChanged = null)
        {
            _userId = userId;
            _cartChanged = cartChanged;

            RefreshCommand = new RelayCommand(_ => Load(SelectedItem?.Id));
            IncreaseCommand = new RelayCommand(_ => ChangeQuantity(1));
            DecreaseCommand = new RelayCommand(_ => ChangeQuantity(-1));
            RemoveCommand = new RelayCommand(_ => Remove());
            CheckoutCommand = new RelayCommand(_ => Checkout());

            Load();
        }

        // перечитывает корзину из базы и старается сохранить выбранную строку
        private void Load(int? keepId = null)
        {
            Items.Clear();

            foreach (var item in Data.Cart.Items(_userId))
                Items.Add(item);

            Total = Data.Cart.Total(_userId);
            SelectedItem = keepId is null
                ? Items.FirstOrDefault()
                : Items.FirstOrDefault(i => i.Id == keepId) ?? Items.FirstOrDefault();

            // обновляем надпись о корзине в главном окне
            _cartChanged?.Invoke();
        }

        // кнопки «Увеличить» и «Уменьшить»: delta = +1 или -1
        private void ChangeQuantity(int delta)
        {
            Info = "";

            if (SelectedItem is null)
            {
                Info = "Выберите товар в корзине.";
                return;
            }

            var newQuantity = SelectedItem.Quantity + delta;
            if (newQuantity <= 0)
            {
                Info = "Количество не может быть меньше 1. Для удаления нажмите «Удалить».";
                return;
            }

            if (newQuantity > SelectedItem.Stock)
            {
                Info = $"На складе осталось только {SelectedItem.Stock} шт.";
                return;
            }

            var keepId = SelectedItem.Id;
            Data.Cart.UpdateQuantity(keepId, newQuantity);
            Load(keepId);
        }

        // удаляет выбранную позицию
        private void Remove()
        {
            Info = "";

            if (SelectedItem is null)
            {
                Info = "Выберите товар в корзине.";
                return;
            }

            var name = SelectedItem.ProductName;
            Data.Cart.Remove(SelectedItem.Id);
            Load();
            Info = $"«{name}» удалён из корзины.";
        }

        // оформление заказа из корзины
        private void Checkout()
        {
            Info = "";

            if (Items.Count == 0)
            {
                Info = "Корзина пуста.";
                return;
            }

            if (Address.Trim().Length == 0)
            {
                Info = "Укажите адрес доставки.";
                return;
            }

            try
            {
                var number = Data.Orders.CreateFromCart(_userId, Address.Trim(), Comment.Trim());
                Address = "";
                Comment = "";
                Load();
                Info = $"Заказ №{number} оформлен. Статус заказа смотрите в разделе «Мои заказы».";
            }
            catch (InvalidOperationException ex)
            {
                // например, товара не хватило на складе
                Info = ex.Message;
                Load();
            }
        }
    }
}
