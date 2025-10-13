using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using prackika_6.Models;

namespace prackika_6.Control;

public partial class MainControls : UserControl
{
    public MainControls()
    {
        InitializeComponent();
        MainControl.Content = new MyProfile();

        // if (VariableData.authUser.IdRole == 2)
        // {
        //     ManagerBtn.IsVisible = false;
        // }
        //
        // if (VariableData.authUser.IdRole == 3)
        // {
        //     ManagerBtn.IsVisible = false;
        //     UsersBtn.IsVisible = false;
        //     AllOrderBtn.IsVisible = false;
        // }
    }

    private async void Button_Click_Manager(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new ManagerList();
    }

    private async void Button_Click_Users(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new UserList();
    }
    private async void Button_Click_Items(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new ProductList();
    }

    private async void Button_Click_Basket(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new BasketPage();
    }

    private void Myprofile_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new MyProfile();
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        NavigationService.NavigateTo<AuthorizationControl>();
    }

    private void Button_Click_MyOrder(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new OrderPage();
    }

    private void Button_Click_AllOrder(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new AllOrderspage();
    }
}
