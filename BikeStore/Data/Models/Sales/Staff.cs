using System;
using System.Collections.Generic;

namespace BikeStore.Web.Data.Models.Sales
{
    public class Staff
    {
        public int StaffId { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Optional fields (C# 7.3 allows null by default for reference types)
        public string Phone { get; set; }

        public byte Active { get; set; } = 1;

        public int StoreId { get; set; }
        public Store Store { get; set; }

        public int? ManagerId { get; set; }   // nullable value type (OK in C# 7.3)
        public Staff Manager { get; set; }

        public ICollection<Staff> Subordinates { get; set; }
        public ICollection<Order> Orders { get; set; }

        public Staff()
        {
            Subordinates = new List<Staff>();
            Orders = new List<Order>();
        }
    }
}
