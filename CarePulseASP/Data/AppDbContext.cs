using CarePulseASP.Models;
using Microsoft.EntityFrameworkCore;

namespace CarePulseASP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Appointment> Appointments => Set<Appointment>();
    }
}