using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Data.Entity;                       // EF6 Include/Async
using BikeStore.Web.Data;
using BikeStore.Web.Data.Models.Production;

namespace BikeStore.Web.Controllers
{
    public class ProductsController : Controller
    {
        // MVC5: create the context here (or wire up your own IoC)
        private readonly BikeStoresContext db = new BikeStoresContext();

        // GET: /Products
        public async Task<ActionResult> Index(int? brandId, int? categoryId, string q, int page = 1, int pageSize = 10)
        {
            var query = db.Products
                          .Include(p => p.Brand)
                          .Include(p => p.Category)
                          .AsQueryable();

            if (brandId.HasValue)
                query = query.Where(p => p.BrandId == brandId);
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(p => p.ProductName.Contains(q));

            var totalItems = await query.CountAsync();
            var products = await query
                .OrderBy(p => p.ProductName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.Brands = await db.Brands.OrderBy(b => b.BrandName).ToListAsync();
            ViewBag.Categories = await db.Categories.OrderBy(c => c.CategoryName).ToListAsync();

            return View(products);
        }

        // GET: /Products/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var item = await db.Products
                               .Include(p => p.Brand)
                               .Include(p => p.Category)
                               .FirstOrDefaultAsync(p => p.ProductId == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // GET: /Products/Create
        public async Task<ActionResult> Create()
        {
            await LoadLookupsAsync();
            return View(new Product { ModelYear = (short)DateTime.UtcNow.Year });
        }

        // POST: /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Product model)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(model);
            }

            db.Products.Add(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Products/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var item = await db.Products.FindAsync(id);
            if (item == null) return HttpNotFound();

            await LoadLookupsAsync();
            return View(item);
        }

        // POST: /Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Product model)
        {
            if (id != model.ProductId)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(model);
            }

            db.Entry(model).State = EntityState.Modified;     // EF6 replacement for _ctx.Update(model)
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Products/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var item = await db.Products.FindAsync(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: /Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var item = await db.Products.FindAsync(id);
            if (item != null)
            {
                db.Products.Remove(item);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        private async Task LoadLookupsAsync()
        {
            ViewBag.Brands = await db.Brands.OrderBy(x => x.BrandName).ToListAsync();
            ViewBag.Categories = await db.Categories.OrderBy(x => x.CategoryName).ToListAsync();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
