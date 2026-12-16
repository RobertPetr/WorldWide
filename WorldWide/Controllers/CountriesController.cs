using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;
using WorldWide.Data;
using WorldWide.Models;

namespace WorldWide.Controllers;

[Authorize]
public partial class CountriesController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : Controller
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly ApplicationDbContext _context = context;

    private readonly RoleManager<IdentityRole> _roleManager = roleManager;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult>  Create(
        [Bind("CountryName, CountryLanguage")]
        Country country
    )
    {
        if (!ModelState.IsValid)
            return View(country);
        _context.Countries.Add(country);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var country = await _context.Countries.FindAsync(id);
        if (country == null)
            return NotFound();
        return View(country);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,CountryName,CountryLanguage")]
        Country country
    )
    {
        if  (id != country.Id)
            return NotFound();
        
        if (ModelState.IsValid)
        {
            _context.Countries.Update(country);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(country);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var country = await _context.Countries.FindAsync(id);
        if (country == null)
            return NotFound();
        ViewBag.country = country;
        return View(country);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var country = await _context.Countries.FindAsync(id);

        if (country == null) 
            return NotFound();

        try
        {
            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ViewBag.country = country;
            ViewBag.Error = "Nu sa putut șterge această țară.";

            return View("Delete");
        }
    }
    
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        // var destinatii
        var countries = await _context.Countries.ToListAsync();
        ViewBag.Countries = countries;
        return View();
    }
}