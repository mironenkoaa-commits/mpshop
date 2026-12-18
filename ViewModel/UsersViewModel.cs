// ViewModel пользователей: список и выдача ролей
using System.Collections.ObjectModel;
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Models;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // раздел администратора «Пользователи»: просмотр и выдача ролей
    public class UsersViewModel : ViewModelBase
    {
        private readonly int _currentUserId;

        private User? _selected;
        private string _selectedRole = Roles.Buyer;
        private string _info = "";

        public ObservableCollection<User> Accounts { get; } = new();
        // роли для выпадающего списка
        public List<string> RoleList { get; } = new() { Roles.Buyer, Roles.Manager, Roles.Admin };

        public User? Selected
        {
            get => _selected;
            set
            {
                if (SetProperty(ref _selected, value))
                    SelectedRole = value?.Role ?? Roles.Buyer;
            }
        }

        public string SelectedRole
        {
            get => _selectedRole;
            set => SetProperty(ref _selectedRole, value);
        }

        public string Info
        {
            get => _info;
            private set => SetProperty(ref _info, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand ApplyCommand { get; }

        public UsersViewModel(int currentUserId)
        {
            _currentUserId = currentUserId;

            RefreshCommand = new RelayCommand(_ => Load(Selected?.Id));
            ApplyCommand = new RelayCommand(_ => Apply());

            Load();
        }

        // загружает список учётных записей
        private void Load(int? keepId = null)
        {
            Accounts.Clear();

            foreach (var user in Data.Users.All())
                Accounts.Add(user);

            Selected = keepId is null
                ? Accounts.FirstOrDefault()
                : Accounts.FirstOrDefault(u => u.Id == keepId) ?? Accounts.FirstOrDefault();
        }

        // назначает выбранную роль пользователю
        private void Apply()
        {
            Info = "";

            if (Selected is null)
            {
                Info = "Выберите пользователя.";
                return;
            }

            // себе роль менять нельзя
            if (Selected.Id == _currentUserId)
            {
                Info = "Свою роль изменить нельзя.";
                return;
            }

            if (SelectedRole == Selected.Role)
            {
                Info = "У пользователя уже эта роль.";
                return;
            }

            var login = Selected.Login;
            Data.Users.SetRole(Selected.Id, SelectedRole);
            Info = $"Пользователю {login} выдана роль «{SelectedRole}».";
            Load(Selected.Id);
        }
    }
}
