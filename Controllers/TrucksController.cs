using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsAssistant.Data;
using LogisticsAssistant.Models;
using Microsoft.AspNetCore.Authorization;
using LogisticsAssistant.Services;

namespace LogisticsAssistant.Controllers
{
    [Authorize]
    public class TrucksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrucksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Trucks
        public async Task<IActionResult> Index()
        {
            TruckGet truckGet = new TruckGet(_context);
            List<Truck> allTrucks = await truckGet.GetAllTrucks();
            return View(allTrucks);
        }

        // GET: Trucks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            TruckGet truckGet = new TruckGet(_context);
            Truck truck = await truckGet.GetTruckById(id);
            if (truck == null)
            {
                return NotFound();
            }

            return View(truck);
        }

        // GET: Trucks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Trucks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Vmax,BreakTime,RoadTime")] Truck truck)
        {
            if (ModelState.IsValid)
            {
                TruckCreate truckCreate = new TruckCreate(_context);
                string errorMessage = await truckCreate.CreateTruck(truck);
                if (errorMessage != null)
                {
                    ModelState.AddModelError("", errorMessage);
                    return View(truck);
                }

                return RedirectToAction(nameof(Index));
            }
            return View(truck);
        }

        // GET: Trucks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            TruckGet truckGet = new TruckGet(_context);
            Truck truck = await truckGet.GetTruckById(id);
            if (truck == null)
            {
                return NotFound();
            }
            return View(truck);
        }

        // POST: Trucks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Vmax,BreakTime,RoadTime")] Truck truck)
        {
            if (id != truck.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                
                try
                {
                    TruckEdit truckEdit = new TruckEdit(_context);
                    string errorMessage = await truckEdit.EditTruck(truck);
                    if (errorMessage != null)
                    {
                        ModelState.AddModelError("", errorMessage);
                        return View(truck);
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TruckExists(truck.Id))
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
            return View(truck);
        }

        // GET: Trucks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            TruckGet truckGet = new TruckGet(_context);
            Truck truck = await truckGet.GetTruckById(id);
            if (truck == null)
            {
                return NotFound();
            }

            return View(truck);
        }

        // POST: Trucks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            TruckDelete truckDelete = new TruckDelete(_context);
            await truckDelete.DeleteTruck(id);
            return RedirectToAction(nameof(Index));
        }

        private bool TruckExists(int id)
        {
            return _context.Trucks.Any(e => e.Id == id);
        }
    }
}
