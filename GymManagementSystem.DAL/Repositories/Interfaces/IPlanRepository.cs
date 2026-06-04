using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        public Task<List<Plan>> GetAllPlansAsync(CancellationToken ct = default, bool tracking = false);
        public Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        public Task<int> AddPlanAsync(Plan plan, CancellationToken ct = default);
        public Task<int> UpdatePlanAsync(Plan plan, CancellationToken ct = default);
        public Task<int> DeletePlanAsync(Plan plan, CancellationToken ct = default);
    }
}
