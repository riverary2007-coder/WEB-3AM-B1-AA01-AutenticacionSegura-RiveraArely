using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CordilleraAutomotriz.Models;

namespace CordilleraAutomotriz.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    }
}
