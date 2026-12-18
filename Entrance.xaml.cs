// Логика окна входа: регистрация и переход в главное окно
using System.Windows;
using InternetMagazinElektroniki.ViewModel;

namespace InternetMagazinElektroniki
{
    // окно входа в магазин
    public partial class Entrance : Window
    {
        private readonly EntranceViewModel _vm = new();

        public Entrance()
        {
            InitializeComponent();
            DataContext = _vm;

            // подписываемся на события ViewModel
            _vm.RegisterRequested += OpenRegister;
            _vm.LoginSucceeded += OpenMain;
        }

        // PasswordBox не поддерживает Binding, поэтому передаём пароль вручную
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _vm.Password = PasswordBox.Password;

        // открывает окно регистрации и показывает сообщение после успеха
        private void OpenRegister()
        {
            Hide();

            var register = new Registr
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            var ok = register.ShowDialog();

            Show();
            Activate();

            if (ok == true)
            {
                MessageBox.Show("Учётная запись создана. Теперь можно войти.",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                // очищаем форму входа
                _vm.Login = "";
                _vm.Password = "";
                PasswordBox.Clear();
                LoginBox.Focus();
            }
        }

        // после успешного входа открываем главное окно
        private void OpenMain(int userId, string fullName, string role)
        {
            var main = new MainWindow(userId, fullName, role);
            main.Show();
            Close();
        }
    }
}
