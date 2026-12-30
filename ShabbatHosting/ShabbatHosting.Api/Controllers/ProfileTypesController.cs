using BLL.Services.Interfaces;
using DTO.ProfileType;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileTypesController : ControllerBase
    {
        private readonly IProfileTypeService _profileTypeService;

        public ProfileTypesController(IProfileTypeService profileTypeService)
        {
            _profileTypeService = profileTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProfileTypeGetDto>>> GetAll()
        {
            var items = await _profileTypeService.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("hosts")]
        public async Task<ActionResult<List<ProfileTypeGetDto>>> GetForHosts()
        {
            var items = await _profileTypeService.GetForHostsAsync();
            return Ok(items);
        }

        [HttpGet("guests")]
        public async Task<ActionResult<List<ProfileTypeGetDto>>> GetForGuests()
        {
            var items = await _profileTypeService.GetForGuestsAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProfileTypeGetDto>> GetById(int id)
        {
            var item = await _profileTypeService.GetByIdAsync(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<ProfileTypeGetDto>> Create([FromBody] ProfileTypeCreateDto dto)
        {
            try
            {
                var created = await _profileTypeService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProfileTypeGetDto>> Update(int id, [FromBody] ProfileTypeUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "מזהה סוג הפרופיל בכתובת אינו תואם למזהה בבקשה." });

            try
            {
                var updated = await _profileTypeService.UpdateAsync(dto);
                if (updated == null)
                    return NotFound();

                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _profileTypeService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}