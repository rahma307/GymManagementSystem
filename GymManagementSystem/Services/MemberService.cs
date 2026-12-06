using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            //return members.Select(m => new MemberViewModel()
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()

            //});

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
            

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWIthPlanAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpComingMemberShipAsync(id, now, ct);

            if (member is null)
                return null;
            return _mapper.Map<MemberDetailsViewModel>(member);
            //var memberDetailsToReturn = new MemberDetailsViewModel()
            //{
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuldingNumber}-{member.Address.Street}",
            //    PlanName = member.MemberSubscriptions.FirstOrDefault()?.Paln?.Name,
            //    MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.Status



            //};
            //return memberDetailsToReturn;
        }
    }
}
