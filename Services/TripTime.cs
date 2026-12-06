using LogisticsAssistant.Models;

namespace LogisticsAssistant.Services
{
    public class TripTime
    {
        public static DateTime CalculateTripEnd(TripPlan tripPlan, Truck truck)
        {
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
            return startTripTimeToEndTime;
        }
    }
}