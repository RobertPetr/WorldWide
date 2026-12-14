using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldWide.Data;
using WorldWide.Models;
using Microsoft.AspNetCore.Identity;

namespace WorldWide.Controllers;

[Authorize]
public class TripsController : Controller
{

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    private readonly RoleManager<IdentityRole> _roleManager;

    public TripsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        var trips = User.IsInRole("Admin")
            ? await _context.Trips.ToListAsync()
            : await _context.Trips.Where(trip => trip.OwnerId == userId).ToListAsync();

        return View(trips);
    }

    // GET: /Trips/Create
    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Trips/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Create(
        [Bind("Title,Description,StartDate,EndDate")] Trip trip)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        trip.OwnerId = userId;


        if (trip.EndDate < trip.StartDate)
        {
            ModelState.AddModelError(
                nameof(Trip.EndDate),
                "Data de încheiere nu poate fi înaintea datei de început.");
        }

        if (!ModelState.IsValid)
        {
            return View(trip);
        }

        _context.Trips.Add(trip);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Trips/Edit
    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);

        var trip = await _context.Trips
            .FirstOrDefaultAsync(t => t.TripId == id);

        if (trip == null)
        {
            return NotFound();
        }

        if (trip.OwnerId != userId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return View(trip);
    }

    // POST: /Trips/Edit/
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Title,Description,StartDate,EndDate")] Trip formTrip)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        var trip = await _context.Trips
            .Where(t => t.TripId == id)
            .FirstOrDefaultAsync();

        if (trip is null)
        {
            return NotFound();
        }

        if (trip.OwnerId != userId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        trip.Title = formTrip.Title;
        trip.Description = formTrip.Description;
        trip.StartDate = formTrip.StartDate;
        trip.EndDate = formTrip.EndDate;



        if (trip.EndDate < trip.StartDate)
        {
            ModelState.AddModelError(
                nameof(Trip.EndDate),
                "Data de încheiere nu poate fi înaintea datei de început.");
        }

        if (!ModelState.IsValid)
        {
            return View(trip);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Trips/Delete
    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        var trip = await _context.Trips
            .FirstOrDefaultAsync(t => t.TripId == id);

        if (trip == null)
        {
            return NotFound();
        }

        if (trip.OwnerId != userId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return View(trip);
    }

    // POST: /Trips/Delete/

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Delete(
        int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        var trip = await _context.Trips
            .Where(t => t.TripId == id)
            .FirstOrDefaultAsync();

        if (trip is null)
        {
            return NotFound();
        }

        if (trip.OwnerId != userId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        _context.Trips.Remove(trip);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}