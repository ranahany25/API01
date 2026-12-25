using API01.Entity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace API01.Contexts
{
    public class ClinicDbContext:DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options):base(options)
                {
                    
                }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors => Set<Doctor>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
