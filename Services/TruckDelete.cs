using LogisticsAssistant.Data;
using LogisticsAssistant.Models;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAssistant.Services
{
    public class TruckDelete
    {
        private readonly ApplicationDbContext _context;
        public TruckDelete(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<string> DeleteTruck(int? id)
        {
            if (id == null)
            {
                return "Nie ma takiego id";
            }
            List<Truck> allTrucks = await _context.Trucks.ToListAsync();
            for (int i = 0; i < allTrucks.Count; i++)
            {
                if (allTrucks[i].Id == id)
                {
                    _context.Trucks.Remove(allTrucks[i]);
                    await _context.SaveChangesAsync();
                    return null;
                }
            }
            return "Nie ma takiego id";
        }
    }
}
