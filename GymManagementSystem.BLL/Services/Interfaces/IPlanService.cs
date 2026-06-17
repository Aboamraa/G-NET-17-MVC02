using GymManagementSystem.BLL.ViewModel.Plans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct);
        Task<PlanViewModel?> GetPlanDetailsAsync(int id, CancellationToken ct);
        Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct);

        Task<bool> UpdatePlanDetailsAsync(int id,PlanToUpdateViewModel planToUpdate, CancellationToken ct);
        Task<bool?> TogglePlanActivationAsync(int id, CancellationToken ct);
    }
}
