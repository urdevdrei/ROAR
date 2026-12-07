using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ROAR.Data;
using ROAR.Models;
using System.Security.Claims;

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

        // GET: /ItemListings/Browse (Browse Campus Catalog)
        [HttpGet]
        public async Task<IActionResult> Browse(string? search, int? categoryId, int? typeId, string status = "available", string sortBy = "newest")
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.ListingTypes = await _context.ListingTypes.ToListAsync();
            ViewBag.Search = search;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedType = typeId;
            ViewBag.SelectedStatus = status;
            ViewBag.SelectedSort = sortBy;

            var query = _context.ItemListings
                .Include(i => i.Category)
                .Include(i => i.ListingType)
                .Include(i => i.ItemCondition)
                .Include(i => i.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(i => i.ItemName.Contains(search) || (i.Description != null && i.Description.Contains(search)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(i => i.CategoryID == categoryId.Value);
            }

            if (typeId.HasValue)
            {
                query = query.Where(i => i.ListingTypeID == typeId.Value);
            }

            query = sortBy switch
            {
                "oldest" => query.OrderBy(i => i.ListingDate),
                "name_asc" => query.OrderBy(i => i.ItemName),
                "name_desc" => query.OrderByDescending(i => i.ItemName),
                _ => query.OrderByDescending(i => i.ListingDate)
            };

            var listings = await query.ToListAsync();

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
        public async Task<IActionResult> Create(ItemListing itemListing, List<IFormFile>? photos, int Quantity = 1)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            itemListing.UserID = int.TryParse(userIdClaim, out int uid) ? uid : 1;
            itemListing.ListingDate = DateTime.Now;

            if (photos != null && photos.Count > 4)
            {
                ModelState.AddModelError("", "Maximum of 4 photos allowed.");
            }

            ModelState.Remove("User");
            ModelState.Remove("Category");
            ModelState.Remove("ListingType");
            ModelState.Remove("ItemCondition");

            if (ModelState.IsValid)
            {
                if (photos != null && photos.Count > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    var savedPaths = new List<string>();
                    foreach (var photo in photos.Take(4))
                    {
                        if (photo.Length > 0)
                        {
                            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
                            var filePath = Path.Combine(uploadsFolder, uniqueName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await photo.CopyToAsync(stream);
                            }
                            savedPaths.Add($"/uploads/{uniqueName}");
                        }
                    }

                    itemListing.Images = string.Join(",", savedPaths);
                }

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