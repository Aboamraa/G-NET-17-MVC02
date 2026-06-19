using GymManagementSystem.DAL.Models.Abstracts;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Date;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _context;
        public GenericRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<List<TEntity>> GetAllAsync(CancellationToken ct = default, bool tracking = false) =>
              tracking ? await _context.Set<TEntity>().AsNoTracking().ToListAsync(ct) : await _context.Set<TEntity>().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _context.Set<TEntity>().FindAsync(id, ct);

        public void AddAsync(TEntity entity, CancellationToken ct = default)
            => _context.Set<TEntity>().AddAsync(entity, ct);



        public void DeleteAsync(TEntity entity, CancellationToken ct = default)
            => _context.Set<TEntity>().Remove(entity);



        public void UpdateAsync(TEntity entity, CancellationToken ct = default)
            => _context.Set<TEntity>().Update(entity);


        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
            => _context.Set<TEntity>().AnyAsync(predicate, ct);

        public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().FirstOrDefaultAsync(predicate, ct) ?? new TEntity();
        }

        public Task<List<TEntity>> WhereAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return _context.Set<TEntity>().Where(predicate).ToListAsync(ct);
        }

        public void BulkDelete(List<TEntity> entities, CancellationToken ct = default)
            => _context.Set<TEntity>().RemoveRange(entities);


        public Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate == null ? _context.Set<TEntity>().AsNoTracking().CountAsync(ct) : _context.Set<TEntity>().AsNoTracking().CountAsync(predicate, ct);
        }
    }
}
