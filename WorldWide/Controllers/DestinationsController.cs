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
public partial class DestinationsController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : Controller
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly ApplicationDbContext _context = context;

    private readonly RoleManager<IdentityRole> _roleManager = roleManager;

    private async Task LoadCities()
    {
        ViewBag.Cities = new SelectList(
            await _context.Cities.ToListAsync(),
            "Id",
            "CityName"
        );
    }
    
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadCities();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult>  Create(
        [Bind("PlaceName,PlaceDescription,PlaceLocation,CityId")]
        Place place
    )
    {
        if (!ModelState.IsValid)
        {
            await LoadCities();
            return View(place);
        }
        
        _context.Places.Add(place);
        int changes = await _context.SaveChangesAsync();

        Console.WriteLine($"Database changes: {changes}");
        Console.WriteLine($"New Place ID: {place.Id}");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var place = await _context.Places.FindAsync(id);
        if (place == null)
            return NotFound();
        
        await LoadCities();
        return View(place);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,PlaceName,PlaceDescription,PlaceLocation,CityId")]
        Place place
    )
    {
        if  (id != place.Id)
            return NotFound();
        
        if (ModelState.IsValid)
        {
            _context.Places.Update(place);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadCities();
        return View(place);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var place = await _context.Places
            .FindAsync(id);
        if (place == null)
            return NotFound();
        ViewBag.place = place;
        ViewBag.city = await _context.Cities.FindAsync(place.CityId);
        ViewBag.country = await _context.Countries.FindAsync(ViewBag.city.CountryId);
        return View(place);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var place = await _context.Places.FindAsync(id);

        if (place == null) 
            return NotFound();

        try
        {
            _context.Places.Remove(place);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ViewBag.place = place;
            ViewBag.city = await _context.Cities.FindAsync(place.CityId);
            ViewBag.country = await _context.Countries.FindAsync(ViewBag.city.CountryId);
            ViewBag.Error = "Nu sa putut șterge această destinație.";
            await LoadCities();
            return View("Delete");
        }
    }
    
    // temporar va fi doar pentru admini
    // deoarece urasc utilizatorii
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        // var destinatii
        var places = await _context.Places
            .Include(p => p.City)
            .ThenInclude(c => c.Country)
            .ToListAsync();
        ViewBag.places = places;
        return View();
    }
}