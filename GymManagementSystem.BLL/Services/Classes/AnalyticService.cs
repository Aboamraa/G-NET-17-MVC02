using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.DAL;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class AnalyticService : IAnalyticService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AnalyticService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;


        public async Task<Dictionary<string, int>> GetGymAnalytics(CancellationToken ct)
        {
            var currentTime = DateTime.Now;
            // All members count
            var allMembersCount = await _unitOfWork.GetRepository<Member>().CountAsync(ct: ct);

            // Active members count
            var activeMembersCount = await _unitOfWork.GetRepository<Membership>().CountAsync(MS => MS.EndDate < currentTime && MS.EndDate < currentTime, ct);

            // Trainers count
            var trainersCount = await _unitOfWork.GetRepository<Trainer>().CountAsync(ct: ct);

            // Upcoming sessions
            var upcomingSessionsCount = await _unitOfWork.GetRepository<Session>().CountAsync(S => S.StartTime > currentTime, ct: ct);


            // OnGoing sessions
            var ongoingSessionsCount = await _unitOfWork.GetRepository<Session>().CountAsync(S => S.StartTime <= currentTime && S.EndTime > currentTime, ct: ct);

            // Completed sessions
            var completedSessionsCount = await _unitOfWork.GetRepository<Session>().CountAsync(S => S.StartTime < currentTime, ct: ct);


            return new Dictionary<string, int>
            {
                { "allMembersCount", allMembersCount },
                { "activeMembersCount", activeMembersCount },
                { "trainersCount", trainersCount },
                { "upcomingSessionsCount", upcomingSessionsCount },
                { "ongoingSessionsCount", ongoingSessionsCount },
                { "completedSessionsCount", completedSessionsCount }
            };


        }

    }
}
