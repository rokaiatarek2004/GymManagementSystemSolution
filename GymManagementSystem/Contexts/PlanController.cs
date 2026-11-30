using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Contexts
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        // private GymDbContext dbContex=new GymDbContext();

        // private PlanRepository planRepository=new PlanRepository();
        // private IPlanRepository planRepository = new PlanRepository();


        public PlanController(IPlanRepository planRepository,IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

       



        public async Task<IActionResult> Index(CancellationToken ct)
        {
           // var plans= await dbContex. plans.AsNoTracking().ToListAsync();

            var plans = await _planRepository.GetAllAsync();
            return View(plans);

        }

        #region

        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || plan.IsActive)
            {
                TempData["asrrorMassage"] = "this plan cannot be updated because either not active or not found";
                return RedirectToAction(nameof(Index));
            }



            var hasActiveMemberships = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now ,ct);

            if(hasActiveMemberships)
            {
                TempData["asrrorMassage"] = "this plan cannot be edited because it has active membership";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);


        }

        public IActionResult IndexTest()
        {
            return View();
        }
    } 
}
