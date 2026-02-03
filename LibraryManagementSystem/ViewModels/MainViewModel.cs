using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Views;

namespace LibraryManagementSystem.ViewModels
{
    public class MainViewModel : ViewModelBase, INotifyPropertyChanged
    {
        private object _currentViewModel;
        private readonly LibraryDbContext _dbContext = new LibraryDbContext();
        private DispatcherTimer _inactivityTimer;

        // timing out after 10 minutes of inactivity
        private readonly TimeSpan _timeout = TimeSpan.FromMinutes(10); 
        private Users _currentUser;
        private bool _isOnLoginPage;
        
        public ICommand ShowBookListCommand { get; }
        public ICommand ShowAddBookCommand { get; }
        public ICommand ShowAdminBorrowingCommand { get; }
        public ICommand LogoutCommand { get; }
        public object CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }

        public MainViewModel()
        {
            ShowBookListCommand = new RelayCommand(ShowBookListView);
            ShowAddBookCommand = new RelayCommand<Books>(ShowAddBookView);
            ShowAdminBorrowingCommand = new RelayCommand(ShowAdminBorrowRecordView);
            LogoutCommand = new RelayCommand(ShowLoginView);
            ShowLoginView();
            InitInactivityTimer();
        }

        public void ShowRegisterView()
        {
            CurrentViewModel = new RegistrationViewModel(this, _dbContext);
        }

        public void ShowLoginView()
        {
            CurrentViewModel = new LoginViewModel(this);
        }

        public void ShowAddBookView(Books book = null)
        {
            CurrentViewModel = new AddBookViewModel(this, _dbContext, book);
        }

        public void ShowBookListView()
        {
            IsLoggedIn = true;
            OnPropertyChanged(nameof(IsLoggedIn));
            CurrentViewModel = new BookListViewModel(this, _dbContext);
        }

        public void ShowAddBorrowRecordView()
        {
            CurrentViewModel = new AddBorrowingViewModel(this, _dbContext);
        }

        public void ShowAdminBorrowRecordView()
        {
            CurrentViewModel = new AdminBorrowingViewModel(this, _dbContext);
        }

        private void InitInactivityTimer()
        {
            _inactivityTimer = new DispatcherTimer
            {
                Interval = _timeout
            };
            _inactivityTimer.Tick += OnInactivityTimeout;
        }

        public void StartSession()
        {
            _inactivityTimer.Stop();
            _inactivityTimer.Start();
        }

        public void ResetInactivityTimer()
        {
            if (IsLoggedIn && _inactivityTimer.IsEnabled)
            {
                _inactivityTimer.Stop();
                _inactivityTimer.Start();
            }
        }

        private void OnInactivityTimeout(object sender, EventArgs e)
        {
            _inactivityTimer.Stop();

            MessageBox.Show(
                "Session expired due to inactivity.\nPlease login again.",
                "Session Timeout",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            Logout();
        }

        public void Logout()
        {
            _inactivityTimer.Stop();

            CurrentUser = null;
            IsLoggedIn = false;

            ShowLoginView();
        }

        private bool _isLoggedIn;
        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set
            {
                _isLoggedIn = value;
                OnPropertyChanged(nameof(IsLoggedIn));
            }
        }
        public Users CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        public bool IsOnLoginPage
        {
            get => _isOnLoginPage;
            set
            {
                _isOnLoginPage = value;
                OnPropertyChanged(nameof(IsOnLoginPage));
            }
        }
    }
}
