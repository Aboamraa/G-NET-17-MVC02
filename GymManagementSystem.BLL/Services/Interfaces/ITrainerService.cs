using GymManagementSystem.BLL.Common;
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
        Task<Result<IEnumerable<TrainerViewModel>>> GetAllTrainersAsync(CancellationToken ct);
        Task<Result<TrainerDetailsViewModel>> GetTrainerDetails(int id, CancellationToken ct);
        Task<Result> CreateTrainerAsync(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct);
        Task<Result<UpdateTrainerViewModel>> GetTrainerToUpdateAsync(int id, CancellationToken ct);
        Task<Result> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct);
        Task<Result> DeleteTrainerAsync(int id, CancellationToken ct);
    }
}
