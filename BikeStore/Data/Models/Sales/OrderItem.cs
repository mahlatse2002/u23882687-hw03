using System;
using System.Collections.Generic;
using BikeStore.Web.Data.Models.Production;

namespace BikeStore.Web.Data.Models.Sales
{
    public class OrderItem
    {
        public int OrderId { get; set; }

        // Remove the C# 8 “nullable reference” syntax (the ‘?’)
        public Order Order { get; set; }

        public int ItemId { get; set; }
        public int ProductId { get; set; }

        public Product Product { get; set; }

        public int Quantity { get; set; }
        public decimal ListPrice { get; set; }
        public decimal Discount { get; set; }
    }
}
