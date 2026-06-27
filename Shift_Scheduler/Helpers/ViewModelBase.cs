using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShiftScheduler.Helpers
{
    // Ta klasa jest po to, żeby nasze okienka w aplikacji wiedziały, kiedy zmieniły się dane(takie odświerzanie nie)
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
