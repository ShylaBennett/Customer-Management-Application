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
    /// Interaction logic for winCustList.xaml
    /// </summary>
    public partial class winCustList : Window
    {
        CustomerDBContext _DBContext;
        CustViewModel _CustomerViewModel;
        public winCustList()
        {
            InitializeComponent();
            
                _DBContext = new CustomerDBContext();
                _CustomerViewModel = new CustViewModel(_DBContext);
                _DBContext.CustomerData.Load();
                _DBContext.AddressData.Load();
                _CustomerViewModel.CustomerData = _DBContext.CustomerData.ToList();
                _CustomerViewModel.CustomerList = _DBContext.CustomerData.Local.ToBindingList();

            
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.DataContext = _CustomerViewModel;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_CustomerViewModel.CurrentCustomer != null)
            {
                _CustomerViewModel.EditCustomer();
                OpenEditWindow();
                _CustomerViewModel.SaveData();
            } else { MessageBox.Show("Select a Customer to Edit.");
            }
        }

        private void OpenEditWindow()
        {
            winCustEdit winEdit = new winCustEdit();
            winEdit.Owner = this;
            winEdit.DataContext = _CustomerViewModel;
            if (winEdit.ShowDialog() == false)
            {
                _CustomerViewModel.CancelChanges();
                dgCustList.Items.Refresh();
            }
        }

        private void btnInsert_Click(object sender, RoutedEventArgs e)
        {
            _CustomerViewModel.InsertCustomer();
            OpenEditWindow();
            _CustomerViewModel.SaveData();
            dgCustList.Items.Refresh();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_CustomerViewModel.CurrentCustomer != null)
            {
                if (MessageBox.Show("Delete Current Customer", "Delete?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _CustomerViewModel.DeleteCustomer(_CustomerViewModel.CurrentCustomer);
                    _CustomerViewModel.SaveData();
                    dgCustList.Items.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Select a Customer to Delete.");
            }
        }
    }
}
