using Microsoft.AspNetCore.Mvc;
using USON.Application.Interfaces;
using System;

namespace USON.Web.Controllers
{
    public class NoticeController : Controller
    {
        private readonly INoticeService _noticeService;

        public NoticeController(INoticeService noticeService)
        {
            _noticeService = noticeService;
        }

        public async Task<IActionResult> Index()
        {
            var notices = await _noticeService.GetActiveNoticesAsync();
            return View(notices);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var notice = await _noticeService.GetByIdAsync(id);
            if (notice == null)
                return NotFound();
            return View(notice);
        }
    }
}
