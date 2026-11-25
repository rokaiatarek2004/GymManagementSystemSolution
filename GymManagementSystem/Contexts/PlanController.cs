using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Contexts
{
    public class PlanController : Controller
    {
        private GymDbContext dbContex=new GymDbContext();

        public async Task<IActionResult> Index()
        {
            var plans= await dbContex.plans.ToListAsync();
            return View(plans);
        }



        public IActionResult IndexTest()
        {
            return View();
        }
    } 
}
