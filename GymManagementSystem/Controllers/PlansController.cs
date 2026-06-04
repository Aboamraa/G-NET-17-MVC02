using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Date;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;
        public PlansController(IPlanRepository planRepository) => _planRepository = planRepository;
        
        // GET: Plans
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllPlansAsync();
            return View(plans);
        }
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);
            return View(plan);
        }
    }
}
