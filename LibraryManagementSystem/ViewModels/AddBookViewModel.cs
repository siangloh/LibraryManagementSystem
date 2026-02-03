using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Options;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace LibraryManagementSystem.ViewModels
{
    public class AddBookViewModel : ViewModelBase, INotifyDataErrorInfo, INotifyPropertyChanged
    {
        // ==========================================
        // Variables Section
        // ==========================================
        private readonly BooksService _bookService;
        private readonly MainViewModel _mainVM;
        private readonly CategoryService _categoryService;

        private string _bookName;
        private string _authorName;
        private decimal? _price;
        private Guid _categoryId;
        private int? _stockQuantity;
        private string _priceText;

        private string _statusMessage;
        private bool _createSuccess;

        private Categories _selectedCategory;
        private ObservableCollection<Categories> _categories;

        public ICommand CancelCommand { get; }
        public ICommand AddBookCommand { get; }

        private readonly Books _editingBook;
        public bool IsEditMode => _editingBook != null;
        public string PageTitle => IsEditMode ? "Edit Book" : "Add New Book";
        public string ButtonText => IsEditMode ? "Update Details" : "Add Book";

        public AddBookViewModel(MainViewModel mainVM, LibraryDbContext context)
    : this(mainVM, context, null) { }
        public AddBookViewModel(MainViewModel mainVM, LibraryDbContext context, Books bookToEdit = null)
        {
            _mainVM = mainVM;
            _bookService = new BooksService(context);
            _categoryService = new CategoryService(context);

            _editingBook = bookToEdit;

            if (IsEditMode)
            {
                BookName = _editingBook.BookName;
                AuthorName = _editingBook.AuthorName;
                PriceText = _editingBook.Price.ToString();
                StockQuantity = _editingBook.StockQty;
                CategoryId = _editingBook.CategoryId;
            }

            CancelCommand = new RelayCommand(_mainVM.ShowBookListView);
            AddBookCommand = new RelayCommand(SaveBook, CanAddBook);
            LoadCategories();
        }

        private async void LoadCategories()
        {
            var list = await _categoryService.GetAllCategories();
            Categories = new ObservableCollection<Categories>(list);
            if (IsEditMode && CategoryId != Guid.Empty)
            {
                SelectedCategory = Categories.FirstOrDefault(c => c.Id == CategoryId);
            }
        }

        private bool CanAddBook()
        {
            return !HasErrors && !string.IsNullOrWhiteSpace(BookName) &&
                   !string.IsNullOrWhiteSpace(AuthorName) &&
                   !string.IsNullOrWhiteSpace(PriceText) &&
                   StockQuantity.HasValue &&
                   CategoryId != Guid.Empty;
        }

        private async void SaveBook()
        {
            validateAll();
            if (HasErrors) return;
            bool convert = decimal.TryParse(PriceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price);
            if (!convert) return;

            if (IsEditMode)
            {
                _editingBook.BookName = BookName;
                _editingBook.AuthorName = AuthorName;
                _editingBook.Price = price;
                _editingBook.CategoryId = CategoryId;
                _editingBook.StockQty = (int)StockQuantity;

                await _bookService.UpdateBook(_editingBook);
                StatusMessage = "Update Successful!";
            }
            else
            {
                Books newBook = new Books
                {
                    BookName = BookName,
                    AuthorName = AuthorName,
                    Price = price,
                    CategoryId = CategoryId,
                    StockQty = (int)StockQuantity,
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };

                bool success = _bookService.AddBook(newBook);
                if (!success)
                {
                    StatusMessage = "Network problems. Please try again.";
                    return;
                }
                StatusMessage = "Create Successful!";
            }
            CreateSuccess = true;
            _mainVM.ShowBookListView();

        }

        //=========================================
        // Property Section
        //=========================================
        public string BookName
        {
            get => _bookName;
            set
            {
                _bookName = value;
                OnPropertyChanged(nameof(BookName));
                CommandManager.InvalidateRequerySuggested();
                ValidateBookName();
            }
        }

        public string AuthorName
        {
            get => _authorName;
            set
            {
                _authorName = value;
                OnPropertyChanged(nameof(AuthorName));
                CommandManager.InvalidateRequerySuggested();
                ValidateAuthorName();
            }
        }

        //public decimal? Price
        //{
        //    get => _price;
        //    set
        //    {
        //        _price = value;
        //        OnPropertyChanged(nameof(Price));
        //        CommandManager.InvalidateRequerySuggested();
        //        ValidatePriceText();
        //    }
        //}

        public int? StockQuantity
        {
            get => _stockQuantity;
            set
            {
                _stockQuantity = value;
                OnPropertyChanged(nameof(StockQuantity));
                CommandManager.InvalidateRequerySuggested();
                ValidateStockQuantity();
            }
        }

        public Guid CategoryId
        {
            get => _categoryId;
            set
            {
                _categoryId = value;
                OnPropertyChanged(nameof(CategoryId));
                CommandManager.InvalidateRequerySuggested();
                ValidateCategory();
            }
        }

        public Categories SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));

                if (_selectedCategory != null)
                {
                    CategoryId = _selectedCategory.Id;
                }
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public bool CreateSuccess
        {
            get => _createSuccess;
            set
            {
                _createSuccess = value;
                OnPropertyChanged(nameof(CreateSuccess));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        public ObservableCollection<Categories> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }

        public string PriceText
        {
            get => _priceText;
            set
            {
                _priceText = value;
                OnPropertyChanged(nameof(PriceText));
                CommandManager.InvalidateRequerySuggested();
                ValidatePriceText();
            }
        }
        //=========================================
        // Validation Section
        // =========================================
        public void ValidateBookName()
        {
            ClearErrors(nameof(BookName));
            if (string.IsNullOrWhiteSpace(BookName))
            {
                AddError(nameof(BookName), "Book name is required.");
            }
            else if (BookName.Length < 3)
            {
                AddError(nameof(BookName), "Book name must be at least 3 characters long.");
            }
        }

        public void ValidateAuthorName()
        {
            ClearErrors(nameof(AuthorName));
            if (string.IsNullOrWhiteSpace(AuthorName))
            {
                AddError(nameof(AuthorName), "Author name is required.");
            }
            else if (AuthorName.Length < 3)
            {
                AddError(nameof(AuthorName), "Author name must be at least 3 characters long.");
            }
        }

        //public void ValidatePrice()
        //{
        //    ClearErrors(nameof(Price));
        //    if (!Price.HasValue)
        //    {
        //        AddError(nameof(Price), "Price is required.");
        //    }
        //    else if (Price <= 0)
        //    {
        //        AddError(nameof(Price), "Price must be greater than zero.");
        //    }
        //}

        public void ValidateStockQuantity()
        {
            ClearErrors(nameof(StockQuantity));
            if (!StockQuantity.HasValue)
            {
                AddError(nameof(StockQuantity), "Stock quantity is required.");
            }
            else if (StockQuantity < 0)
            {
                AddError(nameof(StockQuantity), "Stock quantity cannot be negative.");
            }
        }

        public void ValidateCategory()
        {
            ClearErrors(nameof(CategoryId));
            if (CategoryId == Guid.Empty)
            {
                AddError(nameof(CategoryId), "Category is required.");
            }
            else if (!_categoryService.IsCategoryExists(CategoryId))
            {
                AddError(nameof(CategoryId), "Selected category is invalid.");
            }
        }

        public void validateAll()
        {
            ValidateBookName();
            ValidateAuthorName();
            ValidatePriceText();
            ValidateStockQuantity();
            ValidateCategory();
        }

        private void ValidatePriceText()
        {
            ClearErrors(nameof(PriceText));
            if (string.IsNullOrWhiteSpace(PriceText))
            {
                AddError(nameof(PriceText), "Price is required.");
                return;
            }
            if (!decimal.TryParse(PriceText, out decimal result) || result <= 0)
            {
                AddError(nameof(PriceText), "Price must be a valid number greater than zero.");
            }
        }
    }
}
