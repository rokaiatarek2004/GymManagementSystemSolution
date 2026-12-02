using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        // private GymDbContext dbContext=new GymDbContext();
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)

        {
            var plans = await  _dbContext.plans.AsNoTracking().ToListAsync(ct);

            return plans;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.plans.FindAsync([id], ct);
        }

        public async Task<int> UpdatedAsync(CancellationToken ct)
        {
          try
            {
                return await _dbContext.SaveChangesAsync() ;
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
