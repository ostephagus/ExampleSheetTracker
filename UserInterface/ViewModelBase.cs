using System.ComponentModel;

namespace UserInterface
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raised when the stored data has been modified and should be saved.
        /// </summary>
        public static event Action? DataChanged;

        public static void NotifyDataChanged() => DataChanged?.Invoke();

        protected void OnPropertyChanged(object? sender, string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}