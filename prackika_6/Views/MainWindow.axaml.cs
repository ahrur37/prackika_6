using System.Net;
using Avalonia.Controls;
using prackika_6.Control;
using prackika_6.Views;

namespace prackika_6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {;
            InitializeComponent();
            NavigationService.Initialize(MainControl);
            NavigationService.NavigateTo<AuthorizationControl>();
        }
    }
}
