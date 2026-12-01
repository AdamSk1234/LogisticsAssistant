using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LogisticsAssistant.Data;
using LogisticsAssistant.Models;
using Microsoft.AspNetCore.Authorization;

namespace LogisticsAssistant.Controllers
{
    [Authorize]
    public class TripPlansController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TripPlansController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TripPlans
        public async Task<IActionResult> Index()
        {
            return View(await _context.TripPlans.ToListAsync());
        }

        // GET: TripPlans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tripPlan = await _context.TripPlans
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tripPlan == null)
            {
                return NotFound();
            }

            return View(tripPlan);
        }

        // GET: TripPlans/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TripPlans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TruckId,TripStart,Description,Distance")] TripPlan tripPlan)
        {
            if (ModelState.IsValid)
            {
                Truck truck = _context.Trucks.Find(tripPlan.TruckId);
                if (truck == null) {
                    ModelState.AddModelError("TruckId", "Nie znaleziono ciężarówki o podanym ID.");
                    return View(tripPlan);
                }
                if (tripPlan.Distance <= 0)
                {
                    ModelState.AddModelError("Distance", "Dystans musi być większy od zera.");
                    return View(tripPlan);
                }
                double nonStopDrivingInHours = (double)tripPlan.Distance / truck.Vmax;
                double howManyBreaks = nonStopDrivingInHours / truck.RoadTime;
                int howManyBreaksInt = (int)howManyBreaks;
                if (howManyBreaks == howManyBreaksInt && howManyBreaksInt > 0)
                {
                    howManyBreaksInt -= 1;
                }

                double totalBreaksInMinutes = howManyBreaksInt * truck.BreakTime;
                DateTime startTripTimeToEndTime = tripPlan.TripStart;
                startTripTimeToEndTime = startTripTimeToEndTime.AddHours(nonStopDrivingInHours);
                startTripTimeToEndTime = startTripTimeToEndTime.AddMinutes(totalBreaksInMinutes);
                tripPlan.TripEnd = startTripTimeToEndTime;

                List<TripPlan> allSaveTrips = _context.TripPlans.ToList();
                for (int i=0; i < allSaveTrips.Count; i++)
                {
                    if (allSaveTrips[i].TruckId == tripPlan.TruckId && allSaveTrips[i].TripStart < tripPlan.TripEnd && allSaveTrips[i].TripEnd > tripPlan.TripStart)
                    {
                        ModelState.AddModelError("truckId", "Nie można zaplanować tej podróży, ponieważ koliduje ona z inną podróżą dla tej samej ciężarówki.");
                        return View(tripPlan);
                    }
                }
                tripPlan.Created = DateTime.Now;
                _context.Add(tripPlan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tripPlan);
        }

        // GET: TripPlans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tripPlan = await _context.TripPlans.FindAsync(id);
            if (tripPlan == null)
            {
                return NotFound();
            }
            return View(tripPlan);
        }

        // POST: TripPlans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TruckId,TripStart,TripEnd,Created,Description,Distance")] TripPlan tripPlan)
        {
            if (id != tripPlan.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                Truck truck = _context.Trucks.Find(tripPlan.TruckId);
                if (truck == null)
                {
                    ModelState.AddModelError("TruckId", "Nie znaleziono ciężarówki o podanym ID.");
                    return View(tripPlan);
                }
                if (tripPlan.Distance <= 0)
                {
                    ModelState.AddModelError("Distance", "Dystans musi być większy od zera.");
                    return View(tripPlan);
                }
                double nonStopDrivingInHours = (double)tripPlan.Distance / truck.Vmax;
                double howManyBreaks = nonStopDrivingInHours / truck.RoadTime;
                int howManyBreaksInt = (int)howManyBreaks;
                if (howManyBreaks == howManyBreaksInt && howManyBreaksInt > 0)
                {
                    howManyBreaksInt -= 1;
                }

                double totalBreaksInMinutes = howManyBreaksInt * truck.BreakTime;
                DateTime startTripTimeToEndTime = tripPlan.TripStart;
                startTripTimeToEndTime = startTripTimeToEndTime.AddHours(nonStopDrivingInHours);
                startTripTimeToEndTime = startTripTimeToEndTime.AddMinutes(totalBreaksInMinutes);
                tripPlan.TripEnd = startTripTimeToEndTime;

                List<TripPlan> allSaveTrips = _context.TripPlans.AsNoTracking().ToList();
                for (int i = 0; i < allSaveTrips.Count; i++)
                {
                    if (allSaveTrips[i].TruckId == tripPlan.TruckId && allSaveTrips[i].TripStart < tripPlan.TripEnd && allSaveTrips[i].TripEnd > tripPlan.TripStart && allSaveTrips[i].Id != tripPlan.Id)
                    {
                        ModelState.AddModelError("truckId", "Nie można zaplanować tej podróży, ponieważ koliduje ona z inną podróżą dla tej samej ciężarówki.");
                        return View(tripPlan);
                    }
                }
                try
                {
                    _context.Update(tripPlan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TripPlanExists(tripPlan.Id))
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
            return View(tripPlan);
        }

        // GET: TripPlans/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tripPlan = await _context.TripPlans
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tripPlan == null)
            {
                return NotFound();
            }

            return View(tripPlan);
        }

        // POST: TripPlans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tripPlan = await _context.TripPlans.FindAsync(id);
            if (tripPlan != null)
            {
                _context.TripPlans.Remove(tripPlan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TripPlanExists(int id)
        {
            return _context.TripPlans.Any(e => e.Id == id);
        }
    }
}
