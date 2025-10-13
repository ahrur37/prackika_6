using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
//using prackika_6.Data;
using prackika_6.Models;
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
        // var parent = this.VisualRoot as Window;
        // var registration = new CreateAndChangeUser();
        // registration.ShowDialog(parent);
    }

    private async void Button_Entrance(object? sender, RoutedEventArgs e)
    {
        /*string login = loginText.Text;
        string password = passwordText.Text;
        var logPass = App.DbContext.Users.FirstOrDefault(log  => log.Login == login 
                                                                  && log.Password == password);
        
        if (logPass != null)
        {
            VariableData.authUser = logPass;
            await MessageBoxManager.GetMessageBoxStandard("УРА", "Авторизация прошла успешно").ShowAsync();
            NavigationService.NavigateTo<MainControls>();
        }
        else
        {
            await MessageBoxManager.GetMessageBoxStandard("ЭХ", "Неправильно введен логин или пароль").ShowAsync();
        }*/
    }
}
