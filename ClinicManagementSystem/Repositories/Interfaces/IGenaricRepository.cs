using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Repositories.Interfaces
{
    public interface IGenaricRepository<TEntity,Tkey> where TEntity : BaseEntity<Tkey>
    {
       public Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
       public Task<TEntity?> GetByIdAsync(Tkey id ,CancellationToken ct = default);
       public Task<int> AddAsync(TEntity entity ,CancellationToken ct = default);
       public Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);
       public Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
