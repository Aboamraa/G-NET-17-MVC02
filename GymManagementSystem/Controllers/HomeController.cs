using System.Diagnostics;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticService _analyticService;
        public HomeController(ILogger<HomeController> logger, IAnalyticService analyticService)
        {
            _logger = logger;
            _analyticService = analyticService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var analytics = await _analyticService.GetGymAnalytics(ct);
            return View(analytics);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
