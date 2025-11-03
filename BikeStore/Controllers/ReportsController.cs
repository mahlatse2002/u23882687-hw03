using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Data.Entity;                      // EF6 Include/Async
using System.Data.Entity.SqlServer;           // SqlFunctions.DatePart
using BikeStore.Web.Data;
using BikeStore.Web.Data.Models.Production;
using BikeStore.Web.Data.Models.Sales;

namespace BikeStore.Web.Controllers
{
    public class ReportsController : Controller
    {
        // MVC5: manage context lifetime yourself
        private readonly BikeStoresContext db = new BikeStoresContext();

        // --------------------------- Simple Reports ---------------------------

        // GET: /Reports/InventoryByBrand
        public async Task<ActionResult> InventoryByBrand()
        {
            var data = await db.Stocks
                .Include(s => s.Product)
                .Include("Product.Brand") // EF6: ThenInclude replacement
                .GroupBy(s => s.Product.Brand.BrandName)
                .Select(g => new InventoryRow
                {
                    Label = g.Key,
                    Quantity = g.Sum(x => (int)(x.Quantity ?? 0))
                })
                .OrderByDescending(x => x.Quantity)
                .ToListAsync();

            return View(data);
        }

        // GET: /Reports/SalesByCategory
        public async Task<ActionResult> SalesByCategory(int year = 2017)
        {
            var data = await db.OrderItems
                .Include(oi => oi.Product)
                .Include("Product.Category")
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.OrderDate.Year == year)
                .GroupBy(oi => oi.Product.Category.CategoryName)
                .Select(g => new SalesRow
                {
                    Label = g.Key,
                    Revenue = g.Sum(x => x.ListPrice * x.Quantity * (decimal)(1 - x.Discount))
                })
                .OrderByDescending(x => x.Revenue)
                .ToListAsync();

            ViewBag.Year = year;
            return View(data);
        }

        // --------------------------- Dashboard ---------------------------

