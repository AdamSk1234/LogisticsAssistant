using LogisticsAssistant.Data;
using LogisticsAssistant.Models;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAssistant.Services
{
    public class TripGet
    {
        private readonly ApplicationDbContext _context;
        public TripGet(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<TripPlan>> GetAllTrips()
        {
            var trips = await _context.TripPlans.ToListAsync();
            return trips;
        }
        public async Task<TripPlan> GetTripById(int? id)
        {
            if (id == null)
            {
                return null;
            }
            List<TripPlan> allTrips = await _context.TripPlans.ToListAsync();
            for (int i = 0; i < allTrips.Count; i++)
            {
                if (allTrips[i].Id == id)
                {
                    return allTrips[i];
                }
            }
            return null;
        }
    }
}
