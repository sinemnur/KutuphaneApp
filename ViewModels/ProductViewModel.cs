using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using KutuphaneApp.Data.Repository;
using KutuphaneApp.Data.Entity;

namespace KutuphaneApp.ViewModels;

public partial class ProductViewModel : ViewModelBase
{
    private readonly ProductRepository _productRepository;

    public ProductViewModel(ProductRepository productRepository)
    {
        _productRepository = productRepository;
        LoadProducts();
    }

    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private string productName = string.Empty;
    [ObservableProperty]
    private string author = string.Empty;
    [ObservableProperty]
    private int printCount;
    [ObservableProperty]
    private string? translator;
    [ObservableProperty]
    private string publisher = string.Empty;
    [ObservableProperty]
    private DateTime publicationDate = DateTime.Now;
    [ObservableProperty]
    private int categoryId;

    partial void OnSelectedProductChanged(Product? value)
    {
        if (value == null) return;
        ProductName = value.ProductName;
        Author = value.Author;
        PrintCount = value.PrintCount;
        Translator = value.Translator;
        Publisher = value.Publisher;
        PublicationDate = value.PublicationDate;
        CategoryId = value.CategoryId;
    }

    public async Task LoadProducts()
    {
        var products = await _productRepository.GetAll();
        Products = new ObservableCollection<Product>(products);
    }

    [RelayCommand]
    private async Task AddProduct()
    {
        var product = new Product
        {
            ProductName = ProductName,
            Author = Author,
            PrintCount = PrintCount,
            Translator = Translator,
            Publisher = Publisher,
            PublicationDate = PublicationDate,
            CategoryId = CategoryId
        };
        await _productRepository.Create(product);
        Products.Add(product);
        ClearForm();
    }

    [RelayCommand]
    private async Task UpdateProduct()
    {
        if (SelectedProduct == null) return;
        var product = Products.FirstOrDefault(p => p.Id == SelectedProduct.Id);
        if (product != null)
        {
            product.ProductName = ProductName;
            product.Author = Author;
            product.PrintCount = PrintCount;
            product.Translator = Translator;
            product.Publisher = Publisher;
            product.PublicationDate = PublicationDate;
            product.CategoryId = CategoryId;
            await _productRepository.Update(product);
            await LoadProducts();
        }
    }

    [RelayCommand]
    private async Task DeleteProduct()
    {
        if (SelectedProduct == null) return;
        await _productRepository.Delete(SelectedProduct.Id);
        Products.Remove(SelectedProduct);
        ClearForm();
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedProduct = null;
        ProductName = string.Empty;
        Author = string.Empty;
        PrintCount = 0;
        Translator = null;
        Publisher = string.Empty;
        PublicationDate = DateTime.Now;
        CategoryId = 0;
    }
}
