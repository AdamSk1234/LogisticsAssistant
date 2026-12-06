using LogisticsAssistant.Data;
using LogisticsAssistant.Models;

namespace LogisticsAssistant.Services
{
    public class TruckEdit
    {
        private readonly ApplicationDbContext _context;
        public TruckEdit(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<string> EditTruck(Truck truck)
        {
            if (truck.Vmax <= 0)
            {
                return "Maksymalna prędkość musi być większa od zera.";
            }
            if (truck.BreakTime <= 0)
            {
                return "Czas przerwy musi być większy od zera.";
            }
            if (truck.RoadTime <= 0)
            {
                return "Czas jazdy musi być większy od zera.";
            }
            _context.Update(truck);
            await _context.SaveChangesAsync();
            return null;
        }
    }
}
