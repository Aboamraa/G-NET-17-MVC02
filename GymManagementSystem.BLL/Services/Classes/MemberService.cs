using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        public MemberService(IGenericRepository<Member> memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public Task<bool> CreateMemberAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteMemberAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            List<MemberViewModel> memberViewModels = new List<MemberViewModel>(members?.Count() ?? 0);
            foreach (var member in members)
            {
                var newMemberViewModel = new MemberViewModel
                {
                    Id = member.Id,
                    Name = member.Name,
                    Email = member.Email,
                    Phone = member.PhoneNumber,
                    Photo = member.Photo,
                    Gender = member.Gender.ToString(),
                    //DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                    //Address = member.Address.BuildingNumber + " " + member.Address.Street,
                };
                memberViewModels.Add(newMemberViewModel);
            }
            return memberViewModels;
        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member == null)
                return null;
            var memberViewModel = new MemberViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.PhoneNumber,
                Photo = member.Photo
            };
            return memberViewModel;
        }

        public Task<HealthRecordViewModel> GetMemberHealthRecordAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel memberToUpdateViewModel, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
