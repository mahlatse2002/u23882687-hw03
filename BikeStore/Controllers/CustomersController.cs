using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Data.Entity;                // EF6 async (ToListAsync, FindAsync, SaveChangesAsync)
using BikeStore.Web.Data;               // Your EF6 DbContext namespace (adjust if different)
using BikeStore.Web.Data.Models.Sales;  // Customer model

namespace BikeStore.Web.Controllers
{
    // ASP.NET MVC 5 version (non-Core)
    public class CustomersController : Controller
    {
        // If you're not using an IoC container in MVC5, create the context here.
        private readonly BikeStoresContext db = new BikeStoresContext();

        // GET: /Customers
        public async Task<ActionResult> Index(string q)
        {
            var query = db.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(c =>
                    (c.FirstName + " " + c.LastName).Contains(q) ||
                    c.Email.Contains(q));
            }

            var list = await query.OrderBy(c => c.LastName).ToListAsync();
            return View(list);
        }

        // GET: /Customers/Create
        public ActionResult Create()
        {
            return View(new Customer());
        }

        // POST: /Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Customer model)
        {
            if (!ModelState.IsValid)
                return View(model);

            db.Customers.Add(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Customers/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var item = await db.Customers.FindAsync(id);
            if (item == null)
                return HttpNotFound();

            return View(item);
        }

        // POST: /Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Customer model)
        {
            if (id != model.CustomerId)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            if (!ModelState.IsValid)
                return View(model);

            db.Entry(model).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Customers/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var item = await db.Customers.FindAsync(id);
            if (item == null)
                return HttpNotFound();

            return View(item);
        }

        // POST: /Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var item = await db.Customers.FindAsync(id);
            if (item != null)
            {
                db.Customers.Remove(item);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
