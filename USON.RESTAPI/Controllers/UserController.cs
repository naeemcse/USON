using Microsoft.AspNetCore.Mvc;
using USON.Application.DTOs;
using USON.Application.Interfaces;

namespace USON.RESTAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IAlumniService _alumniService;

        public UserController(IAlumniService alumniService)
        {
            _alumniService = alumniService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AlumniCreateDto dto)
        {
            var created = await _alumniService.CreateAsync(dto);
            if (created == null) return BadRequest("Failed to create user");
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _alumniService.GetPagedAsync(new AlumniFilterDto { Page = page, PageSize = pageSize });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _alumniService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] AlumniUpdateDto dto)
        {
            var result = await _alumniService.UpdateAsync(id, dto);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _alumniService.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
