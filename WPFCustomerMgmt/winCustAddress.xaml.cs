using Microsoft.EntityFrameworkCore;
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

namespace WPFCustomerMgmt
{
    /// <summary>
    /// Interaction logic for winCustAddress.xaml
    /// </summary>
    public partial class winCustAddress : Window
    {
        CustomerDBContext _DBContext;
        CustViewModel _CustomerViewModel;
        public winCustAddress()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _CustomerViewModel = this.DataContext as CustViewModel;
        }
    }
}
