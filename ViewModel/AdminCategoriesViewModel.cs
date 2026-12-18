// ViewModel раздела «Категории»: список и редактор категории
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // раздел администратора «Категории»: список и редактор категории
    public class AdminCategoriesViewModel : ViewModelBase
    {
        // Id редактируемой категории (null — создаём новую)
        private int? _editingId;
        private Category? _selectedItem;
        private string _name = "";
        private string _description = "";
        private string _info = "";

        public ObservableCollection<Category> Items { get; } = new();

        public string EditorTitle => _editingId is null ? "Новая категория" : "Редактирование категории";

        public Category? SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (!SetProperty(ref _selectedItem, value) || value is null)
                    return;

                // показываем данные выбранной категории в полях
                _editingId = value.Id;
                Name = value.Name;
                Description = value.Description ?? "";
                Info = "";
                OnPropertyChanged(nameof(EditorTitle));
            }
        }

        public string Name { get => _name; set => SetProperty(ref _name, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }
        public string Info { get => _info; private set => SetProperty(ref _info, value); }

        public ICommand RefreshCommand { get; }
        public ICommand NewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }

        public AdminCategoriesViewModel()
        {
            RefreshCommand = new RelayCommand(_ => Load(_editingId));
            NewCommand = new RelayCommand(_ => New());
            SaveCommand = new RelayCommand(_ => Save());
            DeleteCommand = new RelayCommand(_ => Delete());

            Load();
        }

        // загружает список категорий
        private void Load(int? keepId = null)
        {
            Items.Clear();

            foreach (var category in Data.Categories.All())
                Items.Add(category);

            var item = keepId is null
                ? Items.FirstOrDefault()
                : Items.FirstOrDefault(c => c.Id == keepId) ?? Items.FirstOrDefault();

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

        // подготовка формы для новой категории
        private void New()
        {
            SelectedItem = null;
            ClearEditor();
            Info = "Введите название новой категории.";
        }

        // очищает поля редактора
        private void ClearEditor()
        {
            _editingId = null;
            Name = "";
            Description = "";
            OnPropertyChanged(nameof(EditorTitle));
        }

        // проверяет название и сохраняет категорию
        private void Save()
        {
            Info = "";

            var name = Name.Trim();
            if (name.Length == 0)
            {
                Info = "Укажите название категории.";
                return;
            }

            if (Data.Categories.NameExists(name, _editingId ?? 0))
            {
                Info = "Категория с таким названием уже есть.";
                return;
            }

            var added = _editingId is null;
            int id;

            if (added)
            {
                id = Data.Categories.Add(name, Description.Trim());
            }
            else
            {
                id = _editingId!.Value;
                Data.Categories.Update(id, name, Description.Trim());
            }

            Load(id);
            Info = added ? "Категория добавлена." : "Категория сохранена.";
        }

        // удаляет категорию, только если в ней нет товаров
        private void Delete()
        {
            Info = "";

            if (SelectedItem is null)
            {
                Info = "Выберите категорию.";
                return;
            }

            if (SelectedItem.ProductCount > 0)
            {
                Info = $"В категории «{SelectedItem.Name}» есть товары ({SelectedItem.ProductCount} шт.). " +
                       "Сначала перенесите или удалите их.";
                return;
            }

            var name = SelectedItem.Name;
            Data.Categories.Delete(SelectedItem.Id);
            Load();
            Info = $"Категория «{name}» удалена.";
        }
    }
}
