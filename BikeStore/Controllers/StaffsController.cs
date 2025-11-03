using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Data.Entity;                  // EF6 Include/Async
using BikeStore.Web.Data;
using BikeStore.Web.Data.Models.Sales;

namespace BikeStore.Web.Controllers
{
    public class StaffsController : Controller
    {
        private readonly BikeStoresContext db = new BikeStoresContext();

        // GET: /Staffs
        public async Task<ActionResult> Index()
        {
            var data = await db.Staffs
                .Include(s => s.Store)
                .ToListAsync();
            return View(data);
        }

        // GET: /Staffs/Create
        public async Task<ActionResult> Create()
        {
            ViewBag.Stores = await db.Stores.OrderBy(s => s.StoreName).ToListAsync();
            return View(new Staff());
        }

        // POST: /Staffs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Staff model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Stores = await db.Stores.OrderBy(s => s.StoreName).ToListAsync();
                return View(model);
            }

            db.Staffs.Add(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Staffs/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var item = await db.Staffs.FindAsync(id);
            if (item == null) return HttpNotFound();

            ViewBag.Stores = await db.Stores.OrderBy(s => s.StoreName).ToListAsync();
            return View(item);
        }

        // POST: /Staffs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Staff model)
        {
            if (id != model.StaffId)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            if (!ModelState.IsValid)
            {
                ViewBag.Stores = await db.Stores.OrderBy(s => s.StoreName).ToListAsync();
                return View(model);
            }

            db.Entry(model).State = EntityState.Modified;   // EF6 replacement for _ctx.Update(model)
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Staffs/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var item = await db.Staffs.FindAsync(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: /Staffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var item = await db.Staffs.FindAsync(id);
            if (item != null)
            {
                db.Staffs.Remove(item);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
