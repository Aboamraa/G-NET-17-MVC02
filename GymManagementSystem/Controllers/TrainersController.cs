using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModel.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Trainers = await _trainerService.GetAllTrainersAsync(ct);

            return View(Trainers.entity);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetails(id, ct);
            if (!trainer.isSuccess)
            {
                TempData["ErrorMessage"] = trainer.message ?? "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer.entity);

        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(createTrainerViewModel);
            }
            var isCreated = await _trainerService.CreateTrainerAsync(createTrainerViewModel, ct);
            if (!isCreated.isSuccess)
            {
                TempData["ErrorMessage"] = isCreated.message ?? "Failed to create trainer.";
                return View(createTrainerViewModel);
            }
            TempData["SuccessMessage"] = isCreated.message ?? "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainerToUpdate = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (!trainerToUpdate.isSuccess)
            {
                TempData["ErrorMessage"] = trainerToUpdate.message ?? "An Error ocuared please try again later";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerToUpdate.entity);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _trainerService.UpdateTrainerAsync(id, updateTrainerViewModel, ct);

                if (result.isSuccess)
                {
                    TempData["SuccessMessage"] = result.message ?? "Trainer Updated Successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = result.message ?? "Trainer Updated Failed";
                }
            }
            return RedirectToAction(nameof(Index));


        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetails(id, ct);
            if (!trainer.isSuccess)
            {
                TempData["ErrorMessage"] = trainer.message ?? "An Error Ocuared while deleting the trainer please try again later";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {

            var isDeleted = await _trainerService.DeleteTrainerAsync(id, ct);
            if (isDeleted.isSuccess)
                TempData["SuccessMessage"] = isDeleted.message ?? "Trainer Deleted Successfully";
            else
                TempData["ErrorMessage"] = isDeleted.message ?? "Error while deleting the trainer\nPlease try again later";
            return RedirectToAction(nameof(Index));
        }

    }
}
