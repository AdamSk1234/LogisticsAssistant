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

        public async Task<IActionResult> Index()
        {
            TruckGet truckGet = new TruckGet(_context);
            List<Truck> allTrucks = await truckGet.GetAllTrucks();
            return View(allTrucks);
        }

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

        public IActionResult Create()
        {
            return View();
        }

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
