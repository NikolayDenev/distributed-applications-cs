using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ToolShop.Controllers;
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        return View(_userManager.Users.ToList());

    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        if (role != "Admin" && role != "User")
            return BadRequest();
        if (id == _userManager.GetUserId(User))
            return BadRequest();
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        var roles = await _userManager.GetRolesAsync(user);

        var result = await _userManager.RemoveFromRoleAsync(user, role);

        if (!result.Succeeded)
            return BadRequest();

        result = await _userManager.AddToRoleAsync(user, role);


        if (!result.Succeeded)

            return BadRequest();

        await _userManager.UpdateSecurityStampAsync(user);

        return RedirectToAction(nameof(Index));
    }
}

