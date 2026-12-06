
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ToolShop.Data;
using ToolShop.Models;

[Authorize(Roles = "Admin")]
public class ToolsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ToolsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TOOLS
    [AllowAnonymous]
    public async Task<IActionResult> Index(
    string? search,
    double? maxPrice,
    int? categoryId,
    int? brandId,
    string? sort,
    int page = 1)
    {
        var tools = _context.Tools
            .Include(t => t.Category)
            .Include(t => t.Brand)
            .AsQueryable();
        if (categoryId.HasValue)
        {
            tools = tools.Where(t => t.CategoryId == categoryId.Value);
        }
        if (brandId.HasValue)
        {
            tools = tools.Where(t => t.BrandId == brandId.Value);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            tools = tools.Where(t =>
                t.Name.Contains(search) ||
                t.Description.Contains(search));
        }
        if (User.Identity?.IsAuthenticated == true)
        {
            if (!string.IsNullOrWhiteSpace(search))
                tools = tools.Where(t => t.Name.Contains(search));

            if (maxPrice.HasValue)
                tools = tools.Where(t => t.Price <= maxPrice);

            if (categoryId.HasValue)
            {
                tools = tools.Where(t =>
                    t.CategoryId == categoryId);
            }

            if (brandId.HasValue)
            {
                tools = tools.Where(t =>
                    t.BrandId == brandId);
            }
            tools = sort switch
            {
                "price_asc" => tools.OrderBy(t => t.Price).ThenBy(t => t.Id),
                "price_desc" => tools.OrderByDescending(t => t.Price).ThenBy(t => t.Id),
                "name" => tools.OrderBy(t => t.Name).ThenBy(t => t.Id),
                "newest" => tools.OrderByDescending(t => t.CreatedOn)
               .ThenByDescending(t => t.Id),
                _ => tools.OrderBy(tools => tools.Id)
            };

            int pageSize = 12;

            int totalTools = await tools.CountAsync();

            int totalPages = (int)Math.Ceiling(
                totalTools / (double)pageSize);

            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            ViewBag.TotalTools = totalTools;
            ViewBag.TotalPages = totalPages;
            ViewBag.Page = page;

            ViewBag.Search = search;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.CategoryId = categoryId;
            ViewBag.BrandId = brandId;
            ViewBag.Sort = sort;

            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(c => c.Name),
                "Id", "Name", categoryId);

            ViewBag.Brands = new SelectList(
                _context.Brands.OrderBy(b => b.Name),
                "Id", "Name", brandId);

            tools = tools
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }
        else
        {
            tools = tools.OrderBy(t => t.Id);
            ViewBag.TotalTools = await tools.CountAsync();
        }

        return View(await tools.ToListAsync());
    }

    [AllowAnonymous]
    // GET: TOOLS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tool = await _context.Tools
        .Include(t => t.Category)
        .Include(t => t.Brand)
        .FirstOrDefaultAsync(t => t.Id == id);

        if (tool == null)
        {
            return NotFound();
        }

        return View(tool);
    }

    // GET: TOOLS/Create
    public IActionResult Create()
    {
        ViewData["CategoryId"] =
            new SelectList(_context.Categories, "Id", "Name");
        ViewData["BrandId"] =
            new SelectList(_context.Brands, "Id", "Name");
        return View();
    }

    // POST: TOOLS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Description,Specifications,ImageUrl,Price,Quantity,CreatedOn,IsAvailable,CategoryId,Category,BrandId,Brand")] Tool tool)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tool);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategoryId"] = new SelectList(
    _context.Categories, "Id", "Name", tool.CategoryId);

        ViewData["BrandId"] = new SelectList(
            _context.Brands, "Id", "Name", tool.BrandId);
        return View(tool);
    }

    // GET: TOOLS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tool = await _context.Tools.FindAsync(id);
        if (tool == null)
        {
            return NotFound();
        }
        ViewData["CategoryId"] = new SelectList(
            _context.Categories, "Id", "Name", tool.CategoryId);

        ViewData["BrandId"] = new SelectList(
          _context.Brands, "Id", "Name", tool.BrandId);
        return View(tool);
    }

    // POST: TOOLS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,Specifications,ImageUrl,Price,Quantity,CreatedOn,IsAvailable,CategoryId,Category,BrandId,Brand")] Tool tool)
    {
        if (id != tool.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tool);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ToolExists(tool.Id))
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
        ViewData["CategoryId"] = new SelectList(
          _context.Categories, "Id", "Name", tool.CategoryId);

        ViewData["BrandId"] = new SelectList(
          _context.Brands, "Id", "Name", tool.BrandId);
        return View(tool);
    }

    // GET: TOOLS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tool = await _context.Tools
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tool == null)
        {
            return NotFound();
        }

        return View(tool);
    }

    // POST: TOOLS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tool = await _context.Tools.FindAsync(id);
        if (tool != null)
        {
            _context.Tools.Remove(tool);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ToolExists(int? id)
    {
        return _context.Tools.Any(e => e.Id == id);
    }
}
