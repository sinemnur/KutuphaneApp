using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using KutuphaneApp.Data.Repository;
using KutuphaneApp.Data.Entity;

namespace KutuphaneApp.ViewModels;

public partial class CategoryViewModel : ViewModelBase
{
    private readonly CategoryRepository _categoryRepository;

    public CategoryViewModel(CategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
        LoadCategories();
    }

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private string categoryName = string.Empty;

    partial void OnSelectedCategoryChanged(Category? value)
    {
        if (value == null) return;
        CategoryName = value.CategoryName;
    }

    public async Task LoadCategories()
    {
        var categories = await _categoryRepository.GetAll();
        Categories = new ObservableCollection<Category>(categories);
    }

    [RelayCommand]
    private async Task AddCategory()
    {
        var category = new Category { CategoryName = CategoryName };
        await _categoryRepository.Create(category);
        Categories.Add(category);
        ClearForm();
    }

    [RelayCommand]
    private async Task UpdateCategory()
    {
        if (SelectedCategory == null) return;
        var category = Categories.FirstOrDefault(c => c.Id == SelectedCategory.Id);
        if (category != null)
        {
            category.CategoryName = CategoryName;
            await _categoryRepository.Update(category);
            await LoadCategories();
        }
    }

    [RelayCommand]
    private async Task DeleteCategory()
    {
        if (SelectedCategory == null) return;
        await _categoryRepository.Delete(SelectedCategory.Id);
        Categories.Remove(SelectedCategory);
        ClearForm();
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedCategory = null;
        CategoryName = string.Empty;
    }
}
