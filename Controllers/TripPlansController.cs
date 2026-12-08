using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsAssistant.Data;
using LogisticsAssistant.Models;
using Microsoft.AspNetCore.Authorization;
using LogisticsAssistant.Services;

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
            TripGet tripGet = new TripGet(_context);
            List<TripPlan> allTrips = await tripGet.GetAllTrips();
            return View(allTrips);
        }
        public async Task<IActionResult> Gantt()
        {
            TripGet tripGet = new TripGet(_context);
            List<TripPlan> allTrips = await tripGet.GetAllTrips();
            return View(allTrips);
        }

        // GET: TripPlans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            TripGet tripGet = new TripGet(_context);
            TripPlan tripPlan = await tripGet.GetTripById(id);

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
                TripCreate tripCreate = new TripCreate(_context);
                string errorMessage = await tripCreate.CreateTrip(tripPlan);
                if (errorMessage != null)
                {
                    ModelState.AddModelError("", errorMessage);
                    return View(tripPlan);
                }

                return RedirectToAction(nameof(Index));
            }
            return View(tripPlan);
        }

        // GET: TripPlans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            TripGet tripGet = new TripGet(_context);
            TripPlan tripPlan = await tripGet.GetTripById(id);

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
                try
                {
                    TripEdit tripEdit = new TripEdit(_context);
                    string errorMessage = await tripEdit.EditTrip(tripPlan);
                    if (errorMessage != null)
                    {
                        ModelState.AddModelError("", errorMessage);
                        return View(tripPlan);
                    }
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
            TripGet tripGet = new TripGet(_context);
            TripPlan tripPlan = await tripGet.GetTripById(id);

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
            TripDelete tripDelete = new TripDelete(_context);
            await tripDelete.DeleteTrip(id);
            return RedirectToAction(nameof(Index));
        }

        private bool TripPlanExists(int id)
        {
            return _context.TripPlans.Any(e => e.Id == id);
        }
    }
}
