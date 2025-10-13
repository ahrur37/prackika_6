using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
//using prackika_6.Data;
using prackika_6.Models;
using System.Linq;

namespace prackika_6;

public partial class MyProfile : UserControl
{
    public MyProfile()
    {
        InitializeComponent();

        // if (VariableData.authUser != null)
        // {
        //     DataContext = VariableData.authUser;
        // }
        // else
        // {
        //     DataContext = new User();
        // }
    }

    private async void Button_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        /*if (string.IsNullOrEmpty(PasswordText.Text) &&
            string.IsNullOrEmpty(PhoneNumberText.Text) &&
            string.IsNullOrEmpty(LoginText.Text) &&
            string.IsNullOrEmpty(FullNameText.Text))
        {
            return;
        }

        var currentLogin = DataContext as User;

        if (currentLogin == null) return;

        if (VariableData.selectedUser != null)
        {
            App.DbContext.Update(currentLogin);
        }

        App.DbContext.SaveChanges();*/
    }
}