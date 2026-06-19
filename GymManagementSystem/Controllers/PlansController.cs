using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModel.Plans;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Date;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;
        public PlansController(IPlanService planService) => _planService = planService;

        // GET: Plans
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans.entity);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanDetailsAsync(id, ct);
            if (!plan.isSuccess)
            {
                TempData["ErrorMessage"] = plan.message ?? $"Can't find plan with id:{id}";
            }
            //ViewBag.PlanName = plan?.Name ?? "Plan Not Found";
            return View(plan.entity);
        }
        [HttpPost]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var toggle = await _planService.TogglePlanActivationAsync(id, ct);
            if (toggle.isSuccess)
            {
                TempData["SuccessMessage"] = toggle.message ?? $"Plan activation status {(toggle.isSuccess ? "activated" : "deactivated")} successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = toggle.message ?? "Failed to toggle plan activation status.";
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (!plan.isSuccess)
            {
                TempData["ErrorMessage"] = plan.message ?? $"Cant find plan with id: {id}";
                return RedirectToAction(nameof(Index));
            }
            return View(plan.entity);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, PlanToUpdateViewModel planViewModel, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _planService.UpdatePlanDetailsAsync(id, planViewModel, ct);
                if (result.isSuccess)
                {
                    TempData["SuccessMessage"] = result.message ?? "Plan updated successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = result.message ?? "Failed to update plan.";
                }
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
    }
}
