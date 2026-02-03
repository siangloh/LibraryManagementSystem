using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystem.ViewModels
{
    public class RegistrationViewModel : ViewModelBase, INotifyDataErrorInfo, INotifyPropertyChanged
    {
        private readonly RegistrationService _registrationServices = new RegistrationService();
        private readonly MainViewModel _mainVM;
        private readonly UsersService _userService;

        private string _username;
        private string _email;
        private SecureString _password = new SecureString();
        private SecureString _conPassword = new SecureString();
        private bool _isPasswordVisible;
        private bool _isConPasswordVisible;
        private string _passwordPlain;
        private string _conPasswordPlain;
        private bool _isSyncing = false;
        public ICommand RegisterCommand { get; }
        public ICommand LoginCommand { get; }
        public ICommand TogglePasswordVisibilityCommand { get; }
        public ICommand ToggleConPasswordVisibilityCommand { get; }

        private string _statusMessage;
        private bool _registerSuccess;

        public string PasswordError => GetErrors(nameof(Password))?.Cast<string>().FirstOrDefault();
        public string ConPasswordError => GetErrors(nameof(ConPassword))?.Cast<string>().FirstOrDefault();

        public RegistrationViewModel(MainViewModel mainVM, LibraryDbContext db)
        {
            _mainVM = mainVM;
            _userService = new UsersService(db);
            RegisterCommand = new RelayCommand(Register, CanRegister);
            LoginCommand = new RelayCommand(OpenLogin);
            TogglePasswordVisibilityCommand = new RelayCommand(() => PasswordVisible = !PasswordVisible);
            ToggleConPasswordVisibilityCommand = new RelayCommand(() => ConPasswordVisible = !ConPasswordVisible);
        }

        // =========================================
        // Main Logic Section
        // ========================================

        private void Register()
        {
            validateAll();
            if (HasErrors) return;
            Users newUser = new Users { Username = Username, Email = Email, Password = HashingHelper.HashPassword(Password) };
            _statusMessage = _registrationServices.RegisterUser(newUser);
            _registerSuccess = _statusMessage == null;
            _statusMessage = _registerSuccess
                ? "Registration successful!"
                : "Registration failed: " + _statusMessage;
        }

        private void OpenLogin()
        {
            _mainVM.ShowLoginView();
        }

        private bool CanRegister()
        {
            return !HasErrors && !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Email) && Password?.Length > 0 && ConPassword?.Length > 0;
        }

        // =========================================
        // Properties Section
        // =========================================
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
                CommandManager.InvalidateRequerySuggested();
                ValidateUsername();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
                CommandManager.InvalidateRequerySuggested();
                ValidateEmail();
            }
        }

        public SecureString Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));

                if (!_isSyncing)
                {
                    _isSyncing = true;
                    PasswordPlain = ConvertToUnsecureString(value);
                    _isSyncing = false;
                }

                CommandManager.InvalidateRequerySuggested();
                ValidatePassword();
            }
        }

        public SecureString ConPassword
        {
            get => _conPassword;
            set
            {
                _conPassword = value;
                OnPropertyChanged(nameof(ConPassword));

                if (!_isSyncing)
                {
                    _isSyncing = true;
                    ConPasswordPlain = ConvertToUnsecureString(value);
                    _isSyncing = false;
                }

                CommandManager.InvalidateRequerySuggested();
                ValidateConfirmPassword();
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

        public bool RegisterSuccess
        {
            get => _registerSuccess;
            set
            {
                _registerSuccess = value;
                OnPropertyChanged(nameof(RegisterSuccess));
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
                    SyncToSecure(nameof(Password), value);
                }
            }
        }

        public string ConPasswordPlain
        {
            get => _conPasswordPlain;
            set
            {
                if (_conPasswordPlain != value)
                {
                    _conPasswordPlain = value;
                    OnPropertyChanged(nameof(ConPasswordPlain));
                    SyncToSecure(nameof(ConPassword), value);
                }
            }
        }

        public bool PasswordVisible
        {
            get => _isPasswordVisible;
            set { _isPasswordVisible = value; OnPropertyChanged(nameof(PasswordVisible)); }
        }

        public bool ConPasswordVisible
        {
            get => _isConPasswordVisible;
            set { _isConPasswordVisible = value; OnPropertyChanged(nameof(ConPasswordVisible)); }
        }

        private void SyncToSecure(string propertyName, string plainValue)
        {
            if (_isSyncing) return;
            _isSyncing = true;

            var secure = ConvertToSecureString(plainValue);
            if (propertyName == nameof(Password)) Password = secure;
            else ConPassword = secure;

            _isSyncing = false;
        }

        private SecureString ConvertToSecureString(string str)
        {
            var secure = new SecureString();
            if (string.IsNullOrEmpty(str)) return secure;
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
                unmanagedString = Marshal.SecureStringToGlobalAllocUnicode(securePassword);
                return Marshal.PtrToStringUni(unmanagedString);
            }
            finally
            {
                Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);
            }
        }

        //=========================================
        // Validation Section
        // =========================================
        private void validateAll()
        {
            ValidateUsername();
            ValidateEmail();
            ValidatePassword();
            ValidateConfirmPassword();
        }

        private void ValidateUsername()
        {
            ClearErrors(nameof(Username));
            if (string.IsNullOrWhiteSpace(Username))
            {
                AddError(nameof(Username), "Username is required.");
            }
            else if (Username.Length < 3)
            {
                AddError(nameof(Username), "Username must be at least 3 characters long.");
            }
            else if (Username.Length > 50)
            {
                AddError(nameof(Username), "Username cannot exceed 50 characters.");
            }
            else if (_userService.IsUsernameTaken(Username))
            {
                AddError(nameof(Username), "Username is already taken.");
            }
        }

        private void ValidateEmail()
        {
            ClearErrors(nameof(Email));
            if (string.IsNullOrWhiteSpace(Email))
            {
                AddError(nameof(Email), "Email is required.");
            }
            else if (!IsValidEmail(Email))
            {
                AddError(nameof(Email), "Invalid email format.");
            }
            else if (_userService.IsEmailTaken(Email))
            {
                AddError(nameof(Email), "Email is already registered.");
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ValidatePassword()
        {
            ClearErrors(nameof(Password));
            if (Password?.Length < 1)
            {
                AddError(nameof(Password), "Password is required.");
            }
            else if (Password.Length < 6)
            {
                AddError(nameof(Password), "Password must be at least 6 characters long.");
            }
            else if (!IsPasswordStrong(Password))
            {
                AddError(nameof(Password), "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");
            }

            OnPropertyChanged(nameof(PasswordError));
        }

        private bool IsPasswordStrong(SecureString password)
        {
            if (password == null) return false;

            IntPtr ptr = IntPtr.Zero;
            try
            {
                ptr = Marshal.SecureStringToGlobalAllocUnicode(password);
                string plain = Marshal.PtrToStringUni(ptr);

                return Regex.IsMatch(plain, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$");
            }
            finally
            {
                if (ptr != IntPtr.Zero)
                    Marshal.ZeroFreeGlobalAllocUnicode(ptr);
            }
        }

        private void ValidateConfirmPassword()
        {
            ClearErrors(nameof(ConPassword));

            string p1 = ConvertToUnsecureString(Password);
            string p2 = ConvertToUnsecureString(ConPassword);

            if (p1 != p2)
            {
                AddError(nameof(ConPassword), "Passwords do not match.");
            }
            OnPropertyChanged(nameof(ConPasswordError));
        }
    }
}
