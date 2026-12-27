using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.DTOs.Doctor;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Classes
{
    public class DoctorRepository(ClinicDbContext dbContext) : GenaricRepository<Doctor, int>(dbContext), IDoctorRepository
    {
        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<Doctor>()
                                 .AsNoTracking()
                                 .Include(D => D.clinic)
                                 .ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Set<Doctor>().AsNoTracking().Include(D => D.clinic).FirstOrDefaultAsync(D => D.Id == id);
        }
    }
}
