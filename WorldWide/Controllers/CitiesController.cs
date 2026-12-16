using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;
using WorldWide.Data;
using WorldWide.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WorldWide.Controllers;

[Authorize]
public partial class CitiesController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : Controller
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly ApplicationDbContext _context = context;

    private readonly RoleManager<IdentityRole> _roleManager = roleManager;

    private async Task LoadCountries()
    {
        ViewBag.Countries = new SelectList(
            await _context.Countries.ToListAsync(),
            "Id",
            "CountryName"
        );
    }
    
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadCountries();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult>  Create(
        [Bind("CityName, CityPopulation, CountryId")]
        City city
    )
    {
        if (!ModelState.IsValid)
        {
            await LoadCountries();
            return View(city);
        }
        
        _context.Cities.Add(city);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var city = await _context.Cities.FindAsync(id);
        if (city == null)
            return NotFound();
        
        await LoadCountries();
        return View(city);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,CityName,CityPopulation,CountryId")]
        City city
    )
    {
        if  (id != city.Id)
            return NotFound();
        
        if (ModelState.IsValid)
        {
            _context.Cities.Update(city);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadCountries();
        return View(city);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var city = await _context.Cities.FindAsync(id);
        if (city == null)
            return NotFound();
        ViewBag.city = city;
        ViewBag.country = await _context.Countries.FindAsync(city.CountryId);
        return View(city);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var city = await _context.Cities.FindAsync(id);

        if (city == null) 
            return NotFound();

        try
        {
            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ViewBag.city = city;
            ViewBag.Error = "Nu sa putut șterge aceast oraș.";
            await LoadCountries();
            return View("Delete");
        }
    }
    
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        // var destinatii
        var cities = await _context.Cities
            .Include(c => c.Country)
            .ToListAsync();
        ViewBag.cities = cities;
        return View();
    }
}