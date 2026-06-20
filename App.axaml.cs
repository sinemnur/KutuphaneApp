using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using KutuphaneApp.Data;
using KutuphaneApp.Data.Entity;
using KutuphaneApp.ViewModels;
using KutuphaneApp.Views;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneApp;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite("Data Source=kutuphane.db")
                .Options;
            var db = new AppDbContext(options);

            if (!db.Users.Any())
            {
                db.Users.Add(new User { Name = "Sinem Nur Akar", Tc = "11111111111", Password = "123" });
                db.SaveChanges();
            }

            var loginVM = new LoginViewModel(db);
            var loginWindow = new LoginWindow { DataContext = loginVM };

            loginVM.LoginSuccessful += () =>
            {
                var mainWindow = new MainWindow();
                desktop.MainWindow = mainWindow;
                mainWindow.Show();
                loginWindow.Close();
            };

            desktop.MainWindow = loginWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
