using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using prackika_6.Data;

namespace prackika_6
{
    public partial class App : Application
    {
        public static AppDbContext DbContext { get;private set; } = new AppDbContext();

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
            DbContext.Products.ToList();
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}