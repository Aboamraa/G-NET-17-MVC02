using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        Task<Result<IEnumerable<MemberViewModel>>> GetAllMembersAsync(CancellationToken ct);
        Task<Result<MemberViewModel?>> GetMemberDetailsAsync(int id, CancellationToken ct);
        Task<Result<HealthRecordViewModel?>> GetMemberHealthRecordAsync(int id, CancellationToken ct);
        Task<Result> CreateMemberAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct);
        Task<Result<MemberToUpdateViewModel>> GetMemberToUpdateAsync(int id, CancellationToken ct);
        Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel memberToUpdateViewModel, CancellationToken ct);
        Task<Result> DeleteMemberAsync(int id, CancellationToken ct);
    }
}
