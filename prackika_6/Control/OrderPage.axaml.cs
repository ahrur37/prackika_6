using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
//using prackika_6.Data;
using prackika_6.Models;
using prackika_6.Views;

namespace prackika_6.Control;

public partial class OrderPage : UserControl
{
    public OrderPage()
    {
        InitializeComponent();
       // DataGridItems.ItemsSource = App.DbContext.Orders.Where(x => x.IdUser == VariableData.authUser.IdUser).ToList();
    }

    private async void DataGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        // var selectedOrder = DataGridItems.SelectedItem as Order;
        // if (selectedOrder == null) return;
        //
        // VariableData.selectedOrder = selectedOrder;
        //
        // var parent = this.VisualRoot as Window;
        // var checkUsersOrder = new OrderDetail();
        // await checkUsersOrder.ShowDialog(parent);
        //
        // DataGridItems.ItemsSource = App.DbContext.Orders.Where(x => x.IdUser == VariableData.authUser.IdUser).ToList();
    }
}