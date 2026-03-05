using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using USON.Application.DTOs;
using USON.Application.Interfaces;

namespace USON.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CommitteeController : Controller
    {
        private readonly ICommitteeService _committeeService;
        private readonly IAlumniService _alumniService;

        public CommitteeController(ICommitteeService committeeService, IAlumniService alumniService)
        {
            _committeeService = committeeService;
            _alumniService = alumniService;
        }

        public async Task<IActionResult> Index()
        {
            var members = await _committeeService.GetAllAsync();
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var users = await _alumniService.GetPagedAsync(new AlumniFilterDto { Page = 1, PageSize = 500 });
            ViewBag.Users = users.Items;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(string userId, string role, int displayOrder = 0)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(role))
            {
                TempData["Error"] = "User and role are required.";
                return RedirectToAction(nameof(Add));
            }
            await _committeeService.AddAsync(userId, role, displayOrder);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(Guid id)
        {
            var removed = await _committeeService.RemoveAsync(id);
            if (removed)
                return RedirectToAction(nameof(Index));
            return NotFound();
        }
    }
}
