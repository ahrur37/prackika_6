using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
//using prackika_6.Data;
using prackika_6.Models;

namespace prackika_6.Views;

public partial class CheckProdInformation : Window
{
    public CheckProdInformation()
    {
        InitializeComponent();
        /*DataContext = VariableData.selectedItem;
        
        ComboCategory.ItemsSource = App.DbContext.ProdCategories.ToList();
        
        if (VariableData.selectedItem == null)
        {
            DataContext = new Product();
        }

        if (VariableData.selectedProdCategory != null)
        {
            ComboCategory.SelectedItem = VariableData.selectedItem.IdCategoryNavigation;
        }
        DataContext = VariableData.selectedItem;
        */
        
        UpdateImg();
    }

    private void UpdateImg()
    {
        /*if (ComboCategory.SelectedItem is ProdCategory category)
        {
            var imagePath = category.NameCategory switch
            {
                "Хлебобулочные изделия" => "C:\\Users\\bulat\\source\\repos\\Shop\\Shop\\images\\BreadProd.png",
                "Молочная продукция" => "C:\\Users\\bulat\\source\\repos\\Shop\\Shop\\images\\MilkProd.png",
                "Закуски" => "C:\\Users\\bulat\\source\\repos\\Shop\\Shop\\images\\SnackProd.png",
                "Энергетики" => "C:\\Users\\bulat\\source\\repos\\Shop\\Shop\\images\\EnergyDrinkProd.png",
                "Мясное" => "C:\\Users\\bulat\\source\\repos\\Shop\\Shop\\images\\MeatProd.png",
                "Табачная продукция" => "C:\\Users\\bulat\\source\\repos\\Shop\\Shop\\images\\TabaccoProd.png",
                "Алкогольная продукция" => "C:\\Users\\bulat\\source\\repos\\Shop\\Shop\\images\\AlcoholProd.png"
            };
            
            ProductImage.Source = new Bitmap(imagePath) ;
        }*/
    }
}