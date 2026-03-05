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
    public class UserController : Controller
    {
        private readonly IAlumniService _alumniService;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(IAlumniService alumniService, UserManager<ApplicationUser> userManager)
        {
            _alumniService = alumniService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(AlumniFilterDto? filter = null)
        {
            filter ??= new AlumniFilterDto { Page = 1, PageSize = 20 };
            if (filter.Page < 1) filter.Page = 1;
            var result = await _alumniService.GetPagedAsync(filter);
            ViewBag.Filter = filter;
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AlumniCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlumniCreateDto model)
        {
            if (ModelState.IsValid)
            {
                model.Role = model.Role ?? "Alumni";
                var created = await _alumniService.CreateAsync(model);
                if (created != null)
                    return RedirectToAction(nameof(Index));
                ModelState.AddModelError("", "Failed to create user. Email may already exist.");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var profile = await _alumniService.GetByIdAsync(id);
            if (profile == null)
                return NotFound();
            var model = new AlumniUpdateDto
            {
                Name = profile.Name,
                Email = profile.Email,
                Mobile = profile.Mobile,
                UniversityName = profile.UniversityName,
                Session = profile.Session,
                DepartmentName = profile.DepartmentName,
                SchoolName = profile.SchoolName,
                SSCPassingYear = profile.SSCPassingYear,
                CollegeName = profile.CollegeName,
                HSCPassingYear = profile.HSCPassingYear,
                UnionName = profile.UnionName,
                WordNo = profile.WordNo,
                VillageName = profile.VillageName,
                Address = profile.Address,
                Occupation = profile.Occupation,
                CurrentLocation = profile.CurrentLocation,
                Role = profile.Role
            };
            ViewBag.UserId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, AlumniUpdateDto model)
        {
            if (ModelState.IsValid)
            {
                var updated = await _alumniService.UpdateAsync(id, model);
                if (updated)
                    return RedirectToAction(nameof(Index));
            }
            ViewBag.UserId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var deleted = await _alumniService.DeleteAsync(id);
            if (deleted)
                return RedirectToAction(nameof(Index));
            return NotFound();
        }
    }
}
