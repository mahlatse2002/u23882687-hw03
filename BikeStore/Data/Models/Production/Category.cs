using System;
using System.Collections.Generic;

namespace BikeStore.Web.Data.Models.Production
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
