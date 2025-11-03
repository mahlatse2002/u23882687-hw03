using System;
using System.Collections.Generic;

namespace BikeStore.Web.Data.Models.Sales
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // In C# 7.3 (MVC5), reference types are nullable by default—no '?' needed
        public string Phone { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        public ICollection<Order> Orders { get; set; }

        public Customer()
        {
            Orders = new List<Order>();
        }
    }
}
