using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Views;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.ViewModels
{
    // INotifyPropertyChanged is used to notify the UI when a property value changes
    public class LoginViewModel : ViewModelBase, INotifyPropertyChanged
    {
        private readonly LoginService _loginService = new LoginService();
        private readonly MainViewModel _mainVM;

        private string _username;
        private SecureString _password = new SecureString();
        private string _email;
        private bool _isPasswordVisible;
        private SecureString _passwordSecure;
        private string _passwordPlain;
        private int _lockSecondsRemaining;
        private DispatcherTimer _lockTimer;

        public ICommand LoginCommand { get; }
        public ICommand RegistrationCommand { get; }
        public ICommand TogglePasswordVisibilityCommand { get; }

        private string _statusMessage;
        private bool _loginSuccess;
        private int _loginAttempt = 0;


        // get user information
        public Users LoggedInUser { get; set; }
        public LoginViewModel(MainViewModel mainVM)
        {
            _mainVM = mainVM;
            LoginCommand = new RelayCommand(Login, CanLogin);
            RegistrationCommand = new RelayCommand(OpenRegister);
            TogglePasswordVisibilityCommand = new RelayCommand(() => PasswordVisible = !PasswordVisible);
        }

        // ==============================
        // Main Logic Section
        // ==============================

        private async void Login()
        {
            if (IsLocked)
            {
                StatusMessage = $"Too many attempts. Please wait {LockSecondsRemaining} seconds.";
                return;
            }
            
            bool success = _loginService.Authenticate(Username, Password);

            LoginSuccess = success;
            StatusMessage = success
                ? "Login successful!"
                : "Invalid username or password";
            if (success)
            {
                LoginAttempt = 0;
                LoginSuccess = true;
                StatusMessage = "Login successful!";

                LoggedInUser = _loginService.GetUserByUsername(Username);
                _mainVM.CurrentUser = LoggedInUser;
                _mainVM.StartSession();
                _mainVM.ShowBookListView();
            }
            else
            {
                LoginAttempt++;
                LoginSuccess = false;
                StatusMessage = $"Invalid username or password. Attempt {LoginAttempt} of 3.";

                if (LoginAttempt > 2)
                {
                    //StatusMessage = "Too many failed attempts. Please try again later.";
                    //CommandManager.InvalidateRequerySuggested();

                    //await Task.Delay(TimeSpan.FromMinutes(1));

                    //LoginAttempt = 0;
                    //StatusMessage = "";
                    //CommandManager.InvalidateRequerySuggested();
                    StartLockTimer(60);
                }
            }
        }

        private void StartLockTimer(int seconds)
{
    LockSecondsRemaining = seconds;

    _lockTimer = new DispatcherTimer
    {
        Interval = TimeSpan.FromSeconds(1)
    };

    _lockTimer.Tick += (s, e) =>
    {
        LockSecondsRemaining--;
        StatusMessage = $"Too many attempts. Please wait {LockSecondsRemaining} seconds.";

        if (LockSecondsRemaining <= 0)
        {
            _lockTimer.Stop();
            LoginAttempt = 0;
            StatusMessage = "";
        }
    };

    _lockTimer.Start();
}


        // check can login or not
        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) && Password?.Length > 0 && LoginAttempt < 3;
        }

        private void OpenRegister()
        {
            _mainVM.ShowRegisterView();
        }      

        // ==============================
        // Properties Section
        // =============================

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        public bool LoginSuccess
        {
            get => _loginSuccess;
            set
            {
                _loginSuccess = value;
                OnPropertyChanged(nameof(LoginSuccess));
            }
        }

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public SecureString Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public bool PasswordVisible
        {
            get => _isPasswordVisible;
            set
            {
                _isPasswordVisible = value;
                OnPropertyChanged(nameof(PasswordVisible));
            }
        }

        public string PasswordPlain
        {
            get => _passwordPlain;
            set
            {
                if (_passwordPlain != value)
                {
                    _passwordPlain = value;
                    OnPropertyChanged(nameof(PasswordPlain));

                    if (stringToSecureFlag)
                    {
                        var newSecure = ConvertToSecureString(value);

                        _password = newSecure;
                        _passwordSecure = newSecure;

                        OnPropertyChanged(nameof(Password));
                        OnPropertyChanged(nameof(PasswordSecure));
                    }
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public SecureString PasswordSecure
        {
            get => _passwordSecure;
            set
            {
                if (_passwordSecure != value)
                {
                    _passwordSecure = value;
                    OnPropertyChanged(nameof(PasswordSecure));

                    // Logic: Sync from Secure String (PasswordBox) to Plain Text (TextBox)
                    stringToSecureFlag = false; // Disable recursive update
                    PasswordPlain = ConvertToUnsecureString(value);
                    Password = value; // Sync for login service logic
                    stringToSecureFlag = true;
                }
            }
        }

        private bool stringToSecureFlag = true;

        private SecureString ConvertToSecureString(string str)
        {
            if (string.IsNullOrEmpty(str)) return new SecureString();
            var secure = new SecureString();
            foreach (char c in str) secure.AppendChar(c);
            secure.MakeReadOnly();
            return secure;
        }

        private string ConvertToUnsecureString(SecureString securePassword)
        {
            if (securePassword == null) return string.Empty;
            IntPtr unmanagedString = IntPtr.Zero;
            try
            {
                unmanagedString = System.Runtime.InteropServices.Marshal.SecureStringToGlobalAllocUnicode(securePassword);
                return System.Runtime.InteropServices.Marshal.PtrToStringUni(unmanagedString);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);
            }
        }

        public int LoginAttempt
        {
            get => _loginAttempt;
            set
            {
                _loginAttempt = value;
                OnPropertyChanged(nameof(_loginAttempt));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public int LockSecondsRemaining
        {
            get => _lockSecondsRemaining;
            set
            {
                _lockSecondsRemaining = value;
                OnPropertyChanged(nameof(LockSecondsRemaining));
                CommandManager.InvalidateRequerySuggested();
                OnPropertyChanged(nameof(IsLocked));
            }
        }

        public bool IsLocked => LockSecondsRemaining > 0;

    }
}