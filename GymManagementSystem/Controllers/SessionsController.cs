using GymManagementSystem.BLL.Services.Classes;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModel.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var allSessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(allSessions);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var allCategories = await _sessionService.GetAllCategoriesAsync(ct);
            var allTrainers = await _sessionService.GetAllTrainersAsync(ct);
            ViewBag.Categories = allCategories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CategoryName });
            ViewBag.Trainers = allTrainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name.ToString() });
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {

                var result = await _sessionService.AddSession(model, ct);
                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Session Added Successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Can't add the session now please try again later";
                }
                return RedirectToAction(nameof(Index));

            }
            return View();

        }

        public async Task<IActionResult>Details(int id,CancellationToken ct)
        {
            var session = await _sessionService.GetSessionById(id, ct);
            return View(session);
        }
        
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var sessionToUpdate = await _sessionService.GetSessionToUpdate(id, ct);
            if (sessionToUpdate == null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            var allCategories = await _sessionService.GetAllCategoriesAsync(ct);
            var allTrainers = await _sessionService.GetAllTrainersAsync(ct);
            ViewBag.Categories = allCategories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CategoryName });
            ViewBag.Trainers = allTrainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name.ToString() });

            return View(sessionToUpdate);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            var sessionToUpdate = _sessionService.GetSessionToUpdate(id, ct);
            if (sessionToUpdate == null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            if (ModelState.IsValid)
            {
                var isUpdated = await _sessionService.UpdateSession(id, model, ct);
                if (isUpdated)

                    TempData["SucsessMessage"] = "Session Updated Successfully";
                else
                    TempData["ErorrMessage"] = "Something wrong happended please try again later";


                return RedirectToAction(nameof(Index));

            }
            var allCategories = await _sessionService.GetAllCategoriesAsync(ct);
            var allTrainers = await _sessionService.GetAllTrainersAsync(ct);
            ViewBag.Categories = allCategories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CategoryName });
            ViewBag.Trainers = allTrainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name.ToString() });

            return View(model);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionById(id, ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            var isDeleted = await _sessionService.DeleteSession(id, ct);
            if (isDeleted)
                TempData["SucessMessage"] = "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = "An Error Ocuared Please Try Again Later";
            return RedirectToAction(nameof(Index));
        }
    }
}
