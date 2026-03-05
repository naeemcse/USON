using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Infrastructure.Entities;
using System;

namespace USON.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class NoticeController : Controller
    {
        private readonly INoticeService _noticeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public NoticeController(INoticeService noticeService, UserManager<ApplicationUser> userManager)
        {
            _noticeService = noticeService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var notices = await _noticeService.GetAllNoticesAsync();
            return View(notices);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new NoticeCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NoticeCreateDto model)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User) ?? "admin";
                await _noticeService.CreateAsync(model, userId);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var notice = await _noticeService.GetByIdAsync(id);
            if (notice == null)
                return NotFound();
            var model = new NoticeCreateDto
            {
                Title = notice.Title,
                Content = notice.Content,
                IsActive = notice.IsActive
            };
            ViewBag.NoticeId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, NoticeCreateDto model)
        {
            if (ModelState.IsValid)
            {
                var updated = await _noticeService.UpdateAsync(id, model);
                if (updated)
                    return RedirectToAction(nameof(Index));
            }
            ViewBag.NoticeId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _noticeService.DeleteAsync(id);
            if (deleted)
                return RedirectToAction(nameof(Index));
            return NotFound();
        }
    }
}
