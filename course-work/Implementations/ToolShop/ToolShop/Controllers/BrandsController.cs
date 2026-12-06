
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToolShop.Data;
using ToolShop.Models;

[Authorize(Roles = "Admin")]
public class BrandsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BrandsController(ApplicationDbContext context)
    {
        _context = context;
    }
    [AllowAnonymous]
    // GET: BRANDS
    public async Task<IActionResult> Index(
  string? search, string? country, string? sort, int page = 1)
    {
        var brands = _context.Brands.AsQueryable();

        if (User.Identity?.IsAuthenticated == true)
        {
            if (!string.IsNullOrWhiteSpace(search))
                brands = brands.Where(b => b.Name.Contains(search));

            if (!string.IsNullOrWhiteSpace(country))
                brands = brands.Where(b => b.Country.Contains(country));

            brands = sort switch
            {
                "name" => brands.OrderBy(b => b.Name),
                "rating" => brands.OrderByDescending(b => b.Rating),
                _ => brands.OrderBy(b => b.Id)
            };

            ViewBag.TotalPages =
                (int)Math.Ceiling(await brands.CountAsync() / 10.0);

            page = Math.Clamp(page, 1, Math.Max(1, (int)ViewBag.TotalPages));

            ViewBag.Search = search;
            ViewBag.Country = country;
            ViewBag.Sort = sort;

            brands = brands.Skip((page - 1) * 10).Take(10);
        }
        return View(await brands.ToListAsync());
    }
    [AllowAnonymous]
    // GET: BRANDS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var brand = await _context.Brands
            .FirstOrDefaultAsync(m => m.Id == id);
        if (brand == null)
        {
            return NotFound();
        }

        return View(brand);
    }

    // GET: BRANDS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: BRANDS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Country,CreatedOn,IsActive,Rating")] Brand brand)
    {
        if (ModelState.IsValid)
        {
            _context.Add(brand);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(brand);
    }

    // GET: BRANDS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
        {
            return NotFound();
        }
        return View(brand);
    }

    // POST: BRANDS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Country,CreatedOn,IsActive,Rating")] Brand brand)
    {
        if (id != brand.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(brand);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BrandExists(brand.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(brand);
    }

    // GET: BRANDS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var brand = await _context.Brands
            .FirstOrDefaultAsync(m => m.Id == id);
        if (brand == null)
        {
            return NotFound();
        }

        return View(brand);
    }

    // POST: BRANDS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand != null)
        {
            _context.Brands.Remove(brand);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BrandExists(int? id)
    {
        return _context.Brands.Any(e => e.Id == id);
    }
}
