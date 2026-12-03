using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RentACar.MAUI.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public bool IsBusy { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsNotBusy)); } }
        public bool IsNotBusy => !IsBusy;
    }
}