        [HttpGet]
        public async Task<ActionResult> Dashboard(
            DateTime? from = null,
            DateTime? to = null,
            int? customerId = null,
            string period = "Monthly",
            int top = 10)
        {
            // Range defaults: last 180 days (inclusive)
            var toDate = (to ?? DateTime.UtcNow.Date).AddDays(1).AddTicks(-1);
            var fromDate = (from ?? toDate.AddDays(-179)).Date;

            var filter = new ReportsFilter
            {
                From = fromDate,
                To = toDate,
                CustomerId = customerId,
                Period = period,
                Top = top
            };

            // Base scope for order items in range (+ optional customer filter)
            var oiBase = db.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Include("Product.Brand")
                .Include("Product.Category")
                .Where(oi => oi.Order.OrderDate >= fromDate && oi.Order.OrderDate <= toDate);

            if (customerId.HasValue)
                oiBase = oiBase.Where(oi => oi.Order.CustomerId == customerId.Value);

            // -------- Order History (denormalized rows) --------
            var orderHistory = await db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .Include("Items.Product")
                .Where(o => o.OrderDate >= fromDate && o.OrderDate <= toDate
                         && (!customerId.HasValue || o.CustomerId == customerId.Value))
                .SelectMany(o => o.Items.Select(i => new OrderHistoryRow
                {
                    CustomerId = o.CustomerId,
                    CustomerName = (o.Customer.FirstName + " " + o.Customer.LastName),
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    ProductName = i.Product.ProductName,
                    Quantity = i.Quantity,
                    ListPrice = i.ListPrice,
                    Discount = i.Discount,
                    LineTotal = i.Quantity * i.ListPrice * (decimal)(1 - i.Discount)
                }))
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            // -------- Popular Products (Top N) --------
            var popularProducts = await oiBase
                .GroupBy(i => new
                {
                    i.ProductId,
                    i.Product.ProductName,
                    BrandName = i.Product.Brand.BrandName,
                    CategoryName = i.Product.Category.CategoryName
                })
                .Select(g => new PopularProductRow
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    BrandName = g.Key.BrandName,
                    CategoryName = g.Key.CategoryName,
                    OrdersCount = g.Select(x => x.OrderId).Distinct().Count(),
                    QuantitySold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Quantity * x.ListPrice * (decimal)(1 - x.Discount))
                })
                .OrderByDescending(x => x.OrdersCount)
                .ThenByDescending(x => x.QuantitySold)
                .Take(top)
                .ToListAsync();

            // -------- Sales Frequency (Daily / Weekly / Monthly) --------
            List<SalesFrequencyRow> salesFrequency;

            if (period.Equals("Daily", StringComparison.OrdinalIgnoreCase))
            {
                var daily = await oiBase
                    .GroupBy(i => DbFunctions.TruncateTime(i.Order.OrderDate))
                    .Select(g => new
                    {
                        Day = g.Key, // DateTime?
                        OrdersCount = g.Select(x => x.OrderId).Distinct().Count(),
                        QuantitySold = g.Sum(x => x.Quantity),
                        Revenue = g.Sum(x => x.Quantity * x.ListPrice * (decimal)(1 - x.Discount))
                    })
                    .OrderBy(x => x.Day)
                    .ToListAsync();

                salesFrequency = daily.Select(x => new SalesFrequencyRow
                {
                    Period = (x.Day ?? DateTime.MinValue).ToString("yyyy-MM-dd"),
                    OrdersCount = x.OrdersCount,
                    QuantitySold = x.QuantitySold,
                    Revenue = x.Revenue
                }).ToList();
            }
            else if (period.Equals("Weekly", StringComparison.OrdinalIgnoreCase))
            {
                // Group by ISO week + year to avoid week 1 collisions across years
                var weekly = await oiBase
                    .GroupBy(i => new
                    {
                        Year = i.Order.OrderDate.Year,
                        Week = SqlFunctions.DatePart("iso_week", i.Order.OrderDate)
                    })
                    .Select(g => new
                    {
                        g.Key.Year,
                        WeekBucket = g.Key.Week,
                        OrdersCount = g.Select(x => x.OrderId).Distinct().Count(),
                        QuantitySold = g.Sum(x => x.Quantity),
                        Revenue = g.Sum(x => x.Quantity * x.ListPrice * (decimal)(1 - x.Discount))
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.WeekBucket)
                    .ToListAsync();

                salesFrequency = weekly.Select(x => new SalesFrequencyRow
                {
                    Period = $"{x.Year}-W{(x.WeekBucket ?? 0):D2}",
                    OrdersCount = x.OrdersCount,
                    QuantitySold = x.QuantitySold,
                    Revenue = x.Revenue
                }).ToList();
            }
            else // Monthly
            {
                var monthly = await oiBase
                    .GroupBy(i => new { i.Order.OrderDate.Year, i.Order.OrderDate.Month })
                    .Select(g => new
                    {
                        g.Key.Year,
                        g.Key.Month,
                        OrdersCount = g.Select(x => x.OrderId).Distinct().Count(),
                        QuantitySold = g.Sum(x => x.Quantity),
                        Revenue = g.Sum(x => x.Quantity * x.ListPrice * (decimal)(1 - x.Discount))
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToListAsync();

                salesFrequency = monthly.Select(x => new SalesFrequencyRow
                {
                    Period = $"{x.Year:D4}-{x.Month:D2}",
                    OrdersCount = x.OrdersCount,
                    QuantitySold = x.QuantitySold,
                    Revenue = x.Revenue
                }).ToList();
            }

            // -------- Duration Analysis (Avg days order -> shipped) --------
            var durationSql = await oiBase
                .Where(i => i.Order.ShippedDate != null)
                .GroupBy(i => i.Product.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    Samples = g.Count(),
                    // Average days using DbFunctions.DiffDays (returns int?)
                    AvgDays = g.Average(x => (double?)DbFunctions.DiffDays(x.Order.OrderDate, x.Order.ShippedDate)) // double? for AVG
                })
                .OrderByDescending(x => x.AvgDays)
                .ToListAsync();

            var duration = durationSql.Select(x => new DurationAnalysisRow
            {
                ProductName = x.ProductName,
                Samples = x.Samples,
                AvgDaysToShip = x.AvgDays ?? 0.0
            }).ToList();

            // -------- Customer Performance (Top N) --------
            var customerRank = await oiBase
                .GroupBy(i => new
                {
                    i.Order.CustomerId,
                    Name = (i.Order.Customer.FirstName + " " + i.Order.Customer.LastName)
                })
                .Select(g => new CustomerPerformanceRow
                {
                    CustomerId = g.Key.CustomerId,
                    CustomerName = g.Key.Name,
                    OrdersCount = g.Select(x => x.OrderId).Distinct().Count(),
                    ItemsSold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Quantity * x.ListPrice * (decimal)(1 - x.Discount))
                })
                .OrderByDescending(x => x.ItemsSold)
                .ThenByDescending(x => x.Revenue)
                .Take(top)
                .ToListAsync();

            // -------- Staff Performance (Top N) --------
            var staffRank = await oiBase
                .GroupBy(i => new
                {
                    i.Order.StaffId,
                    Name = (i.Order.Staff.FirstName + " " + i.Order.Staff.LastName)
                })
                .Select(g => new StaffPerformanceRow
                {
                    StaffId = g.Key.StaffId,
                    StaffName = g.Key.Name,
                    OrdersHandled = g.Select(x => x.OrderId).Distinct().Count(),
                    ItemsSold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Quantity * x.ListPrice * (decimal)(1 - x.Discount))
                })
                .OrderByDescending(x => x.ItemsSold)
                .ThenByDescending(x => x.Revenue)
                .Take(top)
                .ToListAsync();

            // Customers dropdown for filter (use SelectListItem for MVC5 convenience)
            var customerItems = await db.Customers
                .OrderBy(c => c.FirstName).ThenBy(c => c.LastName)
                .Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = (c.FirstName + " " + c.LastName)
                })
                .ToListAsync();

            var vm = new ReportsDashboardVm
            {
                Filter = filter,
                OrderHistory = orderHistory,
                PopularProducts = popularProducts,
                SalesFrequency = salesFrequency,
                Duration = duration,
                CustomerRanking = customerRank,
                StaffRanking = staffRank,
                Customers = customerItems
            };

            return View(vm);
        }

        // --------------------------- Types & Cleanup ---------------------------

        public class InventoryRow
        {
            public string Label { get; set; } = "";
            public int Quantity { get; set; }
        }

        public class SalesRow
        {
            public string Label { get; set; } = "";
            public decimal Revenue { get; set; }
        }

        // Dashboard minimal VMs (self-contained)
        public class ReportsFilter
        {
            public DateTime From { get; set; }
            public DateTime To { get; set; }
            public int? CustomerId { get; set; }
            public string Period { get; set; }
            public int Top { get; set; }
        }

        public class OrderHistoryRow
        {
            public int CustomerId { get; set; }
            public string CustomerName { get; set; }
            public int OrderId { get; set; }
            public DateTime OrderDate { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal ListPrice { get; set; }
            public decimal Discount { get; set; }
            public decimal LineTotal { get; set; }
        }

        public class PopularProductRow
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string BrandName { get; set; }
            public string CategoryName { get; set; }
            public int OrdersCount { get; set; }
            public int QuantitySold { get; set; }
            public decimal Revenue { get; set; }
        }

        public class SalesFrequencyRow
        {
            public string Period { get; set; }
            public int OrdersCount { get; set; }
            public int QuantitySold { get; set; }
            public decimal Revenue { get; set; }
        }

        public class DurationAnalysisRow
        {
            public string ProductName { get; set; }
            public int Samples { get; set; }
            public double AvgDaysToShip { get; set; }
        }

        public class CustomerPerformanceRow
        {
            public int CustomerId { get; set; }
            public string CustomerName { get; set; }
            public int OrdersCount { get; set; }
            public int ItemsSold { get; set; }
            public decimal Revenue { get; set; }
        }

        public class StaffPerformanceRow
        {
            public int StaffId { get; set; }
            public string StaffName { get; set; }
            public int OrdersHandled { get; set; }
            public int ItemsSold { get; set; }
            public decimal Revenue { get; set; }
        }

        public class ReportsDashboardVm
        {
            public ReportsFilter Filter { get; set; }
            public List<OrderHistoryRow> OrderHistory { get; set; }
            public List<PopularProductRow> PopularProducts { get; set; }
            public List<SalesFrequencyRow> SalesFrequency { get; set; }
            public List<DurationAnalysisRow> Duration { get; set; }
            public List<CustomerPerformanceRow> CustomerRanking { get; set; }
            public List<StaffPerformanceRow> StaffRanking { get; set; }

            // For the filter dropdown in the view
            public List<SelectListItem> Customers { get; set; }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
