// Логика окна регистрации: передача паролей и закрытие окна
using System.Windows;
using InternetMagazinElektroniki.ViewModel;

namespace InternetMagazinElektroniki
{
    // окно регистрации нового покупателя
    public partial class Registr : Window
    {
        private readonly RegisterViewModel _vm = new();

        public Registr()
        {
            InitializeComponent();
            DataContext = _vm;
            // если регистрация прошла успешно — окно закроется с результатом true
            _vm.CloseRequested += ok => DialogResult = ok;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _vm.Password = PasswordBox.Password;

        private void ConfirmBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _vm.ConfirmPassword = ConfirmBox.Password;
    }
}
