using System;
using System.Collections.Generic;

namespace BikeStore.Web.Data.Models.Production
{
    public class Brand
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
