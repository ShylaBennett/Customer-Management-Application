using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace WPFCustomerMgmt
{

    public enum EditMode
    {
        Edit,
        Insert
    }
    public class CustViewModel
    {
        CustomerDBContext _dbContext;

        public List<Customer> CustomerData { get; set; }
        public List<Address> AddressData { get; set; }

        public BindingList<Customer> CustomerList { get; set; }
        public BindingList<Address> AddressList { get; set; }

        public Customer CurrentCustomer { get; set; }
        public Address CurrentAddress { get; set; }
        public EditMode Mode;

        public CustViewModel(CustomerDBContext context)
        {
            _dbContext = context;
        }
        public void EditCustomer()
        {
            //loadData();
            //CurrentCustomer = customer;
            Mode = EditMode.Edit;
        }
        public void EditAddress()
        {
            //loadData();
            //CurrentAddress = address;
            Mode = EditMode.Edit;

        }
        public void InsertCustomer()
        {
            //loadData();
            Mode = EditMode.Insert;
            CurrentCustomer = new Customer();
            _dbContext.CustomerData.Add(CurrentCustomer);

        }
        public void InsertAddress()
        {
            Mode = EditMode.Insert;
            CurrentAddress = new Address();
            _dbContext.AddressData.Add(CurrentAddress);
        }

        public void SaveData()
        {
            if (_dbContext.ChangeTracker.HasChanges())
            {
                _dbContext.SaveChanges();
            }
        }

        public void CancelChanges()
        {
            if(Mode == EditMode.Edit)
            {
                _dbContext.Entry(CurrentCustomer).Reload();
                
            } else if (Mode == EditMode.Insert)
            {
                _dbContext.Remove(CurrentCustomer);
                
            }
        }

        public void DeleteCustomer(Customer customer)
        {
            _dbContext.Remove(customer);
        }
    }
}
