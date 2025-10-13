using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
//using prackika_6.Data;
using prackika_6.Models;

namespace prackika_6.Control;

public partial class BasketPage : UserControl
{
    public BasketPage()
    {
        InitializeComponent();
        //DataGridItems.ItemsSource = App.DbContext.Baskets.Where(x => x.IdUser == VariableData.authUser.IdUser && x.IsOrder == false).ToList();
    }

    

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        /*var button = sender as Button;
        var selectedBasket= button?.DataContext as Basket;

        if (selectedBasket != null)
        {
            if (selectedBasket.ProdCount > 1)
            {
                selectedBasket.ProdCount -= 1;
                selectedBasket.ResultPrice = selectedBasket.IdProductNavigation.Price * selectedBasket.ProdCount;
            }
            else
            {
                App.DbContext.Baskets.Remove(selectedBasket);
            }
        }
        
        App.DbContext.SaveChanges();

        DataGridItems.ItemsSource = App.DbContext.Baskets.Where(x => x.IdUser == VariableData.authUser.IdUser && x.IsOrder == false).ToList();*/
    }

    private void Order_Click(object? sender, RoutedEventArgs e)
    {/*
        var userBaskets = App.DbContext.Baskets
            .Where(x => x.IdUser == VariableData.authUser.IdUser && x.IsOrder == false)
            .ToList();

        if (userBaskets != null && userBaskets.Any())
        {
            DateOnly orderDate = DateOnly.FromDateTime(DateTime.Now);
        
            var newOrder = new Order
            {
                IdUser = VariableData.authUser.IdUser,
                OrderDate = orderDate,
                TotalAmount = userBaskets.Sum(x => x.ResultPrice * x.ProdCount),
                Status = "Оформлен"
            };
        
            App.DbContext.Orders.Add(newOrder);
            App.DbContext.SaveChanges(); 
        
            foreach (var basket in userBaskets)
            {
                basket.IsOrder = true;
                basket.IdOrder = newOrder.IdOrder; 
                App.DbContext.Baskets.Update(basket);
            }
        
            App.DbContext.SaveChanges();
            
        }
       

        DataGridItems.ItemsSource = App.DbContext.Baskets
            .Where(x => x.IdUser == VariableData.authUser.IdUser && x.IsOrder == false)
            .ToList();*/
    }
}