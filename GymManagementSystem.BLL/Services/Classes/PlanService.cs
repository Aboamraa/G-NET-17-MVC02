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
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var AllPlans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct);
            if (AllPlans == null || AllPlans.Count == 0)
                return [];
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
            return plans;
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

        public async Task<PlanViewModel?> GetPlanDetailsAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return null;
            return new PlanViewModel()
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            };
        }

        public async Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return null;
            return new PlanToUpdateViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            };
        }

        public async Task<bool?> TogglePlanActivationAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return null;

            plan.IsActive = !plan.IsActive;
            _unitOfWork.GetRepository<Plan>().UpdateAsync(plan, ct);
            return await _unitOfWork.SaveChanges() > 0;
        }

        public async Task<bool> UpdatePlanDetailsAsync(int id, PlanToUpdateViewModel planToUpdate, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return false;

            //plan.Name = planToUpdate.Name;
            plan.Price = planToUpdate.Price;
            plan.DurationDays = planToUpdate.DurationDays;
            plan.Description = planToUpdate.Description;
            //plan.IsActive = planToUpdate.IsActive;

            _unitOfWork.GetRepository<Plan>().UpdateAsync(plan, ct);
            return await _unitOfWork.SaveChanges() > 0;
        }
    }
}
