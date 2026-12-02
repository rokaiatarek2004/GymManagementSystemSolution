using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace GymManagementSystem.Contexts
{
    public class PlanController : Controller
    {
  
        private readonly IPlanService _planService;

        // private GymDbContext dbContex=new GymDbContext();

        // private PlanRepository planRepository=new PlanRepository();
        // private IPlanRepository planRepository = new PlanRepository();


        public PlanController(IPlanService planService)
        {
           
            _planService = planService;
        }

       



        public async Task<IActionResult> Index(CancellationToken ct)
        {
           // var plans= await dbContex. plans.AsNoTracking().ToListAsync();

           var plansViewModels=await _planService.GetAllPlansAsync(ct);
            return View(plansViewModels);

        }

        #region

        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
           
            var planToUpdate = await _planService.GetPlanToUpdateAsync(id,ct);
            if(planToUpdate is null)
            {
                TempData["ErrorMessage"] = "this plan cannot be updated";
                return RedirectToAction(nameof(Index));
            }

            return View(planToUpdate);


        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                
                return View(UpdatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Updated Succesfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("","Plan cannot be updated successfully");
                return View(UpdatedPlan);
            }



        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id,ct);
            if (result)
            
                TempData["successMessage"] = "plan activity changed";
                
        

            else
            
                TempData["ErrorMessage"] = "failed to change activity of plan";

            return RedirectToAction(nameof(Index));

        }
        public IActionResult IndexTest()
        {
            return View();
        }
    } 
}
