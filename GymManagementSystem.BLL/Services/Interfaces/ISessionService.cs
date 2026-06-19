using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.ViewModel.Session;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        public Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken ct);
        public Task<Result<SessionViewModel>> GetSessionById(int id, CancellationToken ct);
        public Task<Result> AddSession(CreateSessionViewModel session, CancellationToken ct);
        public Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int id, CancellationToken ct);
        public Task<Result> UpdateSession(int id, UpdateSessionViewModel session, CancellationToken ct);
        public Task<Result> DeleteSession(int id, CancellationToken ct);
        public Task<Trainer?> GetSessionTrainer(int trainerId, CancellationToken ct);
        public Task<Category?> GetSessionCategory(int categoryId, CancellationToken ct);
        public Task<Result<IEnumerable<Category>>> GetAllCategoriesAsync(CancellationToken ct);
        public Task<Result<IEnumerable<Trainer>>> GetAllTrainersAsync(CancellationToken ct);

    }
}
