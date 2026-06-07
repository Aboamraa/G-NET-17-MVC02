using GymManagementSystem.DAL.Models.Abstracts;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Date;
using Microsoft.EntityFrameworkCore;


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

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await _context.Set<TEntity>().AddAsync(entity, ct);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _context.Set<TEntity>().Remove(entity);
            return await _context.SaveChangesAsync(ct);
        }


        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _context.Set<TEntity>().Update(entity);
            return await _context.SaveChangesAsync(ct);
        }
    }
}
