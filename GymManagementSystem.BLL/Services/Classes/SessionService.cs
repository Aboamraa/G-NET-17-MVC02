using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModel.Session;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL;
using GymManagementSystem.DAL.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {

        private readonly IUnitOfWork _unitOfWork;
        delegate void SessionDelegate(Session session);
        public SessionService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct)
        {
            var allSessions = await _unitOfWork.GetRepository<Session>().GetAllAsync(ct);
            if (allSessions == null || allSessions.Count == 0)
                return Enumerable.Empty<SessionViewModel>();
            List<SessionViewModel> sessionsViewModel = new(allSessions.Count);
            foreach (var session in allSessions)
            {
                var sessionTrainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(session.TrainerId);
                var sessionCategory = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId);
                var isBooked = await _unitOfWork.GetRepository<Booking>().WhereAsync(B => B.SessionId == session.Id);
                var sessionViewModel = new SessionViewModel()
                {
                    Id = session.Id,
                    Capacity = session.Capacity,
                    StartDate = session.StartTime,
                    EndDate = session.EndTime,
                    Description = session.Description,
                    CategoryName = sessionCategory!.CategoryName,
                    TrainerName = sessionTrainer!.Name,
                    AvailableSlots = session.Capacity - isBooked.Count,

                };
                sessionsViewModel.Add(sessionViewModel);
            }
            return sessionsViewModel;
        }

        public async Task<SessionViewModel?> GetSessionById(int id, CancellationToken ct)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id);
            if (session == null)
                return null;

            var sessionTrainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(session.TrainerId);
            var sessionCategory = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId);
            var isBooked = await _unitOfWork.GetRepository<Booking>().WhereAsync(B => B.SessionId == session.Id);

            var sessionViewModel = new SessionViewModel()
            {
                Id = session.Id,
                Capacity = session.Capacity,
                StartDate = session.StartTime,
                EndDate = session.EndTime,
                Description = session.Description,
                CategoryName = sessionCategory!.CategoryName,
                TrainerName = session.Trainer!.Name,
                AvailableSlots = session.Capacity - isBooked.Count,
            };
            return sessionViewModel;
        }
        public async Task<int> AddSession(CreateSessionViewModel session, CancellationToken ct)
        {
            var sessionCategory = await GetSessionCategory(session.CategoryId, ct);
            if (sessionCategory == null)
                return -1;
            var sessionTrainer = await GetSessionTrainer(session.TrainerId, ct);
            if (sessionTrainer == null)
                return -1;

            if (sessionTrainer.Specialties.ToString() != sessionCategory.CategoryName)
            {
                // trainer deosn't suite the session category
                return -1;
            }
            if (session.StartDate > session.EndDate || session.StartDate < DateTime.Now)
            {
                //invalid date
                return -1;
            }

            var newSession = new Session()
            {
                Capacity = session.Capacity,
                Category = sessionCategory,
                Trainer = sessionTrainer,
                CategoryId = session.CategoryId,
                TrainerId = session.TrainerId,
                Description = session.Description,
                EndTime = session.EndDate,
                StartTime = session.StartDate,
            };


            _unitOfWork.GetRepository<Session>().AddAsync(newSession, ct);
            return await _unitOfWork.SaveChanges();

        }

        public async Task<bool> DeleteSession(int id, CancellationToken ct)
        {
            var sessionToDelete = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id);
            if (sessionToDelete == null || (sessionToDelete.StartTime <= DateTime.Now && sessionToDelete.EndTime >= DateTime.Now)) return false;

            _unitOfWork.GetRepository<Session>().DeleteAsync(sessionToDelete, ct);
            return await _unitOfWork.SaveChanges() > 0;
        }


        public async Task<UpdateSessionViewModel?> GetSessionToUpdate(int id, CancellationToken ct)
        {
            var sessionToUpdate = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, ct);
            if (sessionToUpdate == null)
                return null;
            if (sessionToUpdate.StartTime < DateTime.Now)
            {
                // Cant edit an old session
                return null;
            }
            var sessionViewModel = new UpdateSessionViewModel()
            {
                Description = sessionToUpdate.Description,
                TrainerId = sessionToUpdate.TrainerId,
                StartDate = sessionToUpdate.StartTime,
                EndDate = sessionToUpdate.EndTime
            };
            return sessionViewModel;

        }

        public async Task<bool> UpdateSession(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, ct);

            if (session == null) return false;


            session.Description = model.Description;
            session.TrainerId = model.TrainerId;
            session.StartTime = model.StartDate;
            session.EndTime = model.EndDate;


            _unitOfWork.GetRepository<Session>().UpdateAsync(session, ct);
            return await _unitOfWork.SaveChanges() > 0;

        }

        public async Task<Trainer?> GetSessionTrainer(int trainerId, CancellationToken ct)
            => await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);

        public async Task<Category?> GetSessionCategory(int categoryId, CancellationToken ct)
            => await _unitOfWork.GetRepository<Category>().GetByIdAsync(categoryId, ct);

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(CancellationToken ct)
            => await _unitOfWork.GetRepository<Category>().GetAllAsync(ct);
        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct)
            => await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct);
    }
}
