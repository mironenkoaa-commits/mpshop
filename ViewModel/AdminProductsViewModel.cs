// ViewModel раздела «Товары»: таблица и редактор товара
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // раздел администратора «Товары»: таблица и редактор товара
    public class AdminProductsViewModel : ViewModelBase
    {
        // Id редактируемого товара (null — значит создаём новый)
        private int? _editingId;
        private Product? _selectedItem;
        private Category? _selectedCategory;
        private string _name = "";
        private string _brand = "";
        private string _priceText = "";
        private string _stockText = "0";
        private string _description = "";
        private string _info = "";

        public ObservableCollection<Product> Items { get; } = new();
        public ObservableCollection<Category> Categories { get; } = new();

        // заголовок редактора зависит от режима
        public string EditorTitle => _editingId is null ? "Новый товар" : "Редактирование товара";

        public Product? SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (!SetProperty(ref _selectedItem, value) || value is null)
                    return;

                // при выборе товара заполняем поля формы его данными
                _editingId = value.Id;
                SelectedCategory = Categories.FirstOrDefault(c => c.Id == value.CategoryId);
                Name = value.Name;
                Brand = value.Brand;
                PriceText = value.Price.ToString("0.##", CultureInfo.InvariantCulture);
                StockText = value.Stock.ToString();
                Description = value.Description;
                Info = "";
                OnPropertyChanged(nameof(EditorTitle));
            }
        }

        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        public string Name { get => _name; set => SetProperty(ref _name, value); }
        public string Brand { get => _brand; set => SetProperty(ref _brand, value); }
        public string PriceText { get => _priceText; set => SetProperty(ref _priceText, value); }
        public string StockText { get => _stockText; set => SetProperty(ref _stockText, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }
        public string Info { get => _info; private set => SetProperty(ref _info, value); }

        public ICommand RefreshCommand { get; }
        public ICommand NewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }

        public AdminProductsViewModel()
        {
            RefreshCommand = new RelayCommand(_ => Load(_editingId));
            NewCommand = new RelayCommand(_ => New());
            SaveCommand = new RelayCommand(_ => Save());
            DeleteCommand = new RelayCommand(_ => Delete());

            Load();
        }

        // загружает категории для выпадающего списка
        private void LoadCategories()
        {
            Categories.Clear();
            foreach (var category in Data.Categories.All())
                Categories.Add(category);
        }

        // загружает таблицу товаров и выбирает нужную строку
        private void Load(int? keepId = null)
        {
            LoadCategories();

            Items.Clear();
            foreach (var product in Data.Products.All())
                Items.Add(product);

            var item = keepId is null
                ? Items.FirstOrDefault()
                : Items.FirstOrDefault(p => p.Id == keepId) ?? Items.FirstOrDefault();

            if (item is null)
            {
                SelectedItem = null;
                ClearEditor();
            }
            else
            {
                SelectedItem = item;
            }
        }

        // подготовка формы для нового товара
        private void New()
        {
            SelectedItem = null;
            ClearEditor();
            Info = "Заполните данные нового товара.";
        }

        // очищает поля редактора
        private void ClearEditor()
        {
            _editingId = null;
            SelectedCategory = Categories.FirstOrDefault();
            Name = "";
            Brand = "";
            PriceText = "";
            StockText = "0";
            Description = "";
            OnPropertyChanged(nameof(EditorTitle));
        }

        // проверяет поля и сохраняет товар (новый или изменённый)
        private void Save()
        {
            Info = "";

            if (SelectedCategory is null)
            {
                Info = "Выберите категорию.";
                return;
            }

            var name = Name.Trim();
            if (name.Length == 0)
            {
                Info = "Укажите название товара.";
                return;
            }

            if (!TryParsePrice(PriceText, out var price) || price < 0)
            {
                Info = "Цена должна быть числом не меньше нуля.";
                return;
            }

            if (!int.TryParse(StockText.Trim(), out var stock) || stock < 0)
            {
                Info = "Остаток должен быть целым числом не меньше нуля.";
                return;
            }

            var added = _editingId is null;
            int id;

            if (added)
            {
                id = Data.Products.Add(SelectedCategory.Id, name, Brand.Trim(), price, stock, Description.Trim());
            }
            else
            {
                id = _editingId!.Value;
                Data.Products.Update(id, SelectedCategory.Id, name, Brand.Trim(), price, stock, Description.Trim());
            }

            Load(id);
            Info = added ? "Товар добавлен." : "Товар сохранён.";
        }

        // удаляет товар, если он ещё не используется в заказах
        private void Delete()
        {
            Info = "";

            if (SelectedItem is null)
            {
                Info = "Выберите товар.";
                return;
            }

            if (Data.Products.InOrders(SelectedItem.Id))
            {
                Info = "Товар уже есть в заказах, поэтому удалить его нельзя. Можно уменьшить остаток до нуля.";
                return;
            }

            var name = SelectedItem.Name;
            Data.Products.Delete(SelectedItem.Id);
            Load();
            Info = $"Товар «{name}» удалён.";
        }

        // цена может быть записана и с запятой, и с точкой
        private static bool TryParsePrice(string text, out decimal price) =>
            decimal.TryParse(text.Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out price);
    }
}
