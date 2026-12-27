using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Classes
{
    public class GenaricRepository<TEntity, TKey>(ClinicDbContext dbContext) : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FirstOrDefaultAsync(Key => Key.Id!.Equals(id) ,ct);

        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Update(entity);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
               return await dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message?? ex.Message);
                return 0;
            }
        }
    }
}
