using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using prackika_6.Data;
using prackika_6.Models;
using prackika_6.Control;

namespace prackika_6.Views;

public partial class CreateAndChangeUser : Window
{
    public CreateAndChangeUser()
    {
        InitializeComponent();
        ComboRoleAll.ItemsSource = App.DbContext.Roles.ToList();

        if (VariableData.selectedLogin != null)
        {
            DataContext = VariableData.selectedLogin;
        }

        else
        {
            DataContext = new Login()
            {
                User = new User()
            };
        }
    }

    private async void Button_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selectedRole = ComboRoleAll.SelectedItem as Role;

        if (string.IsNullOrEmpty(PasswordText.Text) &&
            string.IsNullOrEmpty(PhoneNumberText.Text) &&
            string.IsNullOrEmpty(LoginText.Text) &&
            string.IsNullOrEmpty(FullNameText.Text) &&
            ComboRoleAll.SelectedItem == null &&
            string.IsNullOrEmpty(DescriptionText.Text))
        {
            return;
        }

        var currentLogin = DataContext as Login;

        if (currentLogin == null) return;

        if (VariableData.selectedUser != null)
        {
            if (currentLogin.User != null)
            {
                currentLogin.User.RoleId = selectedRole.IdRole;
            }

            App.DbContext.Update(currentLogin);
        }
        else
        {
            if (currentLogin.User == null)
            {
                 currentLogin.User = new User();
            }

            currentLogin.User.RoleId = selectedRole.IdRole;

            App.DbContext.Logins.Add(currentLogin);
        }

        App.DbContext.SaveChanges();
        this.Close();
    }
}
