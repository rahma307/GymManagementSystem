using GymManagementSystem.Service.Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService){
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult>Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]

        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct)
        {

            var memberDetailsToRetrun = await _memberService.GetMemberDetailsWIthPlanAsync(id,ct);

            if (memberDetailsToRetrun is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetailsToRetrun);
        }



    }
}
