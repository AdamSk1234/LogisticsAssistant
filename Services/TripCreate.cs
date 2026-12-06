using LogisticsAssistant.Data;
using LogisticsAssistant.Models;

namespace LogisticsAssistant.Services
{
    public class TripCreate
    {
        private readonly ApplicationDbContext _context;

        public TripCreate(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateTrip(TripPlan tripPlan)
        {
            Truck truck = _context.Trucks.Find(tripPlan.TruckId);
            if (truck == null)
            {
                return "Nie znaleziono ciężarówki o podanym ID.";
            }
            if (tripPlan.Distance <= 0)
            {
                return "Dystans musi być większy od zera.";
            }
            tripPlan.TripEnd = TripTime.CalculateTripEnd(tripPlan, truck);
            List<TripPlan> allSaveTrips = _context.TripPlans.ToList();
            for (int i = 0; i < allSaveTrips.Count; i++)
            {
                if (allSaveTrips[i].TruckId == tripPlan.TruckId && allSaveTrips[i].TripStart < tripPlan.TripEnd && allSaveTrips[i].TripEnd > tripPlan.TripStart)
                {
                    return "Nie można zaplanować tej podróży, ponieważ koliduje ona z inną podróżą dla tej samej ciężarówki.";
                }
                else if (allSaveTrips[i].TruckId == tripPlan.TruckId && tripPlan.TripStart < allSaveTrips[i].TripEnd.AddMinutes(truck.BreakTime) && tripPlan.TripEnd.AddMinutes(truck.BreakTime) > allSaveTrips[i].TripStart)
                {
                    return "Nie można zaplanować tej podróży, ponieważ przerwy tej ciężarówki kolidują ze sobą.";
                }
            }
            tripPlan.Created = DateTime.Now;
            _context.Add(tripPlan);
            await _context.SaveChangesAsync();
            return null;
        }
    }

}
