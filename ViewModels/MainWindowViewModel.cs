using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneApp.Data;
using KutuphaneApp.Data.Repository;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentViewModel;

    public ProductViewModel ProductVM { get; }
    public UserViewModel UserVM { get; }
    public CategoryViewModel CategoryVM { get; }
    public StockViewModel StockVM { get; }
    public BorrowRecordViewModel BorrowRecordVM { get; }

    public MainWindowViewModel()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=kutuphane.db")
            .Options;
        var db = new AppDbContext(options);

        ProductVM = new ProductViewModel(new ProductRepository(db));
        UserVM = new UserViewModel(new UserRepository(db));
        CategoryVM = new CategoryViewModel(new CategoryRepository(db));
        StockVM = new StockViewModel(new StockRepository(db));
        BorrowRecordVM = new BorrowRecordViewModel(new BorrowRecordRepository(db));

        _currentViewModel = ProductVM;
    }

    [RelayCommand]
    private void NavigateToProducts() => CurrentViewModel = ProductVM;

    [RelayCommand]
    private void NavigateToUsers() => CurrentViewModel = UserVM;

    [RelayCommand]
    private void NavigateToCategories() => CurrentViewModel = CategoryVM;

    [RelayCommand]
    private void NavigateToStocks() => CurrentViewModel = StockVM;

    [RelayCommand]
    private void NavigateToBorrowRecords() => CurrentViewModel = BorrowRecordVM;
}
