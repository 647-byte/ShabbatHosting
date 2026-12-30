using BLL.Services.Interfaces;
using DTO.City;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CitiesController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CityGetDto>>> GetAll()
        {
            var cities = await _cityService.GetAllAsync();
            return Ok(cities);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CityGetDto>> GetById(int id)
        {
            var city = await _cityService.GetByIdAsync(id);
            if (city == null)
                return NotFound();

            return Ok(city);
        }

        [HttpPost]
        public async Task<ActionResult<CityGetDto>> Create([FromBody] CityCreateDto dto)
        {
            try
            {
                var created = await _cityService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CityGetDto>> Update(int id, [FromBody] CityUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "מזהה העיר בכתובת אינו תואם למזהה בבקשה." });

            try
            {
                var updated = await _cityService.UpdateAsync(dto);
                if (updated == null)
                    return NotFound();

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _cityService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}