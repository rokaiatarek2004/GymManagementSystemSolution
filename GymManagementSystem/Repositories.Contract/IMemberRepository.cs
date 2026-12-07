using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct = default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,DateTime now,  CancellationToken ct = default);
    }
}
