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

            return View(Trainers);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetails(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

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
            if (!isCreated)
            {
                TempData["ErrorMessage"] = "Failed to create trainer.";
                return View(createTrainerViewModel);
            }
            TempData["SuccessMessage"] = "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainerToUpdate = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            return View(trainerToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _trainerService.UpdateTrainerAsync(id, updateTrainerViewModel, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Trainer Updated Successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Trainer Updated Failed";
                }
            }
            return RedirectToAction(nameof(Index));


        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct)
        {

            var isDeleted = await _trainerService.DeleteTrainerAsync(id,ct);
            if (isDeleted)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Error while deleting the trainer\nPlease try again later";
                return RedirectToAction(nameof(Index));
        }

    }
}
