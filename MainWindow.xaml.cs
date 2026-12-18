// Подключение MainViewModel и возврат к окну входа при выходе
using System.Windows;
using InternetMagazinElektroniki.Data;
using InternetMagazinElektroniki.Mvvm;

namespace InternetMagazinElektroniki
{
    // главное окно: принимает данные вошедшего пользователя
    public partial class MainWindow : Window
    {
        // конструктор без параметров нужен дизайнеру Visual Studio
        public MainWindow() : this(0, "Пользователь", Roles.Buyer) { }

        public MainWindow(int userId, string fullName, string role)
        {
            InitializeComponent();

            var vm = new MainViewModel(userId, fullName, role);
            DataContext = vm;

            // при выходе открываем окно входа заново
            vm.LogoutRequested += () =>
            {
                new Entrance().Show();
                Close();
            };
        }
    }
}
