using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using KutuphaneApp.Data.Repository;
using KutuphaneApp.Data.Entity;

namespace KutuphaneApp.ViewModels;

public partial class StockViewModel : ViewModelBase
{
    private readonly StockRepository _stockRepository;

    public StockViewModel(StockRepository stockRepository)
    {
        _stockRepository = stockRepository;
        LoadStocks();
    }

    [ObservableProperty]
    private ObservableCollection<Stock> _stocks = new();

    [ObservableProperty]
    private Stock? _selectedStock;

    [ObservableProperty]
    private int quantity;
    [ObservableProperty]
    private int productId;

    partial void OnSelectedStockChanged(Stock? value)
    {
        if (value == null) return;
        Quantity = value.Quantity;
        ProductId = value.ProductId;
    }

    public async Task LoadStocks()
    {
        var stocks = await _stockRepository.GetAll();
        Stocks = new ObservableCollection<Stock>(stocks);
    }

    [RelayCommand]
    private async Task AddStock()
    {
        var stock = new Stock { Quantity = Quantity, ProductId = ProductId };
        await _stockRepository.Create(stock);
        Stocks.Add(stock);
        ClearForm();
    }

    [RelayCommand]
    private async Task UpdateStock()
    {
        if (SelectedStock == null) return;
        var stock = Stocks.FirstOrDefault(s => s.Id == SelectedStock.Id);
        if (stock != null)
        {
            stock.Quantity = Quantity;
            stock.ProductId = ProductId;
            await _stockRepository.Update(stock);
            await LoadStocks();
        }
    }

    [RelayCommand]
    private async Task DeleteStock()
    {
        if (SelectedStock == null) return;
        await _stockRepository.Delete(SelectedStock.Id);
        Stocks.Remove(SelectedStock);
        ClearForm();
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedStock = null;
        Quantity = 0;
        ProductId = 0;
    }
}
