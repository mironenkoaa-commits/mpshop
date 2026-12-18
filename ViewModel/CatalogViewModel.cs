// ViewModel каталога: поиск, фильтр, выбор товара и корзина
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // каталог товаров: поиск, фильтр, выбор товара и добавление в корзину
    public class CatalogViewModel : ViewModelBase
    {
        private readonly int _userId;
        private readonly Action? _cartChanged;

        private Category? _selectedCategory;
        private Product? _selectedProduct;
        private string _searchText = "";
        private string _quantityText = "1";
        private string _info = "";

        // товары и категории для таблицы и выпадающего списка
        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Category> Categories { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                if (SetProperty(ref _selectedProduct, value))
                {
                    // при выборе другого товара количество сбрасывается на 1
                    QuantityText = "1";
                    OnPropertyChanged(nameof(HasSelectedProduct));
                    OnPropertyChanged(nameof(NoSelectedProduct));
                }
            }
        }

        // какие блоки показывать справа от таблицы
        public bool HasSelectedProduct => SelectedProduct is not null;
        public bool NoSelectedProduct => SelectedProduct is null;

        public string QuantityText
        {
            get => _quantityText;
            set => SetProperty(ref _quantityText, value);
        }

        public string Info
        {
            get => _info;
            private set => SetProperty(ref _info, value);
        }

        public ICommand SearchCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand AddToCartCommand { get; }

        public CatalogViewModel(int userId, Action? cartChanged = null)
        {
            _userId = userId;
            _cartChanged = cartChanged;

            SearchCommand = new RelayCommand(_ => Load());
            ResetCommand = new RelayCommand(_ => Reset());
            AddToCartCommand = new RelayCommand(_ => AddToCart());

            LoadCategories();
            Load();
        }

        // загружает категории и добавляет пункт «Все категории»
        private void LoadCategories()
        {
            Categories.Clear();
            Categories.Add(new Category { Id = 0, Name = "Все категории" });

            foreach (var category in Data.Categories.All())
                Categories.Add(category);

            SelectedCategory = Categories.FirstOrDefault();
        }

        // сброс поиска и фильтра
        private void Reset()
        {
            SearchText = "";
            SelectedCategory = Categories.FirstOrDefault();
            Info = "";
            Load();
        }

        // обновляет таблицу товаров по текущему поиску и категории
        private void Load()
        {
            var keepId = SelectedProduct?.Id;
            var categoryId = SelectedCategory is { Id: > 0 } ? SelectedCategory.Id : (int?)null;

            Products.Clear();
            foreach (var product in Data.Products.Search(SearchText, categoryId))
                Products.Add(product);

            // если товар ещё есть в списке — оставляем его выбранным
            SelectedProduct = keepId is null
                ? null
                : Products.FirstOrDefault(p => p.Id == keepId);

            Info = Products.Count == 0 ? "Товары не найдены." : "";
        }

        // добавляет выбранный товар в корзину с проверкой остатка
        private void AddToCart()
        {
            Info = "";

            if (SelectedProduct is null)
            {
                Info = "Выберите товар в списке.";
                return;
            }

            if (!int.TryParse(QuantityText.Trim(), out var quantity) || quantity <= 0)
            {
                Info = "Количество должно быть целым числом больше нуля.";
                return;
            }

            if (quantity > SelectedProduct.Stock)
            {
                Info = $"На складе осталось только {SelectedProduct.Stock} шт.";
                return;
            }

            var already = Data.Cart.QuantityInCart(_userId, SelectedProduct.Id);
            if (already + quantity > SelectedProduct.Stock)
            {
                Info = $"В корзине уже {already} шт., а на складе {SelectedProduct.Stock} шт.";
                return;
            }

            Data.Cart.Add(_userId, SelectedProduct.Id, quantity);
            // сообщаем главному окну, что корзина изменилась
            _cartChanged?.Invoke();
            Info = $"«{SelectedProduct.Name}» добавлен в корзину ({quantity} шт.).";
        }
    }
}
