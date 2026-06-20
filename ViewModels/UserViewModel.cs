using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using KutuphaneApp.Data.Repository;
using KutuphaneApp.Data.Entity;

namespace KutuphaneApp.ViewModels;

public partial class UserViewModel : ViewModelBase
{
    private readonly UserRepository _userRepository;

    public UserViewModel(UserRepository userRepository)
    {
        _userRepository = userRepository;
        LoadUsers();
    }

    [ObservableProperty]
    private ObservableCollection<User> _users = new();

    [ObservableProperty]
    private User? _selectedUser;

    [ObservableProperty]
    private string name = string.Empty;
    [ObservableProperty]
    private string tc = string.Empty;
    [ObservableProperty]
    private string password = string.Empty;

    partial void OnSelectedUserChanged(User? value)
    {
        if (value == null) return;
        Name = value.Name;
        Tc = value.Tc;
        Password = value.Password;
    }

    public async Task LoadUsers()
    {
        var users = await _userRepository.GetAll();
        Users = new ObservableCollection<User>(users);
    }

    [RelayCommand]
    private async Task AddUser()
    {
        var user = new User { Name = Name, Tc = Tc, Password = Password };
        await _userRepository.Create(user);
        Users.Add(user);
        ClearForm();
    }

    [RelayCommand]
    private async Task UpdateUser()
    {
        if (SelectedUser == null) return;
        var user = Users.FirstOrDefault(u => u.Id == SelectedUser.Id);
        if (user != null)
        {
            user.Name = Name;
            user.Tc = Tc;
            user.Password = Password;
            await _userRepository.Update(user);
            await LoadUsers();
        }
    }

    [RelayCommand]
    private async Task DeleteUser()
    {
        if (SelectedUser == null) return;
        await _userRepository.Delete(SelectedUser.Id);
        Users.Remove(SelectedUser);
        ClearForm();
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedUser = null;
        Name = string.Empty;
        Tc = string.Empty;
        Password = string.Empty;
    }
}
