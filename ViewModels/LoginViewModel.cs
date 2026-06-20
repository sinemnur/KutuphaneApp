using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneApp.Data;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneApp.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AppDbContext _db;

    public event Action? LoginSuccessful;

    [ObservableProperty] private string tc = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string errorMessage = string.Empty;

    public LoginViewModel(AppDbContext db)
    {
        _db = db;
    }

    [RelayCommand]
    private async Task Login()
    {
        ErrorMessage = string.Empty;
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Tc == Tc && u.Password == Password);
        if (user != null)
        {
            LoginSuccessful?.Invoke();
        }
        else
        {
            ErrorMessage = "TC kimlik no veya sifre yanlis!";
        }
    }
}
