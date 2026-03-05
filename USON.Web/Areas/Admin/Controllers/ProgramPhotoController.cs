using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using USON.Application.Interfaces;

namespace USON.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProgramPhotoController : Controller
    {
        private readonly IProgramPhotoService _programPhotoService;
        private readonly IPhotoService _photoService;

        public ProgramPhotoController(IProgramPhotoService programPhotoService, IPhotoService photoService)
        {
            _programPhotoService = programPhotoService;
            _photoService = photoService;
        }

        public async Task<IActionResult> Index()
        {
            var photos = await _programPhotoService.GetAllAsync();
            return View(photos);
        }

        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file, string title, int displayOrder = 0)
        {
            if (file == null || string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] = "File and title are required.";
                return RedirectToAction(nameof(Upload));
            }
            using var stream = file.OpenReadStream();
            var path = await _photoService.UploadProgramPhotoAsync(stream, file.FileName, title);
            if (!string.IsNullOrEmpty(path))
            {
                await _programPhotoService.AddAsync(path, title, displayOrder);
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "Failed to upload. Allowed: jpg, png, webp.";
            return RedirectToAction(nameof(Upload));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _programPhotoService.DeleteAsync(id);
            if (deleted)
                return RedirectToAction(nameof(Index));
            return NotFound();
        }
    }
}
