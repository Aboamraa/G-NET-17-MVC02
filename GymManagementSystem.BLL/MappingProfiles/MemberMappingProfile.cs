using AutoMapper;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.MappingProfiles
{
    public class MemberMappingProfile : Profile
    {
        public MemberMappingProfile()
        {

            CreateMap<CreateMemberViewModel, Member>()
            // 1. Fully matching properties map automatically: Name, Email, Gender, DateOfBirth

            // 2. Map Phone to PhoneNumber
            .ForMember(d => d.PhoneNumber,
                       o => o.MapFrom(s => s.Phone))

            // 3. Construct and map the nested Address object
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber.ToString(),
                Street = s.Street,
                City = s.City
            }))

            // 4. Construct and map the nested HealthRecord object from HealthRecordViewModel
            .ForMember(d => d.HealthRecord, o => o.MapFrom(s => s.HealthRecordViewModel != null ? new HealthRecord
            {
                Height = s.HealthRecordViewModel.Height,
                Weight = s.HealthRecordViewModel.Weight,
                BloodType = Enum.Parse<BloodType>(s.HealthRecordViewModel.BloodType.ToString()),
                Notes = s.HealthRecordViewModel.Note
            } : null))

            // 5. Ignore collection properties on initial creation
            .ForMember(d => d.Memberships, o => o.Ignore())
            .ForMember(d => d.Bookings, o => o.Ignore());



            //*************************************************************************//

            CreateMap<Member, MemberViewModel>()
            // 1. Fully matching properties map automatically: Id, Name, Email, Photo

            // 2. Map PhoneNumber from your domain model to Phone in your ViewModel
            .ForMember(d => d.Phone,
                       o => o.MapFrom(s => s.PhoneNumber))

            // 3. Convert the Gender enum to its string representation
            .ForMember(d => d.Gender,
                       o => o.MapFrom(s => s.Gender.ToString()));

            //******************************************************************************//
            CreateMap<Member, MemberViewModel>()
                // 1. Automatic matching: Id, Name, Email, Photo

                // 2. Map standard properties
                .ForMember(d => d.Phone,
                           o => o.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.Gender,
                           o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.DateOfBirth,
                           o => o.MapFrom(s => s.DateOfBirth.ToString("yyyy-MM-dd")))
                .ForMember(d => d.Address,
                           o => o.MapFrom(s => s.Address != null
                               ? $"{s.Address.BuildingNumber} {s.Address.Street}, {s.Address.City}"
                               : string.Empty))

                // 3. Explicitly ignore membership fields here so they don't get accidentally overwritten with nulls
                .ForMember(d => d.PlanName, o => o.Ignore())
                .ForMember(d => d.MembershipStartDate, o => o.Ignore())
                .ForMember(d => d.MembershipEndDate, o => o.Ignore());

            // 4. Map from the separate Membership model to the same MemberViewModel
            CreateMap<Membership, MemberViewModel>()
                // Map the dates explicitly to string format
                .ForMember(d => d.MembershipStartDate,
                           o => o.MapFrom(s => s.CreatedAt.ToString("yyyy-MM-dd")))
                .ForMember(d => d.MembershipEndDate,
                           o => o.MapFrom(s => s.EndDate.ToString("yyyy-MM-dd")));
            // PlanName is commented out just like your original code snippet
            // .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name))

            // Ignore everything else so it doesn't wipe out the Member properties


            //***************************************************************************************//

            CreateMap<HealthRecord, HealthRecordViewModel>()
            // 1. Height and Weight map completely automatically by name matching

            // 2. Map the BloodType enum to its string representation
            .ForMember(d => d.BloodType,
                       o => o.MapFrom(s => s.BloodType.ToString()))

            // 3. Map Notes (Domain) to Note (ViewModel) because the names don't match
            .ForMember(d => d.Note,
                       o => o.MapFrom(s => s.Notes));

            //********************************************************************************************//
        }
    }
}
