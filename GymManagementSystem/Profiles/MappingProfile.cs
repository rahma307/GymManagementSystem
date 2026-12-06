using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {


            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()))

            .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))

            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuldingNumber}-{src.Address.Street}"))

            .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))

            .ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))

            .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))

            .ForMember(dest => dest.MembershipStatus,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));

        }
    }
}
