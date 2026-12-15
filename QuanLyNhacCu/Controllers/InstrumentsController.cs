using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyNhacCu.Data;
using QuanLyNhacCu.Models;
using QuanLyNhacCu.ViewModels;

namespace QuanLyNhacCu.Controllers
{
    public class InstrumentsController : Controller
    {
        private readonly QuanLyNhacCuContext _context;
        private const int PageSize = 5;

        public InstrumentsController(QuanLyNhacCuContext context)
        {
            _context = context;
        }

        // GET: Instruments?searchString=..&sortOrder=..&page=..
        // Tìm kiếm theo tên + sắp xếp tăng/giảm + phân trang
        public async Task<IActionResult> Index(string? searchString, string? sortOrder, int page = 1)
        {
            sortOrder ??= "name_asc";

            var query = _context.Instruments.Include(i => i.Category).AsQueryable();

            // 1. Tìm kiếm theo tên
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var keyword = searchString.Trim();
                query = query.Where(i => i.Name.Contains(keyword));
            }

            // 2. Sắp xếp theo tên / giá / loại, tăng và giảm
            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(i => i.Name),
                "price_asc" => query.OrderBy(i => i.Price),
                "price_desc" => query.OrderByDescending(i => i.Price),
                "category_asc" => query.OrderBy(i => i.Category!.Name).ThenBy(i => i.Name),
                "category_desc" => query.OrderByDescending(i => i.Category!.Name).ThenBy(i => i.Name),
                _ => query.OrderBy(i => i.Name)
            };

            // 3. Phân trang
            int totalItems = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            var items = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(i => new InstrumentCategoryViewModel
                {
                    InstrumentId = i.InstrumentId,
                    InstrumentName = i.Name,
                    Material = i.Material,
                    Price = i.Price,
                    CategoryId = i.CategoryId,
                    CategoryName = i.Category!.Name,
                    Origin = i.Category.Origin,
                    CategoryDescription = i.Category.Description
                })
                .ToListAsync();

            var vm = new InstrumentIndexViewModel
            {
                Items = items,
                SearchString = searchString,
                SortOrder = sortOrder,
                PageNumber = page,
                PageSize = PageSize,
                TotalItems = totalItems
            };
            return View(vm);
        }

        // GET: Instruments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vm = await _context.Instruments
                .Where(i => i.InstrumentId == id)
                .Select(i => new InstrumentCategoryViewModel
                {
                    InstrumentId = i.InstrumentId,
                    InstrumentName = i.Name,
                    Material = i.Material,
                    Price = i.Price,
                    CategoryId = i.CategoryId,
                    CategoryName = i.Category!.Name,
                    Origin = i.Category.Origin,
                    CategoryDescription = i.Category.Description
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        // GET: Instruments/Create
        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        // POST: Instruments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Material,Price,CategoryId")] Instrument instrument)
        {
            if (ModelState.IsValid)
            {
                _context.Add(instrument);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Đã thêm nhạc cụ mới.";
                return RedirectToAction(nameof(Index));
            }
            LoadCategories(instrument.CategoryId);
            return View(instrument);
        }

        // GET: Instruments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var instrument = await _context.Instruments.FindAsync(id);
            if (instrument == null) return NotFound();
            LoadCategories(instrument.CategoryId);
            return View(instrument);
        }

        // POST: Instruments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InstrumentId,Name,Material,Price,CategoryId")] Instrument instrument)
        {
            if (id != instrument.InstrumentId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(instrument);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Instruments.Any(e => e.InstrumentId == id)) return NotFound();
                    throw;
                }
                TempData["Message"] = "Đã cập nhật nhạc cụ.";
                return RedirectToAction(nameof(Index));
            }
            LoadCategories(instrument.CategoryId);
            return View(instrument);
        }

        // GET: Instruments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var instrument = await _context.Instruments
                .Include(i => i.Category)
                .FirstOrDefaultAsync(m => m.InstrumentId == id);
            if (instrument == null) return NotFound();
            return View(instrument);
        }

        // POST: Instruments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var instrument = await _context.Instruments.FindAsync(id);
            if (instrument != null)
            {
                _context.Instruments.Remove(instrument);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Đã xóa nhạc cụ.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Trang báo lỗi chung
        public IActionResult Error() => View("Error");

        private void LoadCategories(object? selected = null)
        {
            ViewData["CategoryId"] = new SelectList(
                _context.Categories.OrderBy(c => c.Name), "CategoryId", "Name", selected);
        }
    }
}
