using Microsoft.EntityFrameworkCore;
using VehiculosAPI.Models;

namespace VehiculosAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}