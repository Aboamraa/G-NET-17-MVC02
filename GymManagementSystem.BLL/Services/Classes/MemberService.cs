using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.GymManagementAttachments;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Enums;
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
        //private readonly IGenericRepository<Member> _memberRepository;
        //private readonly IGenericRepository<Membership> _membershipRepository;
        //private readonly IGenericRepository<HealthRecord> _healthRecordRepository;
        //private readonly IGenericRepository<Booking> _bookingRepository;

        //public MemberService(IGenericRepository<Member> memberRepository, IGenericRepository<Membership> membershipRepository, IGenericRepository<HealthRecord> healthRecordRepository, IGenericRepository<Booking> bookingRepository)
        //{
        //    _memberRepository = memberRepository;
        //    _membershipRepository = membershipRepository;
        //    _healthRecordRepository = healthRecordRepository;
        //    _bookingRepository = bookingRepository;
        //}
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileAttachmentService _attachmentService;
        //private readonly IMapper _mapper;
        public MemberService(IUnitOfWork unitOfWork, IFileAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _attachmentService = attachmentService;
            //_mapper = mapper;
        }
        public async Task<Result> CreateMemberAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct)
        {
            // unCompleted data

            var email = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Email == createMemberViewModel.Email, ct);
            var phone = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.PhoneNumber == createMemberViewModel.Phone, ct);
            if (email)
                return Result.ValidationError("This email address is already used please enter a unique email address");
            else if (phone)
                return Result.ValidationError("This Phone number is already used\nPlease enter a unique phone number");


            var userPhoto = await _attachmentService.UploadFile(createMemberViewModel.Photo.OpenReadStream(), createMemberViewModel.Photo.FileName, "Members", ct);
            // auto mapper profile done
            var newMember = new Member
            {
                Name = createMemberViewModel.Name,
                Email = createMemberViewModel.Email,
                PhoneNumber = createMemberViewModel.Phone,
                Photo = userPhoto,
                Gender = createMemberViewModel.Gender,
                DateOfBirth = createMemberViewModel.DateOfBirth,
                Address = new Address
                {
                    BuildingNumber = createMemberViewModel.BuildingNumber.ToString(),
                    Street = createMemberViewModel.Street,
                    City = createMemberViewModel.City
                },
                HealthRecord = new HealthRecord
                {
                    Height = createMemberViewModel.HealthRecordViewModel.Height,
                    Weight = createMemberViewModel.HealthRecordViewModel.Weight,
                    BloodType = Enum.Parse<BloodType>(createMemberViewModel.HealthRecordViewModel.BloodType.ToString()),
                    Notes = createMemberViewModel.HealthRecordViewModel.Note
                }

            };
            _unitOfWork.GetRepository<Member>().AddAsync(newMember, ct);
            if (await _unitOfWork.SaveChanges() > 0)
            {
                return Result.Ok();
            }
            else
            {
                /*Have to delete the photo first before return*/
                var result = _attachmentService.DeleteFile("Members", userPhoto ?? "");
                return Result.Fail("An error ocuared please try again later");
            }
        }

        public async Task<Result> DeleteMemberAsync(int id, CancellationToken ct)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member == null)
                return Result.NotFound($"Error Cant find Member with id:{id}");

            var relatedHealthRecord = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(hr => hr.MemberId == id, ct);
            var relatedBookings = await _unitOfWork.GetRepository<Booking>().WhereAsync(b => b.MemberId == id, ct);
            var relatedPlans = await _unitOfWork.GetRepository<Membership>().WhereAsync(m => m.MemberId == id, ct);
            foreach (var booking in relatedBookings)
                _unitOfWork.GetRepository<Booking>().DeleteAsync(booking, ct);

            foreach (var plan in relatedPlans)
                _unitOfWork.GetRepository<Membership>().DeleteAsync(plan, ct);

            if (relatedHealthRecord != null)
                _unitOfWork.GetRepository<HealthRecord>().DeleteAsync(relatedHealthRecord, ct);


            _unitOfWork.GetRepository<Member>().DeleteAsync(member, ct);
            return await _unitOfWork.SaveChanges() > 0 ? Result.Ok($"Member id:{id} deleted successfully") : Result.Fail($"An error ocuared deleting the member with id:{id}\nplease try again later");
        }

        public async Task<Result<IEnumerable<MemberViewModel>>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct);
            if (members == null || members.Count == 0)
                return Result<IEnumerable<MemberViewModel>>.Ok(Enumerable.Empty<MemberViewModel>());
            List<MemberViewModel> memberViewModels = new(members?.Count ?? 0);
            foreach (var member in members!)
            {
                // auto mapper profile created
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
            return Result<IEnumerable<MemberViewModel>>.Ok(memberViewModels);
        }

        public async Task<Result<MemberViewModel?>> GetMemberDetailsAsync(int id, CancellationToken ct)
        {
            //var member = await _memberRepository.GetByIdAsync(id, ct);
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);

            if (member == null)
                return Result<MemberViewModel?>.NotFound($"Cant find member with id:{id}");
            // auto mapper profile done
            var activeMembership = await _unitOfWork.GetRepository<Membership>().FirstOrDefaultAsync(m => m.MemberId == id && m.EndDate > DateTime.UtcNow, ct);
            var memberViewModel = new MemberViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.PhoneNumber,
                Photo = member.Photo,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = member.Address.BuildingNumber + " " + member.Address.Street + ", " + member.Address.City,
                // Missing Plan Name in Membership Model -> As done in the session
                //PlanName = activeMembership?.Plan.Name,
                MembershipStartDate = activeMembership?.CreatedAt.ToString("yyyy-MM-dd"),
                MembershipEndDate = activeMembership?.EndDate.ToString("yyyy-MM-dd")
            };
            return Result<MemberViewModel?>.Ok(memberViewModel);
        }

        public async Task<Result<HealthRecordViewModel?>> GetMemberHealthRecordAsync(int memberId, CancellationToken ct)
        {
            var healthRecord = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(hr => hr.MemberId == memberId);
            if (healthRecord == null)
                return Result<HealthRecordViewModel?>.NotFound($"Cant find health record for member with id:{memberId}");


            var healthRecordViewModel = new HealthRecordViewModel
            {
                Height = healthRecord.Height,
                Weight = healthRecord.Weight,
                BloodType = healthRecord.BloodType.ToString(),
                Note = healthRecord.Notes
            };
            return Result<HealthRecordViewModel?>.Ok(healthRecordViewModel);
        }



        public async Task<Result<MemberToUpdateViewModel>> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member == null)
                return Result<MemberToUpdateViewModel>.NotFound($"Cant find member with id:{id}");

            var memberToUpdateViewModel = new MemberToUpdateViewModel
            {
                BuildingNumber = int.TryParse(member.Address.BuildingNumber, out var buildingNumber) ? buildingNumber : 0,
                City = member.Address.City,
                Street = member.Address.Street,
                Email = member.Email,
                Name = member.Name,
                Phone = member.PhoneNumber,
                Photo = member.Photo
            };
            return Result<MemberToUpdateViewModel>.Ok(memberToUpdateViewModel);
        }
        public async Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel memberToUpdateViewModel, CancellationToken ct)
        {
            bool isValidEmail = false, isValidPhone = false;
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member == null)
                return Result.NotFound($"Cant find the member with id{id}");
            if (member.Email != memberToUpdateViewModel.Email)
                isValidEmail = !await _unitOfWork.GetRepository<Member>().AnyAsync(M => M.Email == memberToUpdateViewModel.Email, ct);

            if (member.PhoneNumber != memberToUpdateViewModel.Phone)
                isValidPhone = !await _unitOfWork.GetRepository<Member>().AnyAsync(M => M.PhoneNumber == memberToUpdateViewModel.Phone, ct);

            //var isNotValidData = await _memberRepository.AnyAsync(M => M.Email == memberToUpdateViewModel.Email || M.PhoneNumber == memberToUpdateViewModel.Phone, ct);
            if (!isValidEmail && !isValidPhone)
                return Result.ValidationError("Email or phone number already exists");
            member.Name = memberToUpdateViewModel.Name ?? member.Name;
            member.Email = memberToUpdateViewModel.Email ?? member.Email;
            member.PhoneNumber = memberToUpdateViewModel.Phone ?? member.PhoneNumber;
            member.Photo = memberToUpdateViewModel.Photo ?? member.Photo;
            member.Address.BuildingNumber = memberToUpdateViewModel.BuildingNumber.ToString();
            member.Address.City = memberToUpdateViewModel.City ?? member.Address.City;
            member.Address.Street = memberToUpdateViewModel.Street ?? member.Address.Street;
            _unitOfWork.GetRepository<Member>().UpdateAsync(member, ct);
            return await _unitOfWork.SaveChanges() > 0 ? Result.Ok("Member Updated Successfully") : Result.Fail($"Unable to update member with id:{id}");

        }
    }
}
