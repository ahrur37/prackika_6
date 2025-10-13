using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
//using prackika_6.Data;
using prackika_6.Models;
using prackika_6.Control;

namespace prackika_6.Views;

public partial class CreateAndChangeUser : Window
{
    public CreateAndChangeUser()
    {
        InitializeComponent();
        // if (VariableData.selectedUser == null)
        // {
        //     DataContext = new User();
        //     return;
        // }
        //
        // DataContext = VariableData.selectedUser;
    }

    private async void SaveButton(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        /*if (string.IsNullOrWhiteSpace(NameLoginText.Text) || string.IsNullOrWhiteSpace(FullNameText.Text) || 
            string.IsNullOrWhiteSpace(PasswordText.Text) || string.IsNullOrWhiteSpace(EmailText.Text) || string.IsNullOrWhiteSpace(AddressText.Text)
            || string.IsNullOrWhiteSpace(PhoneNumText.Text))
        {
            return;
        }

        var thisUser = DataContext as User;
        thisUser.IdRole = 3;

        if (VariableData.selectedUser == null)
        {
            App.DbContext.Users.Add(thisUser);
        }
        else
        {
            App.DbContext.Update(thisUser);
        }

        App.DbContext.SaveChanges();
        this.Close();*/
    }
}
