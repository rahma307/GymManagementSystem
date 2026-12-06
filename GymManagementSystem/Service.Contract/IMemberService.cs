using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Service.Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsWIthPlanAsync(int id, CancellationToken ct = default);

    }
}
