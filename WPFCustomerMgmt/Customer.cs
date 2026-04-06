using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WPFCustomerMgmt
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }
        public string Fname { get; set; }
        public string LName { get; set; }
        public string CName { get; set; }
        public string Email { get; set; }
        public string PhoneA { get; set; }
        public string? PhoneB { get; set; }
        public string? Fax { get; set; }

        public Address? Address { get; set; }



    }
}
