using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using prackika_6.Data;
using prackika_6.Models;

namespace prackika_6.Views;

public partial class CreateAndChangeProduct : Window
{
    public CreateAndChangeProduct()
    {
        InitializeComponent();
        DataContext = VariableData.selectedItem;
        
        ComboCategory.ItemsSource = App.DbContext.ProdCategories.ToList();

        ComboCategory.SelectionChanged += ComboCategory_OnSelectionChanged;
        if (VariableData.selectedItem == null)
        {
            DataContext = new Product();
            return;
        }

        if (VariableData.selectedProdCategory != null)
        {
            ComboCategory.SelectedItem = VariableData.selectedItem.IdCategoryNavigation;
            return;
        }
        DataContext = VariableData.selectedItem;
        
        UpdateImg();
    }

    private void UpdateImg()
    {
        if (ComboCategory.SelectedItem is ProdCategory category)
        {
            var imagePath = category.NameCategory switch
            {
                "Хлебобулочные изделия" => "C:\\Users\\ahrur\\RiderProjects\\prackika_6\\prackika_6\\image\\ipi.jpg",
                "Молочная продукция" => "C:\\Users\\ahrur\\RiderProjects\\prackika_6\\prackika_6\\image\\milk.png",
                "Закуски" => "C:\\Users\\ahrur\\RiderProjects\\prackika_6\\prackika_6\\image\\snacks.jpg",
                "Мясное" => "C:\\Users\\ahrur\\RiderProjects\\prackika_6\\prackika_6\\image\\meat.png",
                "Газировки" => "C:\\Users\\ahrur\\RiderProjects\\prackika_6\\prackika_6\\image\\Soda.png"
            };
            
            ProductImage.Source = new Bitmap(imagePath) ;
        }
    }

    private void ComboCategory_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        UpdateImg();
    }

    private void SaveButton(object? sender, RoutedEventArgs e)
    {
        var selectedCategory = ComboCategory.SelectedItem as ProdCategory;
        
        if(string.IsNullOrEmpty(NameProdText.Text) || string.IsNullOrEmpty(PriceText.Text) || ComboCategory.SelectedItem == null) return;
        
        var prodDataContext = DataContext as Product;
        prodDataContext.IdCategory = selectedCategory.IdCategory;
        
        if (VariableData.selectedItem == null)
        {
            App.DbContext.Products.Add(prodDataContext);
            
        }
        else
        {
            App.DbContext.Update(prodDataContext);
        }
        
        App.DbContext.SaveChanges();
        UpdateImg();
        this.Close();
    }
}