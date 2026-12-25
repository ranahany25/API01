using API01.Contexts;
using API01.Entity;
using API01.Repositories.Interfaces;
using C48_API_Project_G02.Repositories.Classess;
using Microsoft.EntityFrameworkCore;

namespace API01.Repositories.Classess
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
            => await _Set
                .AsNoTracking()
                .Include(d => d.Clinic)
                .ToListAsync(ct);

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
            => await _Set
                .AsNoTracking()
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id, ct);
    }
}
