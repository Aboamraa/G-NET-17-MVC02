using GymManagementSystem.DAL.Models.Abstracts;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        public Task<List<TEntity>> GetAllAsync(CancellationToken ct = default, bool tracking = false);
        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        public Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        public Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);
        public Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
