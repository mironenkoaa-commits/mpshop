// Базовый класс ViewModel с уведомлением об изменении свойств
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace InternetMagazinElektroniki.Mvvm
{
    // базовый класс для всех ViewModel: уведомляет интерфейс об изменениях
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // сообщает WPF, что свойство изменилось и его нужно перечитать
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // меняет поле; если значение другое — вызывает уведомление
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }
}
