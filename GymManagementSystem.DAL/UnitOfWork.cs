using GymManagementSystem.DAL.Models.Abstracts;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Date;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _context;
        private readonly Dictionary<string, object> _repositoryMap = [];

        public UnitOfWork(GymDbContext context)
        {
            _context = context;
        }
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            if (_repositoryMap.TryGetValue(typeof(TEntity).Name, out object Created))
                return Created as IGenericRepository<TEntity>;

            else
            {
                var newRepo = new GenericRepository<TEntity>(_context);
                _repositoryMap[typeof(TEntity).Name] = newRepo;
                return newRepo;
            }

        }

        public async Task<int> SaveChanges() => await _context.SaveChangesAsync();

    }
}
