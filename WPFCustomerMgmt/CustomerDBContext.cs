using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace WPFCustomerMgmt
{
    public class CustomerDBContext: DbContext
    {
        public DbSet<Customer> CustomerData { get; set; }
        public DbSet<Address> AddressData { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connString = App.JsonConfig.GetConnectionString("SQLServer").ToString();
            optionsBuilder.UseSqlServer(connString);
            base.OnConfiguring(optionsBuilder);
        }
    }
}
