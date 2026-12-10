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
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public TripsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        var trips = await _context.Trips
            .Where(trip => trip.OwnerId == userId)
            .ToListAsync();

        return View(trips);
    }

    // GET: /Trips/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Trips/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Description,StartDate,EndDate")] Trip trip)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        trip.OwnerId = userId;

        ModelState.Remove(nameof(Trip.OwnerId));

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
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);

        var trip = await _context.Trips
            .FirstOrDefaultAsync(t => t.TripId == id && t.OwnerId == userId);

        if (trip == null)
        {
            return NotFound();
        }

        return View(trip);
    }

    // POST: /Trips/Edit/
    [HttpPost]
    [ValidateAntiForgeryToken]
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
            .Where(t => t.TripId == id && t.OwnerId == userId)
            .FirstOrDefaultAsync();

        if (trip is null)
        {
            return NotFound();
        }

        trip.Title = formTrip.Title;
        trip.Description = formTrip.Description;
        trip.StartDate = formTrip.StartDate;
        trip.EndDate = formTrip.EndDate;

        trip.OwnerId = userId;

        ModelState.Remove(nameof(Trip.OwnerId));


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
            .FirstOrDefaultAsync(t => t.TripId == id && t.OwnerId == userId);

        if (trip == null)
        {
            return NotFound();
        }

        return View(trip);
    }

    // POST: /Trips/Delete/

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        var trip = await _context.Trips
            .Where(t => t.TripId == id && t.OwnerId == userId)
            .FirstOrDefaultAsync();

        if (trip is null)
        {
            return NotFound();
        }



        _context.Trips.Remove(trip);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}