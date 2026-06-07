using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Date;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        //private readonly GymDbContext _gymDb;
        //public PlanRepository(GymDbContext gymDb) => _gymDb = gymDb;
        //public async Task<List<Plan>> GetAllPlansAsync(CancellationToken ct = default, bool tracking = false)
        //    => tracking ? await _gymDb.Plans.ToListAsync(ct) : await _gymDb.Plans.AsNoTracking().ToListAsync(ct);


        //public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        //    => await _gymDb.Plans.FindAsync(id, ct);

        //public async Task<int> AddPlanAsync(Plan plan, CancellationToken ct = default)
        //{
        //    await _gymDb.Plans.AddAsync(plan, ct);
        //    return await _gymDb.SaveChangesAsync(ct);
        //}
        //public async Task<int> UpdatePlanAsync(Plan plan, CancellationToken ct = default)
        //{
        //    _gymDb.Plans.Update(plan);
        //    return await _gymDb.SaveChangesAsync(ct);
        //}

        //public async Task<int> DeletePlanAsync(Plan plan, CancellationToken ct = default)
        //{
        //    _gymDb.Plans.Remove(plan);
        //    return await _gymDb.SaveChangesAsync(ct);
        //}
        public PlanRepository(GymDbContext context) : base(context)
        {
        }
    }
}
