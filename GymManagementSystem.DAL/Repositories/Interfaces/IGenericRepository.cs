using GymManagementSystem.DAL.Models.Abstracts;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        public Task<List<TEntity>> GetAllAsync(CancellationToken ct = default, bool tracking = false);
        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        public void AddAsync(TEntity entity, CancellationToken ct = default);
        public void UpdateAsync(TEntity entity, CancellationToken ct = default);
        public void DeleteAsync(TEntity entity, CancellationToken ct = default);
        // why we use expression here? 
        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        public Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        public Task<List<TEntity>> WhereAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

        public Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = default, CancellationToken ct = default);
        public void BulkDelete(List<TEntity> entities, CancellationToken ct = default);
    }
}
