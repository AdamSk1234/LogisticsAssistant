using LogisticsAssistant.Data;
using LogisticsAssistant.Models;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAssistant.Services
{
    public class TripDelete
    {
        private readonly ApplicationDbContext _context;
        public TripDelete(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<string> DeleteTrip(int? id)
        {
            if (id == null)
            {
                return "Nie podano ID podróży do usunięcia.";
            }
            List<TripPlan> allTrips = await _context.TripPlans.ToListAsync();
            for (int i = 0; i < allTrips.Count; i++)
            {
                if (allTrips[i].Id == id)
                {
                    _context.TripPlans.Remove(allTrips[i]);
                    await _context.SaveChangesAsync();
                    return null;
                }
            }
            return "Nie znaleziono podróży o podanym ID.";
        }
    }
}
