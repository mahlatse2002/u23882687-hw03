using System;
using BikeStore.Web.Data.Models.Production;

namespace BikeStore.Web.Data.Models.Sales
{
    public class Stock
    {
        public int StoreId { get; set; }
        public Store Store { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int? Quantity { get; set; }  // nullable value type (OK in C# 7.3)
    }
}
