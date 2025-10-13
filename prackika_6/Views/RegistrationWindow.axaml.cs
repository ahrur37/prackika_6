using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
//using prackika_6.Data;
using prackika_6.Models;

namespace prackika_6.Views;

public partial class RegistrationWindow : Window
{
    public RegistrationWindow()
    {
        InitializeComponent();
        // if (VariableData.selectedUser == null)
        // {
        //     DataContext = new User();
        //     return;
        // }
        // DataContext = VariableData.selectedUser;
    }

    private void SaveButton(object? sender, RoutedEventArgs e)
    {
        /*if (string.IsNullOrWhiteSpace(NameLoginText.Text) || string.IsNullOrWhiteSpace(FullNameText.Text) || 
            string.IsNullOrWhiteSpace(PasswordText.Text) || string.IsNullOrWhiteSpace(EmailText.Text) || string.IsNullOrWhiteSpace(AddressText.Text)
            || string.IsNullOrWhiteSpace(PhoneNumText.Text))
        {
            return;
        }

        var thisUser = DataContext as User;

        if (VariableData.selectedUser == null)
        {
            App.DbContext.Users.Add(thisUser);
        }

        App.DbContext.SaveChanges();
        this.Close();*/
    }
}