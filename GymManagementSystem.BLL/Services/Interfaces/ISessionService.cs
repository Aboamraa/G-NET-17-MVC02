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
        public Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct);
        public Task<SessionViewModel?> GetSessionById(int id, CancellationToken ct);
        public Task<int> AddSession(CreateSessionViewModel session, CancellationToken ct);
        public Task<UpdateSessionViewModel?> GetSessionToUpdate(int id, CancellationToken ct);
        public Task<bool> UpdateSession(int id, UpdateSessionViewModel session, CancellationToken ct);
        public Task<bool> DeleteSession(int id, CancellationToken ct);
        public Task<Trainer?> GetSessionTrainer(int trainerId, CancellationToken ct);
        public Task<Category?> GetSessionCategory(int categoryId, CancellationToken ct);
        public Task<IEnumerable<Category>> GetAllCategoriesAsync(CancellationToken ct);
        public Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct);

    }
}
