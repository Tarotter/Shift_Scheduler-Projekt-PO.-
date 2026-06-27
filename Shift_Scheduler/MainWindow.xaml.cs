using Microsoft.UI.Xaml;
using ShiftScheduler.ViewModels;

namespace Shift_Scheduler
{
    public sealed partial class MainWindow : Window
    {
        // To jest ta właściwość, której szukał XAML!
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            this.InitializeComponent();

            // Tworzymy instancję naszego mózgu aplikacji
            ViewModel = new MainViewModel();
        }
    }
}