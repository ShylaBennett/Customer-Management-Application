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
    /// Interaction logic for winCustEdit.xaml
    /// </summary>

    public partial class winCustEdit : Window
    {
        CustomerDBContext _DBContext;
        CustViewModel _CustomerViewModel;
        public winCustEdit()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult= false;
            Close();
        }

        private void btnAddress_Click(object sender, RoutedEventArgs e)
        {
            if (_CustomerViewModel.CurrentCustomer.Address == null)
            {
                _CustomerViewModel.CurrentAddress = new Address();
                _CustomerViewModel.CurrentCustomer.Address = _CustomerViewModel.CurrentAddress;
            }
            else
            {
                _CustomerViewModel.CurrentAddress = _CustomerViewModel.CurrentCustomer.Address;
            }
            
            OpenAddressWindow();
            _CustomerViewModel.SaveData();
        }

        private void OpenAddressWindow()
        {
            winCustAddress winAddress = new winCustAddress();
            winAddress.Owner = this;
            winAddress.DataContext = _CustomerViewModel;

            if (winAddress.ShowDialog() == false)
            {
                _CustomerViewModel.CancelChanges();
            }
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _CustomerViewModel = this.DataContext as CustViewModel;
        }

    }
}
