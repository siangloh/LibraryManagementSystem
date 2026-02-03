using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace LibraryManagementSystem.ViewModels
{
    public class AddBorrowingViewModel : ViewModelBase, INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly MainViewModel _mainVM;
        private readonly LibraryDbContext _db;
        private readonly BorrowingService _borrowingService;
        private readonly BooksService _booksService;
        private readonly UsersService _usersService;
        public ObservableCollection<Users> Users { get; set; }
        public ObservableCollection<Books> Books { get; set; }
        public ObservableCollection<BorrowRecords> BorrowRecords { get; set; }
        public ICollectionView BooksView { get; private set; }
        private string _bookSearchText;
        private string _userSearchText;
        private DateTime? _borrowDate = DateTime.Now;
        private DateTime? _dueDate = DateTime.Now.AddDays(7);
        public DateTime MinBorrowDate => DateTime.Today;
        private bool _isResetting = false;
        private bool _isLoading;
        public ObservableCollection<Books> SelectedBooksList { get; } = new ObservableCollection<Books>();

        public ICommand AddBookToListCommand { get; }
        public ICommand RemoveBookFromListCommand { get; }
        public ICommand AddBorrowCommand { get; }

        public AddBorrowingViewModel(MainViewModel mainVM, LibraryDbContext db)
        {
            _mainVM = mainVM;
            _db = db;
            _borrowingService = new BorrowingService(db);
            _usersService = new UsersService(db);
            _booksService = new BooksService(db);

            Users = new ObservableCollection<Users>(_usersService.GetAllUsers());
            Books = new ObservableCollection<Books>(_booksService.GetAllBooksWithActive());

            AddBookToListCommand = new RelayCommand(AddBookToList, CanAddToList);
            RemoveBookFromListCommand = new RelayCommand<Books>(RemoveBookFromList);
            AddBorrowCommand = new RelayCommand(AddBorrowRecord, CanAddBR);
        }

        // ===============================
        // Main Logic section
        // ===============================
        private bool CanAddBR()
        {
            return !HasErrors &&
             !string.IsNullOrWhiteSpace(UserSearchText) &&
             SelectedUser != null &&
             SelectedBooksList.Count > 0;
        }

        private async void AddBorrowRecord()
        {
            if (CanAddBR() == false || IsLoading) return;

            IsLoading = true;

            if (SelectedUser == null || SelectedBooksList.Count == 0 || !BorrowDate.HasValue || !DueDate.HasValue)
            {
                MessageBox.Show("Please select a user and at least one book.");
                return;
            }

            try
            {
                await Task.Run(async () =>
                {
                    foreach (var book in SelectedBooksList.ToList())
                    {
                        var record = new BorrowRecords
                        {
                            UserId = SelectedUser.Id,
                            BookId = book.Id,
                            BorrowDate = BorrowDate.Value,
                            DueDate = DueDate.Value
                        };

                        _borrowingService.AddBorrowing(record);
                        await _booksService.DeductStock(book.Id);
                    }
                });

                MessageBox.Show("All records added successfully!");
                _mainVM.ShowAddBorrowRecordView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }



        private bool CanAddToList()
        {
            return !HasErrors && SelectedBook != null && SelectedUser != null;
        }

        private void RemoveBookFromList(Books book)
        {
            if (book != null)
            {
                SelectedBooksList.Remove(book);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // ===============================
        // Properties section
        // ===============================

        public string BookSearchText
        {
            get => _bookSearchText;
            set
            {
                _bookSearchText = value;
                OnPropertyChanged(nameof(BookSearchText));
                IsBookExist(_bookSearchText);
                CommandManager.InvalidateRequerySuggested();
            }
        }
        public string UserSearchText
        {
            get => _userSearchText;
            set
            {
                if (_userSearchText == value) return;
                _userSearchText = value;
                OnPropertyChanged(nameof(UserSearchText));

                IsUserExist(_userSearchText);
                CommandManager.InvalidateRequerySuggested();
            }
        }
        public DateTime? BorrowDate
        {
            get => _borrowDate;
            set
            {
                _borrowDate = value;
                OnPropertyChanged(nameof(BorrowDate));
                ValidateBorrowDate();
                if (_borrowDate.HasValue)
                {
                    DueDate = _borrowDate.Value.AddDays(7);
                }
                ValidateDueDate();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public DateTime? DueDate
        {
            get => _dueDate;
            set
            {
                _dueDate = value;
                OnPropertyChanged(nameof(DueDate));
                ValidateDueDate();
            }
        }

        private Users _selectedUser;
        public Users SelectedUser
        {
            get => _selectedUser;
            set { _selectedUser = value; OnPropertyChanged(nameof(SelectedUser)); }
        }

        private Books _selectedBook;
        public Books SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged(nameof(SelectedBook));

                if (_selectedBook != null)
                {
                    ValidateStock();
                }
                else
                {
                    ClearErrors(nameof(BookSearchText));
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // ===============================
        // Validation section
        // ===============================
        private void ValidateBorrowDate()
        {
            ClearErrors(nameof(BorrowDate));

            if (!BorrowDate.HasValue)
            {
                AddError(nameof(BorrowDate), "Borrow date is required.");
                return;
            }
        }

        private void ValidateDueDate()
        {
            ClearErrors(nameof(DueDate));

            if (!DueDate.HasValue)
            {
                AddError(nameof(DueDate), "Due date is required.");
                return;
            }

            if (BorrowDate.HasValue && DueDate.Value.Date <= BorrowDate.Value.Date)
            {
                AddError(nameof(DueDate), "Due date must be after the borrow date.");
            }
        }

        private void IsUserExist(string txt)
        {
            ClearErrors(nameof(UserSearchText));
            if (string.IsNullOrWhiteSpace(txt))
            {
                AddError(nameof(UserSearchText), "User is required.");
            }
            else
            {
                var user = Users.FirstOrDefault(u => u.Username.Equals(txt, StringComparison.OrdinalIgnoreCase));
                if (!_usersService.IsUsernameTaken(txt))
                {
                    AddError(nameof(UserSearchText), "User name does not exist.");
                }
                else
                {
                    if (_selectedUser != user) SelectedUser = user;
                }
            }
        }

        private void IsBookExist(string txt)
        {
            if (_isResetting) return;

            ClearErrors(nameof(BookSearchText));

            if (string.IsNullOrWhiteSpace(txt))
            {
                AddError(nameof(BookSearchText), "Book is required.");
                return;
            }

            bool exists = _booksService.IsBookNameExist(txt);
            if (!exists)
            {
                AddError(nameof(BookSearchText), "Book name does not exist.");
            }
            else
            {
                if (SelectedBook != null && SelectedBook.BookName.Equals(txt, StringComparison.OrdinalIgnoreCase))
                {
                    ValidateStock();
                }
            }
        }

        private void ValidateStock()
        {
            if (SelectedBook.StockQty < 2)
            {
                AddError(nameof(BookSearchText), $"Insufficient stock. (Current: {SelectedBook.StockQty})");
            }
            if (SelectedBooksList.Any(b => b.Id == SelectedBook.Id))
            {
                AddError(nameof(BookSearchText), "This book is already in your selection list.");
            }
        }

        private async void AddBookToList()
        {
            if (SelectedBook == null) return;

            if (SelectedBooksList.Count >= 3)
            {
                MessageBox.Show("Maximum 3 books allowed.");
                return;
            }

            // check the books already have in the list or not
            if (SelectedBooksList.Any(b => b.Id == SelectedBook.Id))
            {
                MessageBox.Show("Book already in list.");
                return;
            }
            
            if (SelectedUser == null)
            {
                MessageBox.Show("Please select an user first.");
                return;
            }

            bool hasUnreturned = await _borrowingService.HasUnreturnedBooks(SelectedUser.Id);

            if (hasUnreturned)
            {
                MessageBox.Show("User has unreturned books. Cannot borrow more until they are returned.");
                return;
            }


            SelectedBooksList.Add(SelectedBook);
            _isResetting = true;
            SelectedBook = null;
            BookSearchText = string.Empty;
            _isResetting = false;
            ClearErrors(nameof(BookSearchText));
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
