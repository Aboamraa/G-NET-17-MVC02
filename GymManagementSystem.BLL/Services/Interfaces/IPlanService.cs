using GymManagementSystem.BLL.Common;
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
        Task<Result<IEnumerable<PlanViewModel>>> GetAllPlansAsync(CancellationToken ct);
        Task<Result<PlanViewModel>> GetPlanDetailsAsync(int id, CancellationToken ct);
        Task<Result<PlanToUpdateViewModel>> GetPlanToUpdateAsync(int id, CancellationToken ct);

        Task<Result> UpdatePlanDetailsAsync(int id, PlanToUpdateViewModel planToUpdate, CancellationToken ct);
        Task<Result> TogglePlanActivationAsync(int id, CancellationToken ct);
    }
}
