using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
//using prackika_6.Data;
using prackika_6.Models;
using prackika_6.Views;

namespace prackika_6.Control;

public partial class ManagerList : UserControl
{
    public ManagerList()
    {
        InitializeComponent();
       // DataGridUsers.ItemsSource = App.DbContext.Users.Where(x => x.IdRole == 2).ToList();
    }

    private async void DataGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        // var selectedUser = DataGridUsers.SelectedItem as User;
        // if(selectedUser == null)return;
        //
        // VariableData.selectedUser = selectedUser;
        //
        // var parent = this.VisualRoot as Window;
        // var addwinwEmployee = new CreateAndChangeManager();
        // await addwinwEmployee.ShowDialog(parent);
        //
        //
        // DataGridUsers.ItemsSource = App.DbContext.Users.Where(x => x.IdRole == 2).ToList();
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        // var button = sender as Button;
        // var selectedUser = button?.DataContext as User;
        //
        // if (selectedUser == null) return;
        //
        // VariableData.selectedUser = selectedUser;
        //
        // App.DbContext.Users.Remove(selectedUser);
        // App.DbContext.SaveChanges();
        //
        // DataGridUsers.ItemsSource = App.DbContext.Users.Where(x => x.IdRole == 2).ToList();
    }

    private async void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        // VariableData.selectedUser = null;
        //
        // var parent = this.VisualRoot as Window;
        // var addwinwEmployee = new CreateAndChangeManager();
        // await addwinwEmployee.ShowDialog(parent);
        //
        // DataGridUsers.ItemsSource = App.DbContext.Users.Where(x => x.IdRole == 2).ToList();
    }
}