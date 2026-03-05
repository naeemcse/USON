using Microsoft.AspNetCore.Mvc;
using USON.Application.Interfaces;

namespace USON.Web.Controllers
{
    public class DonationController : Controller
    {
        private readonly IDonationService _donationService;

        public DonationController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            var result = await _donationService.GetPagedAsync(page, pageSize);
            return View(result);
        }
    }
}
