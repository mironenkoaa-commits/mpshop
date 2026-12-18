// Команда для привязки кнопок к методам ViewModel
using System.Windows.Input;

namespace InternetMagazinElektroniki.Mvvm
{
    // команда, которая связывает кнопку в XAML с методом во ViewModel
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // можно ли выполнить команду (если проверка не задана — всегда можно)
        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        // само действие при нажатии на кнопку
        public void Execute(object? parameter) => _execute(parameter);

        // WPF сам перепроверяет доступность команд при изменениях в интерфейсе
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
