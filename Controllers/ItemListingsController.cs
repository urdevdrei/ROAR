using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ROAR.Data;
using ROAR.Models;

namespace ROAR.Controllers
{
    public class ItemListingsController : Controller
    {
        private readonly AppDbContext _context;

        public ItemListingsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _context.ItemListings
                .Include(i => i.Category)
                .Include(i => i.ListingType)
                .Include(i => i.ItemCondition)
                .Include(i => i.User)
                .ToListAsync();
            return View(listings);
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemListing itemListing)
        {
            if (itemListing.UserID == 0) itemListing.UserID = 1;
            itemListing.ListingDate = DateTime.Now;

            if (ModelState.IsValid)
            {
                _context.Add(itemListing);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(itemListing);
            return View(itemListing);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var itemListing = await _context.ItemListings.FindAsync(id);
            if (itemListing == null) return NotFound();

            PopulateDropdowns(itemListing);
            return View(itemListing);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ItemListing itemListing)
        {
            if (id != itemListing.ListingID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(itemListing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ItemListings.Any(e => e.ListingID == itemListing.ListingID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(itemListing);
            return View(itemListing);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var itemListing = await _context.ItemListings
                .Include(i => i.Category)
                .Include(i => i.ListingType)
                .Include(i => i.ItemCondition)
                .FirstOrDefaultAsync(m => m.ListingID == id);

            if (itemListing == null) return NotFound();

            return View(itemListing);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var itemListing = await _context.ItemListings.FindAsync(id);
            if (itemListing != null)
            {
                _context.ItemListings.Remove(itemListing);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns(ItemListing? item = null)
        {
            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "CategoryName", item?.CategoryID);
            ViewData["ListingTypeID"] = new SelectList(_context.ListingTypes, "ListingTypeID", "TypeName", item?.ListingTypeID);
            ViewData["ItemConditionID"] = new SelectList(_context.ItemConditions, "ItemConditionID", "ConditionName", item?.ItemConditionID);
        }
    }
}