using System;
using System.Collections.Generic;

namespace BikeStore.Web.Data.Models.Sales
{
    public class Store
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;

        // Optional fields: just use string (nullable by default in C# 7.3)
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        public ICollection<Staff> Staffs { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Stock> Stocks { get; set; }

        public Store()
        {
            Staffs = new List<Staff>();
            Orders = new List<Order>();
            Stocks = new List<Stock>();
        }
    }
}
