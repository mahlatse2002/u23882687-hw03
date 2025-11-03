using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Data.Entity;                    // EF6 Include/ToListAsync/FindAsync/SaveChangesAsync
using BikeStore.Web.Data;
using BikeStore.Web.Data.Models.Sales;
using BikeStore.Web.Data.Models.Production;

namespace BikeStore.Web.Controllers
{
    public class OrdersController : Controller
    {
        // In MVC5 we usually new-up the context (or use your own IoC)
        private readonly BikeStoresContext db = new BikeStoresContext();

        // GET: /Orders
        public async Task<ActionResult> Index()
        {
            var data = await db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Store)
                .Include(o => o.Staff)
                .OrderByDescending(o => o.OrderDate)
                .Take(100)
                .ToListAsync();

            return View(data);
        }

        // GET: /Orders/Create
        public async Task<ActionResult> Create()
        {
            await LoadLookupsAsync();
            return View(new Order { OrderDate = DateTime.UtcNow });
        }

        // POST: /Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Order model, int[] productId, int[] quantity)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(model);
            }

            db.Orders.Add(model);

            if (productId != null && quantity != null)
            {
                for (int i = 0; i < productId.Length && i < quantity.Length; i++)
                {
                    var prod = await db.Products.FindAsync(productId[i]);
                    if (prod == null) continue;

                    var item = new OrderItem
                    {
                        Order = model,
                        ItemId = i + 1,
                        ProductId = prod.ProductId,
                        Quantity = quantity[i],
                        ListPrice = prod.ListPrice,
                        Discount = 0m
                    };
                    db.OrderItems.Add(item);
                }
            }

            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Orders/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var order = await db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Store)
                .Include(o => o.Staff)
                .Include(o => o.Items.Select(i => i.Product))
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return HttpNotFound();
            return View(order);
        }

        private async Task LoadLookupsAsync()
        {
            ViewBag.Customers = await db.Customers.OrderBy(c => c.LastName).ToListAsync();
            ViewBag.Stores = await db.Stores.OrderBy(s => s.StoreName).ToListAsync();
            ViewBag.Staffs = await db.Staffs.OrderBy(s => s.LastName).ToListAsync();
            ViewBag.Products = await db.Products.OrderBy(p => p.ProductName).ToListAsync();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
