using GymManagementSystem.BLL.ViewModel.Trainers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct);
        Task<TrainerDetailsViewModel?> GetTrainerDetails(int id, CancellationToken ct);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct);
        Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct);
        Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct);
    }
}
