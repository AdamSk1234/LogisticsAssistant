using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LogisticsAssistant.Models;

namespace LogisticsAssistant.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Truck> Trucks { get; set; }
        public DbSet<TripPlan> TripPlans { get; set; }
    }
}
