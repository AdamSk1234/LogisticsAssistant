using LogisticsAssistant.Data;
using LogisticsAssistant.Models;
using Microsoft.EntityFrameworkCore;
namespace LogisticsAssistant.Services
{
    public class TruckGet
    {
        private readonly ApplicationDbContext _context;
        public TruckGet(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Truck>> GetAllTrucks()
        {
            var trucks = await _context.Trucks.ToListAsync();
            return trucks;
        }
        public async Task<Truck> GetTruckById(int? id)
        {
            if (id == null)
            {
                return null;
            }
            List<Truck> allTrucks = await _context.Trucks.ToListAsync();
            for (int i = 0; i < allTrucks.Count; i++)
            {
                if (allTrucks[i].Id == id)
                {
                    return allTrucks[i];
                }
            }
            return null;
        }
    }
}
