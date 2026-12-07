using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    

    public class MemberReposittory : IMemberRepository
    {
        private readonly GymDbContext _dbcontext;

        public MemberReposittory(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default)
        {
           return await _dbcontext.Members.AsNoTracking()
                .Include(m=>m.MemberSubscriptions
                .Where(ms=>ms.EndDate>now)
                .OrderBy(ms=>ms.StartDate)
                .Take(1))
                .ThenInclude(ms=>ms.Plan)
                .FirstOrDefaultAsync(m=>m.Id == id, ct);
        }
    }
}
