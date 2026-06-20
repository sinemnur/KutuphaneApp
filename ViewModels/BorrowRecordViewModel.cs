using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using KutuphaneApp.Data.Repository;
using KutuphaneApp.Data.Entity;

namespace KutuphaneApp.ViewModels;

public partial class BorrowRecordViewModel : ViewModelBase
{
    private readonly BorrowRecordRepository _borrowRecordRepository;

    public BorrowRecordViewModel(BorrowRecordRepository borrowRecordRepository)
    {
        _borrowRecordRepository = borrowRecordRepository;
        LoadBorrowRecords();
    }

    [ObservableProperty]
    private ObservableCollection<BorrowRecord> _borrowRecords = new();

    [ObservableProperty]
    private BorrowRecord? _selectedBorrowRecord;

    [ObservableProperty] private int userId;
    [ObservableProperty] private int productId;
    [ObservableProperty] private DateTime borrowDate = DateTime.Now;
    [ObservableProperty] private DateTime? returnDate;

    partial void OnSelectedBorrowRecordChanged(BorrowRecord? value)
    {
        if (value == null) return;
        UserId = value.UserId;
        ProductId = value.ProductId;
        BorrowDate = value.BorrowDate;
        ReturnDate = value.ReturnDate;
    }

    public async Task LoadBorrowRecords()
    {
        var borrowRecords = await _borrowRecordRepository.GetAll();
        BorrowRecords = new ObservableCollection<BorrowRecord>(borrowRecords);
    }

    [RelayCommand]
    private async Task AddBorrowRecord()
    {
        var borrowRecord = new BorrowRecord
        {
            UserId = UserId,
            ProductId = ProductId,
            BorrowDate = BorrowDate,
            ReturnDate = ReturnDate
        };
        await _borrowRecordRepository.Create(borrowRecord);
        BorrowRecords.Add(borrowRecord);
        ClearForm();
    }

    [RelayCommand]
    private async Task UpdateBorrowRecord()
    {
        if (SelectedBorrowRecord == null) return;
        var borrowRecord = BorrowRecords.FirstOrDefault(b => b.Id == SelectedBorrowRecord.Id);
        if (borrowRecord != null)
        {
            borrowRecord.UserId = UserId;
            borrowRecord.ProductId = ProductId;
            borrowRecord.BorrowDate = BorrowDate;
            borrowRecord.ReturnDate = ReturnDate;
            await _borrowRecordRepository.Update(borrowRecord);
            await LoadBorrowRecords();
        }
    }

    [RelayCommand]
    private async Task DeleteBorrowRecord()
    {
        if (SelectedBorrowRecord == null) return;
        await _borrowRecordRepository.Delete(SelectedBorrowRecord.Id);
        BorrowRecords.Remove(SelectedBorrowRecord);
        ClearForm();
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedBorrowRecord = null;
        UserId = 0;
        ProductId = 0;
        BorrowDate = DateTime.Now;
        ReturnDate = null;
    }
}
