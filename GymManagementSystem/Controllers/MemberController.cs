using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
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


        [HttpGet]
        public IActionResult Create() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(CreateMemberViewModel model, CancellationToken cancellationToken)
        {
            if(!ModelState.IsValid)
            return View(model);

            var result = await _memberService.CreateMemberAsync(model,cancellationToken);


            if(!result)
            {

                ModelState.AddModelError("", "cannot create member");

                return View((model));

            }

            TempData["successmessage"] = "member created successfully";
            return RedirectToAction(nameof(Index));

        }




        [HttpGet]

        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdate(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }


            return View(member);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Member Cannot be edited");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Edited Succesfully";

            return RedirectToAction(nameof(Index));
        }



        [HttpGet]

        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var member= await _memberService.GetMemberDetailsWithPlan(id, ct);

            if(member is null)
            {
                TempData["ErroeMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);

            if (!result)
                TempData["ErrorMessage"] = "Failed to Delete Member";
            else
                TempData["SuccessMessage"] = "Succesfully Deleted Member";

            return RedirectToAction(nameof(Index));
        }
    }
}
