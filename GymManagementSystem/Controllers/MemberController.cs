using GymManagementSystem.Services.Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memebers = await _memberService.GetAllMembersAsync(ct);
            return View(memebers);
        }


        [HttpGet]
        public  async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsWithPlan(id, ct);

            if (memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = "Member Not found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetailsToReturn);

        }

        



    }
}
