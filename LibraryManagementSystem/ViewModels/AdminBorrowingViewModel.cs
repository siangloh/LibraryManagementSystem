using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Helpers;
using System.Diagnostics;
using System.Windows;

namespace LibraryManagementSystem.ViewModels
{
    public class AdminBorrowingViewModel : ViewModelBase, INotifyPropertyChanged
    {
        private readonly MainViewModel _mainVM;
        private readonly BorrowingService _borrowingService;
        private readonly BooksService _bookService;

        private string _searchText;
        private BorrowRecords _selectedBorrowRecord;
        private DateTime _returnedDate;
        private string _status;
        private List<BorrowRecords> _allBorrowRecords = new List<BorrowRecords>();
        private ObservableCollection<BorrowRecords> _borrowRecords;

        public ICommand SearchCommand { get; }
        public ICommand ClearSearchCommand { get; }
        public ICommand AddBorrowRecordCommand { get; }
        public ICommand MarkReturnedCommand { get; }
        public ICommand DeleteBorrowCommand { get; }

        public AdminBorrowingViewModel(MainViewModel mainVM, LibraryDbContext db)
        {
            _mainVM = mainVM;
            _borrowingService = new BorrowingService(db);
            _bookService = new BooksService(db);

            SearchCommand = new RelayCommand(Search);
            ClearSearchCommand = new RelayCommand(() => SearchText = string.Empty);
            AddBorrowRecordCommand = new RelayCommand(AddBorrowRecord);
            MarkReturnedCommand = new RelayCommand<BorrowRecords>(MarkReturned, IsReturned);
            DeleteBorrowCommand = new RelayCommand<BorrowRecords>(DeleteRecord);
            LoadBorrowingRecords();
        }


        // ==============================
        // Properties Section
        // ==============================

        public DateTime ReturnedDate
        {
            get => _returnedDate;
            set
            {
                _returnedDate = value;
                OnPropertyChanged(nameof(ReturnedDate));
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public ObservableCollection<BorrowRecords> BorrowRecords
        {
            get => _borrowRecords;
            set
            {
                _borrowRecords = value;
                OnPropertyChanged(nameof(BorrowRecords));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                Search();
            }
        }

        public BorrowRecords SelectedBorrowRecord
        {
            get => _selectedBorrowRecord;
            set { _selectedBorrowRecord = value; OnPropertyChanged(nameof(SelectedBorrowRecord)); }
        }

        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                BorrowRecords = new ObservableCollection<BorrowRecords>(_allBorrowRecords);
                return;
            }

            var filtered = _allBorrowRecords.Where(b =>
                (b.User != null && b.User.Username != null && b.User.Username.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (b.Book != null && b.Book.BookName != null && b.Book.BookName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();

            BorrowRecords = new ObservableCollection<BorrowRecords>(filtered);
        }

        // ==============================
        // Main Logic Section
        // ==============================

        private void AddBorrowRecord()
        {
            _mainVM.ShowAddBorrowRecordView(); // You can implement a view to manually add records
        }

        private async void MarkReturned(BorrowRecords record)
        {
            if (record == null)
            {
                Debug.WriteLine("MarkReturned called with null record");
                return;
            }

            record.Status = "Returned";
            record.ReturnDate = DateTime.Now;
            await _bookService.AddStock(record.BookId);
            LoadBorrowingRecords();
        }

        public bool IsReturned(BorrowRecords record)
        {
            if (record == null) return false;
            return record.Status != "Returned";
        }

        private async void DeleteRecord(BorrowRecords record)
        {
            var result = System.Windows.MessageBox.Show($"Delete {record.User.Username}?", "Confirm", System.Windows.MessageBoxButton.YesNo);
            if (result == System.Windows.MessageBoxResult.Yes)
            {
                if (record.Status == "Borrowed") 
                    await _bookService.AddStock(record.Book.Id);
                _borrowingService.DeleteRecord(record);
                BorrowRecords.Remove(record);
                LoadBorrowingRecords();
            }
        }

        private async void LoadBorrowingRecords()
        {
            try
            {
                var list = await _borrowingService.GetAllRecords();
                _allBorrowRecords = list;
                BorrowRecords = new ObservableCollection<BorrowRecords>(list);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load borrowing records: {ex.Message}");
            }
        }
    }
}
