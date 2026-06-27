using System;
using System.Windows.Input;

namespace ShiftScheduler.Helpers
{
    // kalsa do łączenia gui z kodem

    public class RelayCommand : ICommand
    {
        // Warunki
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        // Mówi że trzeba odświerzyć
        public event EventHandler CanExecuteChanged;

        // Przygotowanie komendy przycisku
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Sprawdza, czy w danym momencie wolno nam kliknąć przycisk.
        // Sprawdza czy wolna klinąć, jeśli nie ma żadnego warunku, to po prostu pozwala kliknąć (zwraca true).
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        // wykonaie zadania
        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        // sprawdzenia, czy przyciski powinny być zablokowane czy odblokowane
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}