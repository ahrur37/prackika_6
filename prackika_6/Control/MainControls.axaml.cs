using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace prackika_6.Control;

public partial class MainControls : UserControl
{
    public MainControls()
    {
        InitializeComponent();
        //MainControl.Content = new UsersControl();
    }

    private async void Button_Click_Manager(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        //MainControl.Content = new UsersControl();
    }

    private async void Button_Click_Users(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        //MainControl.Content = new UsersControl();
    }
    private async void Button_Click_Items(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        //MainControl.Content = new ItemsControl();
    }

    private async void Button_Click_Basket(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        //MainControl.Content = new BasketControl();
    }
}
