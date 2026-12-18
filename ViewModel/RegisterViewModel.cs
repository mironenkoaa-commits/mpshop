// ViewModel регистрации: проверка полей и добавление покупателя
using System.Windows.Input;
using Microsoft.Data.Sqlite;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // окно регистрации нового покупателя
    internal class RegisterViewModel : ViewModelBase
    {
        private string _fullName = "";
        private string _phone = "";
        private string _login = "";
        private string _password = "";
        private string _confirmPassword = "";
        private string _error = "";

        public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }
        public string Login { get => _login; set => SetProperty(ref _login, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string ConfirmPassword { get => _confirmPassword; set => SetProperty(ref _confirmPassword, value); }
        public string Error { get => _error; private set => SetProperty(ref _error, value); }

        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }

        // сообщает окну, что его можно закрыть (true — регистрация успешна)
        public event Action<bool>? CloseRequested;

        public RegisterViewModel()
        {
            RegisterCommand = new RelayCommand(_ => Register(), _ => CanRegister());
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(false));
        }

        // кнопка «Зарегистрировать» активна, только когда заполнены обязательные поля
        private bool CanRegister() =>
            FullName.Trim().Length > 0 &&
            Login.Length > 0 &&
            Password.Length > 0 &&
            ConfirmPassword.Length > 0;

        // проверяет поля и добавляет пользователя в базу
        private void Register()
        {
            Error = "";
            var login = Login.Trim();

            if (login.Length < 3)
            {
                Error = "Логин — не короче 3 символов.";
                return;
            }

            if (Password.Length < 4)
            {
                Error = "Пароль — не короче 4 символов.";
                return;
            }

            if (Password != ConfirmPassword)
            {
                Error = "Пароли не совпадают.";
                return;
            }

            if (Users.LoginExists(login))
            {
                Error = "Такой логин уже занят. Придумайте другой.";
                return;
            }

            try
            {
                // новый пользователь всегда получает роль покупателя
                Users.Add(FullName.Trim(), Phone.Trim(), login, Password);
                CloseRequested?.Invoke(true);
            }
            catch (SqliteException ex)
            {
                // код 19 — нарушение уникальности (логин заняли одновременно)
                Error = ex.SqliteErrorCode == 19
                    ? "Такой логин уже занят. Придумайте другой."
                    : "Ошибка базы данных: " + ex.Message;
            }
        }
    }
}
