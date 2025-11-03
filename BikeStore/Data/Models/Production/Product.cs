using System;
using System.Collections.Generic;
using BikeStore.Web.Data.Models.Sales;

namespace BikeStore.Web.Data.Models.Production
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public int BrandId { get; set; }
        public Brand Brand { get; set; }    // removed '?'
        public int CategoryId { get; set; }
        public Category Category { get; set; }  // removed '?'

        public short ModelYear { get; set; }
        public decimal ListPrice { get; set; }

        public ICollection<Stock> Stocks { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }

        public Product()
        {
            Stocks = new List<Stock>();
            OrderItems = new List<OrderItem>();
        }
    }
}
