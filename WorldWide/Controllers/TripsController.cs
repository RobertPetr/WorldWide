using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldWide.Data;
using WorldWide.Models;

namespace WorldWide.Controllers;

[Authorize]
public class TripsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TripsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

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
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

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
}