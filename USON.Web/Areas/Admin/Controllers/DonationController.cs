using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Infrastructure.Entities;

namespace USON.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DonationController : Controller
    {
        private readonly IDonationService _donationService;
        private readonly IAlumniService _alumniService;

        public DonationController(IDonationService donationService, IAlumniService alumniService)
        {
            _donationService = donationService;
            _alumniService = alumniService;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            var result = await _donationService.GetPagedAsync(page, pageSize);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var users = await _alumniService.GetPagedAsync(new AlumniFilterDto { Page = 1, PageSize = 500 });
            ViewBag.Users = users.Items;
            return View(new DonationCreateDto { DonatedAt = DateTime.UtcNow });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonationCreateDto model)
        {
            if (ModelState.IsValid)
            {
                await _donationService.CreateAsync(model);
                return RedirectToAction(nameof(Index));
            }
            var users = await _alumniService.GetPagedAsync(new AlumniFilterDto { Page = 1, PageSize = 500 });
            ViewBag.Users = users.Items;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _donationService.DeleteAsync(id);
            if (deleted)
                return RedirectToAction(nameof(Index));
            return NotFound();
        }
    }
}
