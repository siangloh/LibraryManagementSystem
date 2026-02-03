using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
            this.IsVisibleChanged += LoginView_DataContextChanged;
        }
        private void LoginView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                vm.PropertyChanged += (s, args) =>
                {
                    if (args.PropertyName == nameof(LoginViewModel.PasswordVisible) && !vm.PasswordVisible)
                    {
                        if (PasswordBoxSecure.Password != vm.PasswordPlain)
                        {
                            PasswordBoxSecure.Password = vm.PasswordPlain;
                        }
                    }
                };
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                var pb = (PasswordBox)sender;
                if (vm.PasswordPlain != pb.Password)
                {
                    vm.PasswordSecure = pb.SecurePassword.Copy();
                }
            }
        }
    }
}
