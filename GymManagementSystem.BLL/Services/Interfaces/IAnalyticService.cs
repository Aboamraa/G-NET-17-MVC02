using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IAnalyticService
    {
        public Task<Dictionary<string, int>> GetGymAnalytics(CancellationToken ct);
    }
}
