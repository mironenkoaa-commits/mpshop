// ViewModel личного кабинета: профиль и смена пароля
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // личный кабинет: профиль и смена пароля
    public class CabinetViewModel : ViewModelBase
    {
        private readonly int _userId;

        private string _fullName = "";
        private string _phone = "";
        private string _info = "";
        private string _oldPassword = "";
        private string _newPassword = "";
        private string _repeatPassword = "";
        private string _passwordInfo = "";

        public string Login { get; }
        public string Role { get; }

        public string FullName
        {
            get => _fullName;
            set => SetProperty(ref _fullName, value);
        }

        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        public string Info
        {
            get => _info;
            private set => SetProperty(ref _info, value);
        }

        public string OldPassword
        {
            get => _oldPassword;
            set => SetProperty(ref _oldPassword, value);
        }

        public string NewPassword
        {
            get => _newPassword;
            set => SetProperty(ref _newPassword, value);
        }

        public string RepeatPassword
        {
            get => _repeatPassword;
            set => SetProperty(ref _repeatPassword, value);
        }

        public string PasswordInfo
        {
            get => _passwordInfo;
            private set => SetProperty(ref _passwordInfo, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand ChangePasswordCommand { get; }

        public CabinetViewModel(int userId)
        {
            _userId = userId;

            // загружаем данные пользователя из базы
            var user = Users.Get(userId);
            Login = user?.Login ?? "";
            Role = user?.Role ?? "";
            FullName = user?.FullName ?? "";
            Phone = user?.Phone ?? "";

            SaveCommand = new RelayCommand(_ => Save());
            ChangePasswordCommand = new RelayCommand(_ => ChangePassword());
        }

        // сохраняет ФИО и телефон
        private void Save()
        {
            Info = "";
            if (string.IsNullOrWhiteSpace(FullName))
            {
                Info = "ФИО не может быть пустым.";
                return;
            }

            Users.UpdateProfile(_userId, FullName, Phone);
            Info = "Данные сохранены.";
        }

        // проверяет старый пароль и ставит новый
        private void ChangePassword()
        {
            PasswordInfo = "";

            if (NewPassword.Length < 4)
            {
                PasswordInfo = "Новый пароль должен быть не короче 4 символов.";
                return;
            }

            if (NewPassword != RepeatPassword)
            {
                PasswordInfo = "Пароли не совпадают.";
                return;
            }

            if (!Users.CheckPasswordById(_userId, OldPassword))
            {
                PasswordInfo = "Текущий пароль указан неверно.";
                return;
            }

            Users.ChangePassword(_userId, NewPassword);
            PasswordInfo = "Пароль изменён.";
            // очищаем поля после успешной смены
            OldPassword = "";
            NewPassword = "";
            RepeatPassword = "";
        }
    }
}
