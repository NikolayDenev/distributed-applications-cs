using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToolShop.Data;

namespace ToolShop.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Id)
            .ToListAsync();
        var tools = await _context.Tools
            .OrderByDescending(t => t.Id)
            .Take(8)
            .ToListAsync();

        return View(tools);
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Error()
    {
        return Problem();
    }
}
