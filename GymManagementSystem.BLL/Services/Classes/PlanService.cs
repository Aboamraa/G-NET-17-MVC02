using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModel.Plans;
using GymManagementSystem.DAL;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        //private readonly IGenericRepository<Plan> _planRepository;

        //public PlanService(IGenericRepository<Plan> planRepository)
        //{
        //    _planRepository = planRepository;
        //}
        private readonly IUnitOfWork _unitOfWork;
        public PlanService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
        public async Task<Result<IEnumerable<PlanViewModel>>> GetAllPlansAsync(CancellationToken ct)
        {
            var AllPlans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct);
            if (AllPlans == null || AllPlans.Count == 0)
                return Result<IEnumerable<PlanViewModel>>.Ok([], "No Plans Found Please add some new plans");
            List<PlanViewModel> plans = new(AllPlans.Count);
            foreach (var p in AllPlans)
            {
                plans.Add(new PlanViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    DurationDays = p.DurationDays,
                    Description = p.Description,
                    IsActive = p.IsActive
                });
            }
            return Result<IEnumerable<PlanViewModel>>.Ok(plans);
            //return [.. AllPlans.Select(p => new PlanViewModel
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Price = p.Price,
            //    DurationDays = p.DurationDays,
            //    Description = p.Description,
            //    IsActive = p.IsActive
            //})];
        }

        public async Task<Result<PlanViewModel>> GetPlanDetailsAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return Result<PlanViewModel>.NotFound($"Cant find plan with id:{id}");
            return Result<PlanViewModel>.Ok(new PlanViewModel()
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            });
        }

        public async Task<Result<PlanToUpdateViewModel>> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return Result<PlanToUpdateViewModel>.NotFound($"Cant find plan with id:{id}");
            return Result<PlanToUpdateViewModel>.Ok(new PlanToUpdateViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            });
        }

        public async Task<Result> TogglePlanActivationAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return Result.NotFound($"Cant find plan with id:{id}");

            plan.IsActive = !plan.IsActive;
            _unitOfWork.GetRepository<Plan>().UpdateAsync(plan, ct);
            return await _unitOfWork.SaveChanges() > 0 ? Result.Ok(plan.IsActive ? $"Plan Activated" : $"Plan Deactivated") : Result.Fail("An Error Ocuared\nplease try again later");
        }

        public async Task<Result> UpdatePlanDetailsAsync(int id, PlanToUpdateViewModel planToUpdate, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return Result.NotFound($"Cant find plan with id:{id}");

            //plan.Name = planToUpdate.Name;
            plan.Price = planToUpdate.Price;
            plan.DurationDays = planToUpdate.DurationDays;
            plan.Description = planToUpdate.Description;
            //plan.IsActive = planToUpdate.IsActive;

            _unitOfWork.GetRepository<Plan>().UpdateAsync(plan, ct);
            return await _unitOfWork.SaveChanges() > 0 ? Result.Ok("Plan Details Updated Successfully") : Result.Fail("An Error Ocuared\nplease try again later");
        }
    }
}
