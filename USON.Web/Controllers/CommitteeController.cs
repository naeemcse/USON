using Microsoft.AspNetCore.Mvc;
using USON.Application.Interfaces;

namespace USON.Web.Controllers
{
    public class CommitteeController : Controller
    {
        private readonly ICommitteeService _committeeService;

        public CommitteeController(ICommitteeService committeeService)
        {
            _committeeService = committeeService;
        }

        public async Task<IActionResult> Index()
        {
            var members = await _committeeService.GetActiveCommitteeAsync();
            return View(members);
        }
    }
}
