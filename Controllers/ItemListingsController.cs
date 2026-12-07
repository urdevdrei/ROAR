using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ROAR.Data;
using ROAR.Models;

namespace ROAR.Controllers
{
    [Authorize]
    public class ItemListingsController : Controller
    {
        private readonly AppDbContext _context;

        public ItemListingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /ItemListings/Index (Home Page)
        public async Task<IActionResult> Index(int? categoryId, int? typeId, string? search)
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.ListingTypes = await _context.ListingTypes.ToListAsync();
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedType = typeId;

            var query = _context.ItemListings
                .Include(i => i.Category)
                .Include(i => i.ListingType)
                .Include(i => i.ItemCondition)
                .Include(i => i.User)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(i => i.CategoryID == categoryId.Value);
            }

            if (typeId.HasValue)
            {
                query = query.Where(i => i.ListingTypeID == typeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(i => i.ItemName.Contains(search) || (i.Description != null && i.Description.Contains(search)));
            }

            var listings = await query
                .OrderByDescending(i => i.ListingDate)
                .ToListAsync();

            return View(listings);
        }

        // GET: /ItemListings/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: /ItemListings/Create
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

        // GET: /ItemListings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var itemListing = await _context.ItemListings.FindAsync(id);
            if (itemListing == null) return NotFound();

            PopulateDropdowns(itemListing);
            return View(itemListing);
        }

        // POST: /ItemListings/Edit/5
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

        // GET: /ItemListings/Delete/5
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

        // POST: /ItemListings/Delete/5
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