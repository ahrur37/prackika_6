using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
//using prackika_6.Data;
using prackika_6.Models;
using prackika_6.Views;

namespace prackika_6.Control;

public partial class ProductList : UserControl
{
   // private List<Product> allProducts = new List<Product>();
    public ProductList()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        // allProducts = App.DbContext.Products
        //     .Include(p => p.IdCategoryNavigation)
        //     .ToList();
        //
        // ComboCategory.ItemsSource = App.DbContext.ProdCategories.ToList();
        // DataGridItems.ItemsSource = allProducts;
    }

    private async void DataGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        /*if (VariableData.authUser.IdRole == 1 || VariableData.authUser.IdRole == 2)
        {

            var selectedProduct = DataGridItems.SelectedItem as Product;
            if (selectedProduct == null) return;

            VariableData.selectedItem = selectedProduct;
            VariableData.selectedProdCategory = selectedProduct.IdCategoryNavigation;

            var parent = this.VisualRoot as Window;
            var changeProduct = new CreateAndChangeProduct();
            await changeProduct.ShowDialog(parent);

            DataGridItems.ItemsSource = App.DbContext.Products.ToList();

        }
        else
        {
            var selectedProduct = DataGridItems.SelectedItem as Product;
            if (selectedProduct == null) return;

            VariableData.selectedItem = selectedProduct;
            VariableData.selectedProdCategory = selectedProduct.IdCategoryNavigation;

            var parent = this.VisualRoot as Window;
            var viewProd = new CheckProdInformation();
            await viewProd.ShowDialog(parent);

            DataGridItems.ItemsSource = App.DbContext.Products.ToList();
        }*/
    }

    private void BasketAdd_Click(object? sender, RoutedEventArgs e)
    {
        /*if (sender is Button button && button.DataContext is Product product)
        {
            var existingBasketItem = App.DbContext.Baskets
                .FirstOrDefault(b => b.IdProduct == product.IdProduct && 
                                     b.IdUser == VariableData.authUser.IdUser && b.IsOrder == false);
        
            if (existingBasketItem != null)
            {
                existingBasketItem.ProdCount += 1;
                existingBasketItem.ResultPrice = product.Price * existingBasketItem.ProdCount;
            }
            else
            {
                var basketItem = new Basket()
                {
                    IdProduct = product.IdProduct,
                    ProdCount = 1,
                    IdUser = VariableData.authUser.IdUser,
                    ResultPrice = product.Price 
                };
                App.DbContext.Baskets.Add(basketItem);
            }
        
            App.DbContext.SaveChanges();
        }*/
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        /*if (VariableData.authUser.IdRole == 1 || VariableData.authUser.IdRole == 2)
        {
            var button = sender as Button;
            var selectedProduct = button?.DataContext as Product;

            if (selectedProduct == null) return;

            VariableData.selectedItem = selectedProduct;

            App.DbContext.Products.Remove(selectedProduct);
            App.DbContext.SaveChanges();

            DataGridItems.ItemsSource = App.DbContext.Products.ToList();
        }
        else
        {
            return;
        }*/
    }

    private async void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        // if (VariableData.authUser.IdRole == 3)
        // {
        //     IsVisible = false;
        // }
        //
        // VariableData.selectedItem = null;
        //
        // var parent = this.VisualRoot as Window;
        // var changeProduct = new CreateAndChangeProduct();
        // await changeProduct.ShowDialog(parent);
        
        LoadData();
    }

    private void ComboCategory_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyAllFilter();
    }

    private void ApplyFilter()
    {
        // if (ComboCategory.SelectedItem is ProdCategory selectedCategory)
        // {
        //     var filtered = allProducts
        //         .Where(p => p.IdCategoryNavigation?.IdCategory == selectedCategory.IdCategory) // Фильтр по ID надежнее
        //         .ToList();
        //     DataGridItems.ItemsSource = filtered;
        // }
        // else
        // {
        //     DataGridItems.ItemsSource = allProducts;
        // }
    }
    
    /*private IEnumerable<Product> ApplyPriceFilter(IEnumerable<Product> products)
    {
        string minPriceText = MinPriceText.Text;
        string maxPriceText = MaxPriceText.Text;

        var filteredProducts = products.AsEnumerable();

        // Фильтр по минимальной цене
        if (!string.IsNullOrEmpty(minPriceText) && double.TryParse(minPriceText, out double minPrice))
        {
            filteredProducts = filteredProducts.Where(p => p.Price >= (decimal)minPrice);
        }

        // Фильтр по максимальной цене
        if (!string.IsNullOrEmpty(maxPriceText) && double.TryParse(maxPriceText, out double maxPrice))
        {
            filteredProducts = filteredProducts.Where(p => p.Price <= (decimal)maxPrice);
        }

        return filteredProducts;
        DataGridItems.ItemsSource = filteredProducts;
    }*/
    
    private void ApplyAllFilter()
    {
        /*var filteredProducts = allProducts.AsEnumerable();
    
        if (ComboCategory.SelectedItem is ProdCategory selectedCategory)
        {
            filteredProducts = filteredProducts
                .Where(p => p.IdCategoryNavigation != null &&
                            p.IdCategoryNavigation.IdCategory == selectedCategory.IdCategory);
        }

        filteredProducts = ApplyPriceFilter(filteredProducts);

        DataGridItems.ItemsSource = filteredProducts;*/
    }

    private void MinPrice_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        ApplyAllFilter();

    }

    private void MaxPrice_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        ApplyAllFilter();

    }

    private void ResetButton_Click(object? sender, RoutedEventArgs e)
    {
        // DataGridItems.ItemsSource = allProducts;
        // ComboCategory.SelectedItem = null;
        // MinPriceText.Text = string.Empty;
        // MaxPriceText.Text = string.Empty;
    }
    
}