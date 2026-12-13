using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    

    public class MemberReposittory :GenericRepository<Member>, IMemberRepository
    {
       

        public MemberReposittory(GymDbContext dbcontext):base(dbcontext)
        {
            
        }

       

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking()
                .Include(m=>m.MemberSubscriptions
                .Where(ms=>ms.EndDate>now)
                .OrderBy(ms=>ms.StartDate)
                .Take(1))
                .ThenInclude(ms=>ms.Plan)
                .FirstOrDefaultAsync(m=>m.Id == id, ct);
        }

       
    }
}
