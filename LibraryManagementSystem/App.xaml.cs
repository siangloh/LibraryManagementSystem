using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            EventManager.RegisterClassHandler(
                typeof(Window),
                UIElement.PreviewMouseDownEvent,
                new RoutedEventHandler(OnUserActivity));

            EventManager.RegisterClassHandler(
                typeof(Window),
                UIElement.PreviewKeyDownEvent,
                new RoutedEventHandler(OnUserActivity));
        }

        private void OnUserActivity(object sender, RoutedEventArgs e)
        {
            if (Current.MainWindow?.DataContext is MainViewModel vm)
            {
                vm.ResetInactivityTimer();
            }
        }
    }
}
