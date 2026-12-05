using GymManagementSystemG01.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemG01.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);

            return View(memberships);
        }
    }
}