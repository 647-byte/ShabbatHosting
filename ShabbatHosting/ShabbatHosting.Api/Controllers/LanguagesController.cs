using BLL.Services.Interfaces;
using DTO.Language;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LanguagesController : ControllerBase
    {
        private readonly ILanguageService _languageService;

        public LanguagesController(ILanguageService languageService)
        {
            _languageService = languageService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LanguageGetDto>>> GetAll()
        {
            var languages = await _languageService.GetAllAsync();
            return Ok(languages);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LanguageGetDto>> GetById(int id)
        {
            var language = await _languageService.GetByIdAsync(id);
            if (language == null)
                return NotFound();

            return Ok(language);
        }

        [HttpPost]
        public async Task<ActionResult<LanguageGetDto>> Create([FromBody] LanguageCreateDto dto)
        {
            try
            {
                var created = await _languageService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<LanguageGetDto>> Update(int id, [FromBody] LanguageUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "מזהה השפה בכתובת אינו תואם למזהה בבקשה." });

            try
            {
                var updated = await _languageService.UpdateAsync(dto);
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
            var deleted = await _languageService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}