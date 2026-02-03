using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Markup;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    public class BookListViewModel : ViewModelBase, INotifyPropertyChanged
    {
        private readonly MainViewModel _mainVM;
        private readonly BooksService _bookService;

        private string _searchText;
        private Books _selectedBook;
        private List<Books> _allBooks = new List<Books>();
        public ICommand SearchCommand { get; }
        public ICommand AddBookCommand { get; }
        public ICommand ClearSearchCommand { get; set; }
        public ICommand DeleteBookCommand { get; }
        public ICommand RecoverBookCommand { get; }
        public ICommand EditBookCommand { get; }

        private ObservableCollection<Books> _books;

        public BookListViewModel(MainViewModel mainVM, LibraryDbContext db)
        {
            _mainVM = mainVM;
            _bookService = new BooksService(db);
            SearchCommand = new RelayCommand(Search);
            AddBookCommand = new RelayCommand(AddBook);
            ClearSearchCommand = new RelayCommand(ClearSearch);
            DeleteBookCommand = new RelayCommand<Books>(DeleteBook);
            RecoverBookCommand = new RelayCommand<Books>(RecoverBook);
            EditBookCommand = new RelayCommand<Books>(EditBook);
            LoadBooks();
        }

        // ===========================
        // Main Logic Section
        // ===========================

        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Books = new ObservableCollection<Books>(_allBooks);
                return;
            }

            var filtered = _allBooks.Where(b =>
                (b.BookName != null && b.BookName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (b.AuthorName != null && b.AuthorName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (b.Category != null && b.Category.CategoryName != null &&
                 b.Category.CategoryName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();

            Books = new ObservableCollection<Books>(filtered);
        }

        private void ClearSearch()
        {
            SearchText = string.Empty;
            Books = new ObservableCollection<Books>(_allBooks);
        }

        private void AddBook()
        {
            _mainVM.ShowAddBookView();
        }

        private async void DeleteBook(Books book)
        {
            if (book == null) return;

            var result = System.Windows.MessageBox.Show($"Delete {book.BookName}?", "Confirm", System.Windows.MessageBoxButton.YesNo);
            if (result == System.Windows.MessageBoxResult.Yes)
            {
                await _bookService.UpdateBookStatus(book.Id, "Inactive");
                LoadBooks();
            }
        }

        private async void RecoverBook(Books book)
        {
            if (book == null) return;

            var result = System.Windows.MessageBox.Show($"Are your sure want to receover {book.BookName}?", "Confirm", System.Windows.MessageBoxButton.YesNo);
            if (result == System.Windows.MessageBoxResult.Yes)
            {
                await _bookService.UpdateBookStatus(book.Id, "Active");
                LoadBooks();
            }
        }

        private async void EditBook(Books book)
        {
            if (book == null) return;
            _mainVM.ShowAddBookView(book);
        }

        private async void LoadBooks()
        {
            try
            {
                var list = await _bookService.GetBookListWithCtgName();
                Books = new ObservableCollection<Books>(list);
                _allBooks = list;

                //Debug.WriteLine($"Books count = {list.Count}");
                //Debug.WriteLine(list[0].Category.CategoryName);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load books: {ex.Message}");
            }
        }
        // ===========================
        // Properties Section
        // ===========================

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
        public ObservableCollection<Books> Books
        {
            get => _books;
            set
            {
                _books = value;
                OnPropertyChanged(nameof(Books));
            }
        }

        public Books SelectedBook
        {
            get => _selectedBook;
            set { _selectedBook = value; OnPropertyChanged(nameof(SelectedBook)); }
        }      
    }
}
