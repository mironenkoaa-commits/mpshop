// Передача паролей из PasswordBox в CabinetViewModel
using System.Windows;
using System.Windows.Controls;
using InternetMagazinElektroniki.ViewModel;

namespace InternetMagazinElektroniki.Views
{
    // личный кабинет: вручную передаём пароли из PasswordBox во ViewModel
    public partial class CabinetView : UserControl
    {
        public CabinetView()
        {
            InitializeComponent();
        }

        private void OldPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is CabinetViewModel vm)
                vm.OldPassword = OldPasswordBox.Password;
        }

        private void NewPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is CabinetViewModel vm)
                vm.NewPassword = NewPasswordBox.Password;
        }

        private void RepeatPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is CabinetViewModel vm)
                vm.RepeatPassword = RepeatPasswordBox.Password;
        }
    }
}
