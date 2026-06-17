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
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
        Task<MemberViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct);
        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int id, CancellationToken ct);
        Task<bool> CreateMemberAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct);
        Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct);
        Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel memberToUpdateViewModel, CancellationToken ct);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct);
    }
}
