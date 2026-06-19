using GymManagementSystem.BLL.Common;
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

        public async Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken ct)
        {
            var allSessions = await _unitOfWork.GetRepository<Session>().GetAllAsync(ct);
            if (allSessions == null || allSessions.Count == 0)
                return Result<IEnumerable<SessionViewModel>>.Ok(Enumerable.Empty<SessionViewModel>(), "Try to add more sessions");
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
            return Result<IEnumerable<SessionViewModel>>.Ok(sessionsViewModel);
        }

        public async Task<Result<SessionViewModel>> GetSessionById(int id, CancellationToken ct)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id);
            if (session == null)
                return Result<SessionViewModel>.NotFound($"Cant find session with id:{id}");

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
            return Result<SessionViewModel>.Ok(sessionViewModel);
        }
        public async Task<Result> AddSession(CreateSessionViewModel session, CancellationToken ct)
        {
            var sessionCategory = await GetSessionCategory(session.CategoryId, ct);
            if (sessionCategory == null)
                return Result.ValidationError($"Cant find session category for the session");
            var sessionTrainer = await GetSessionTrainer(session.TrainerId, ct);
            if (sessionTrainer == null)
                return Result.ValidationError($"Cant find trainer for the session");


            if (sessionTrainer.Specialties.ToString() != sessionCategory.CategoryName)
            {
                // trainer doesn't suite the session category
                return Result.ValidationError("Trainer Specialties doesn't match the session");
            }
            if (session.StartDate > session.EndDate || session.StartDate < DateTime.Now)
            {
                //invalid date
                return Result.ValidationError("start date has to be in the future and before the end date");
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
            return await _unitOfWork.SaveChanges() > 0 ? Result.Ok() : Result.Fail("Unexpected error occurred please try again later");

        }

        public async Task<Result> DeleteSession(int id, CancellationToken ct)
        {
            var sessionToDelete = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id);
            if (sessionToDelete == null) return Result.NotFound($"cant find session with id:{id}");
            if (sessionToDelete.Capacity > 25) return Result.ValidationError("session capacity has to be between 1 and 25");
            if ((sessionToDelete.StartTime <= DateTime.Now && sessionToDelete.EndTime >= DateTime.Now)) return Result.ValidationError("cant delete and upcoming or ongoing session");
            _unitOfWork.GetRepository<Session>().DeleteAsync(sessionToDelete, ct);
            return await _unitOfWork.SaveChanges() > 0 ? Result.Ok("session deleted successfully") : Result.Fail("Error while deleting the session please try again later");
        }


        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int id, CancellationToken ct)
        {
            var sessionToUpdate = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, ct);
            if (sessionToUpdate == null)
                return Result<UpdateSessionViewModel>.NotFound($"Cant find session with id:{id}");
            if (sessionToUpdate.StartTime < DateTime.Now)
            {
                // Cant edit an old session
                return Result<UpdateSessionViewModel>.Fail("cant edit ended session");
            }
            var sessionViewModel = new UpdateSessionViewModel()
            {
                Description = sessionToUpdate.Description,
                TrainerId = sessionToUpdate.TrainerId,
                StartDate = sessionToUpdate.StartTime,
                EndDate = sessionToUpdate.EndTime
            };
            return Result<UpdateSessionViewModel>.Ok(sessionViewModel);

        }

        public async Task<Result> UpdateSession(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, ct);

            if (session == null) return Result.NotFound($"Cant find the Session with id:{id}");


            session.Description = model.Description;
            session.TrainerId = model.TrainerId;
            session.StartTime = model.StartDate;
            session.EndTime = model.EndDate;


            _unitOfWork.GetRepository<Session>().UpdateAsync(session, ct);
            return await _unitOfWork.SaveChanges() > 0 ? Result.Ok("Session updated successfully") : Result.Fail("Unexpected error occurred");

        }

        public async Task<Trainer?> GetSessionTrainer(int trainerId, CancellationToken ct)
            => await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);

        public async Task<Category?> GetSessionCategory(int categoryId, CancellationToken ct)
            => await _unitOfWork.GetRepository<Category>().GetByIdAsync(categoryId, ct);

        public async Task<Result<IEnumerable<Category>>> GetAllCategoriesAsync(CancellationToken ct)
            => Result<IEnumerable<Category>>.Ok(await _unitOfWork.GetRepository<Category>().GetAllAsync(ct));
        public async Task<Result<IEnumerable<Trainer>>> GetAllTrainersAsync(CancellationToken ct)
            => Result<IEnumerable<Trainer>>.Ok(await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct));
    }
}
