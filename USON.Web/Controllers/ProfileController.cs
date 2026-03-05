using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Infrastructure.Entities;

namespace USON.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IAlumniService _alumniService;
        private readonly IPhotoService _photoService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(IAlumniService alumniService, IPhotoService photoService, UserManager<ApplicationUser> userManager)
        {
            _alumniService = alumniService;
            _photoService = photoService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            var profile = await _alumniService.GetByIdAsync(userId);
            if (profile == null)
                return NotFound();
            return View(profile);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            var profile = await _alumniService.GetByIdAsync(userId);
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
                CurrentLocation = profile.CurrentLocation
            };
            ViewBag.PhotoPath = profile.PhotoPath;
            ViewBag.UserId = userId;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AlumniUpdateDto model, IFormFile? Photo)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return RedirectToPage("/Account/Login", new { area = "Identity" });

            if (ModelState.IsValid)
            {
                var updated = await _alumniService.UpdateAsync(userId, model);
                if (updated && Photo != null)
                {
                    using var stream = Photo.OpenReadStream();
                    var path = await _photoService.UploadProfilePhotoAsync(userId, stream, Photo.FileName);
                    if (!string.IsNullOrEmpty(path))
                    {
                        var user = await _userManager.FindByIdAsync(userId);
                        if (user != null)
                        {
                            user.PhotoPath = path;
                            await _userManager.UpdateAsync(user);
                        }
                    }
                }
                if (updated)
                    return RedirectToAction(nameof(Index));
            }
            ViewBag.PhotoPath = (await _alumniService.GetByIdAsync(userId))?.PhotoPath;
            ViewBag.UserId = userId;
            return View(model);
        }
    }
}
