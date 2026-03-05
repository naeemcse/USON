using Microsoft.AspNetCore.Mvc;
using USON.Application.Interfaces;

namespace USON.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly INoticeService _noticeService;
        private readonly IProgramPhotoService _programPhotoService;

        public HomeController(ILogger<HomeController> logger, INoticeService noticeService, IProgramPhotoService programPhotoService)
        {
            _logger = logger;
            _noticeService = noticeService;
            _programPhotoService = programPhotoService;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Visited Home Page at {Time}", DateTime.UtcNow);
            ViewBag.Notices = await _noticeService.GetActiveNoticesAsync();
            ViewBag.ProgramPhotos = await _programPhotoService.GetActivePhotosAsync();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
