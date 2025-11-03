using System;
using System.Collections.Generic;
using BikeStore.Web.Data.Models.Production;

namespace BikeStore.Web.Data.Models.Sales
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }      // removed '?'

        public byte OrderStatus { get; set; } = 1;  // 1 = Pending
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? RequiredDate { get; set; }
        public DateTime? ShippedDate { get; set; }

        public int StoreId { get; set; }
        public Store Store { get; set; }            // removed '?'
        public int StaffId { get; set; }
        public Staff Staff { get; set; }            // removed '?'

        public ICollection<OrderItem> Items { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
        }
    }
}
