using Microsoft.AspNetCore.Mvc;
using USON.Application.DTOs;
using USON.Application.Interfaces;

namespace USON.Web.Controllers
{
    public class AlumniController : Controller
    {
        private readonly IAlumniService _alumniService;

        public AlumniController(IAlumniService alumniService)
        {
            _alumniService = alumniService;
        }

        public async Task<IActionResult> Index(AlumniFilterDto? filter = null)
        {
            filter ??= new AlumniFilterDto { Page = 1, PageSize = 12 };
            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize < 1) filter.PageSize = 12;
            var result = await _alumniService.GetPagedAsync(filter);
            ViewBag.Filter = filter;
            return View(result);
        }
    }
}
