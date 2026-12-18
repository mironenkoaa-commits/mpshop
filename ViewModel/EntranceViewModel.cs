// ViewModel окна входа: проверка логина и пароля
using System.Windows.Input;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki.ViewModel
{
    // окно входа: логин, пароль и проверка данных
    public class EntranceViewModel : ViewModelBase
    {
        private string _login = "";
        private string _password = "";
        private string _error = "";

        public string Login { get => _login; set => SetProperty(ref _login, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string Error { get => _error; private set => SetProperty(ref _error, value); }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        // события для окна: успешный вход и переход к регистрации
        public event Action<int, string, string>? LoginSucceeded;
        public event Action? RegisterRequested;

        public EntranceViewModel()
        {
            LoginCommand = new RelayCommand(_ => DoLogin());
            RegisterCommand = new RelayCommand(_ => RegisterRequested?.Invoke());
        }

        // проверяет логин и пароль по базе
        private void DoLogin()
        {
            Error = "";
            var login = Login.Trim();

            if (login.Length == 0 || Password.Length == 0)
            {
                Error = "Введите логин и пароль.";
                return;
            }

            if (!Users.CheckPassword(login, Password))
            {
                Error = "Неверный логин или пароль.";
                Password = "";
                return;
            }

            // данные подошли — сообщаем окну, кого пустить в систему
            var fullName = Users.GetFullName(login) ?? login;
            var role = Users.GetRole(login) ?? Roles.Buyer;
            var id = Users.GetId(login) ?? 0;
            LoginSucceeded?.Invoke(id, fullName, role);
        }
    }
}
