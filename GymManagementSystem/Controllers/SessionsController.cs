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
            return View(allSessions.entity);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var allCategories = await _sessionService.GetAllCategoriesAsync(ct);
            var allTrainers = await _sessionService.GetAllTrainersAsync(ct);
            if (!allCategories.isSuccess)
            {
                TempData["ErrorMessage"] = allCategories.message ?? "Please add some categories first";
                return RedirectToAction(nameof(Index));
            }
            if (!allTrainers.isSuccess)
            {
                TempData["ErrorMessage"] = allTrainers.message ?? "Please add some Trainers first";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = allCategories.entity?.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CategoryName });
            ViewBag.Trainers = allTrainers.entity?.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name.ToString() });
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {

                var result = await _sessionService.AddSession(model, ct);
                if (result.isSuccess)
                    TempData["SuccessMessage"] = result.message ?? "Session Added Successfully";
                else
                    TempData["ErrorMessage"] = result.message ?? "Can't add the session now please try again later";

                return RedirectToAction(nameof(Index));

            }
            return View();

        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionById(id, ct);
            if (!session.isSuccess)
            {
                TempData["ErrorMessage"] = session.message ?? "An Error Occurred";
                return RedirectToAction(nameof(Index));
            }
            return View(session.entity);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var sessionToUpdate = await _sessionService.GetSessionToUpdate(id, ct);
            if (!sessionToUpdate.isSuccess)
            {
                TempData["ErrorMessage"] = sessionToUpdate.message ?? "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            var allCategories = await _sessionService.GetAllCategoriesAsync(ct);
            var allTrainers = await _sessionService.GetAllTrainersAsync(ct);
            if (!allCategories.isSuccess || !allTrainers.isSuccess)
            {
                TempData["ErrorMessage"] = allCategories.message ?? allTrainers.message ?? "An Error Ocuared please try again later";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = allCategories.entity?.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CategoryName });
            ViewBag.Trainers = allTrainers.entity?.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name.ToString() });

            return View(sessionToUpdate.entity);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            var sessionToUpdate = await _sessionService.GetSessionToUpdate(id, ct);
            if (!sessionToUpdate.isSuccess)
            {
                TempData["ErrorMessage"] = sessionToUpdate.message ?? "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            if (ModelState.IsValid)
            {
                var isUpdated = await _sessionService.UpdateSession(id, model, ct);
                if (isUpdated.isSuccess)
                    TempData["SucsessMessage"] = isUpdated.message ?? "Session Updated Successfully";
                else
                    TempData["ErorrMessage"] = isUpdated.message ?? "Something wrong happened please try again later";


                return RedirectToAction(nameof(Index));

            }
            var allCategories = await _sessionService.GetAllCategoriesAsync(ct);
            var allTrainers = await _sessionService.GetAllTrainersAsync(ct);
            if (!allCategories.isSuccess || !allTrainers.isSuccess)
            {
                TempData["ErrorMessage"] = allCategories.message ?? allTrainers.message ?? "An error ocuared please try again later";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = allCategories.entity?.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.CategoryName });
            ViewBag.Trainers = allTrainers.entity?.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name.ToString() });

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
            if (!session.isSuccess )
            {
                TempData["ErrorMessage"] = session.message?? "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            var isDeleted = await _sessionService.DeleteSession(id, ct);
            if (isDeleted.isSuccess)
                TempData["SucessMessage"] = isDeleted.message ?? "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = isDeleted.message ?? "An Error Ocuared Please Try Again Later";
            return RedirectToAction(nameof(Index));
        }
    }
}
