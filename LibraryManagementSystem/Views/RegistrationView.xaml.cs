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
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem.Views
{
    public partial class RegistrationView : UserControl
    {
        public RegistrationView()
        {
            InitializeComponent();
            this.DataContextChanged += RegistrationView_DataContextChanged;
        }

        private void RegistrationView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is RegistrationViewModel vm)
            {
                vm.PropertyChanged += (s, args) =>
                {
                    if (args.PropertyName == nameof(RegistrationViewModel.PasswordVisible) && !vm.PasswordVisible)
                    {
                        if (password.Password != vm.PasswordPlain)
                        {
                            password.Password = vm.PasswordPlain;
                        }
                    }

                    if (args.PropertyName == nameof(RegistrationViewModel.ConPasswordVisible) && !vm.ConPasswordVisible)
                    {
                        if (confirm_password.Password != vm.ConPasswordPlain)
                        {
                            confirm_password.Password = vm.ConPasswordPlain;
                        }
                    }
                };
            }
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegistrationViewModel vm)
            {
                var pb = (PasswordBox)sender;
                if (vm.PasswordPlain != pb.Password)
                {
                    vm.Password = pb.SecurePassword.Copy();
                }
            }
        }

        private void PasswordBox_ConPasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegistrationViewModel vm)
            {
                var pb = (PasswordBox)sender;
                if (vm.ConPasswordPlain != pb.Password)
                {
                    vm.ConPassword = pb.SecurePassword.Copy();
                }
            }
        }
    }
}
