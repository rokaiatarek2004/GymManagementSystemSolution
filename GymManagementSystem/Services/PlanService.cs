using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            var PlansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });

            return PlansViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || ! plan.IsActive)
            return null;



            

            if (await HasCurrentActiveMemberShipAsync(id,ct))
            return null;


            var planToUpdate = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };
            return planToUpdate;
        }

      

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null ||! plan.IsActive)
                return false;



           

            if (await HasCurrentActiveMemberShipAsync(id,ct))
            return false;

            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;

            plan.UpdatedAt = DateTime.Now;


            var result = await _planRepository.UpdatedAsync(ct) > 0;
            return result;

        }
        public async Task<bool> ToggleActivationAsync(int planid, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(planid, ct);
            if (plan is null || (plan.IsActive && await HasCurrentActiveMemberShipAsync(planid, ct)))
            return false;


            plan.IsActive = !plan.IsActive;

            plan.UpdatedAt= DateTime.Now;

            return await _planRepository.UpdatedAsync(ct) > 0;
            
        }

        private async Task<bool>HasCurrentActiveMemberShipAsync(int id,CancellationToken ct)
        {
            var hasActiveMemberships = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            return hasActiveMemberships;
        }
    }
}
 