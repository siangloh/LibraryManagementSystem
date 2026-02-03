using System;
using System.Collections.Generic;
using System.Linq;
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
    /// <summary>
    /// Interaction logic for BookListView.xaml
    /// </summary>
    public partial class BookListView : UserControl
    {
        //public BookListView(BookListViewModel vm)
        public BookListView()
        {
            InitializeComponent();
            //DataContext = vm;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
