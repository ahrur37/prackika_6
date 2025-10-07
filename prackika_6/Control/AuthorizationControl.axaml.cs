using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using prackika_6.Data;
using prackika_6.Views;

namespace prackika_6.Control;

public partial class AuthorizationControl : UserControl
{
    private MainWindow _mainWindow;
    public AuthorizationControl()
    {
        InitializeComponent();
        _mainWindow = (MainWindow)VisualRoot;
    }

    private void Button_Registration(object? sender, RoutedEventArgs e)
    {
        var parent = this.VisualRoot as Window;
        var registration = new CreateAndChangeUser();
        registration.ShowDialog(parent);
    }

    private void Button_Entrance(object? sender, RoutedEventArgs e)
    {
        
    }
}