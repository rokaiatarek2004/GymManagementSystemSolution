using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct=default);

    }
}
