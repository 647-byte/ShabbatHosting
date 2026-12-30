using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserLanguagesController : ControllerBase
    {
        private readonly IUserLanguageService _userLanguageService;

        public UserLanguagesController(IUserLanguageService userLanguageService)
        {
            _userLanguageService = userLanguageService;
        }

        [HttpGet("{userId:int}")]
        public async Task<ActionResult<List<int>>> GetByUserId(int userId)
        {
            var languageIds = await _userLanguageService.GetLanguageIdsByUserIdAsync(userId);
            return Ok(languageIds);
        }

        [HttpPut("{userId:int}")]
        public async Task<IActionResult> SetLanguages(int userId, [FromBody] List<int> languageIds)
        {
            try
            {
                await _userLanguageService.SetLanguagesAsync(userId, languageIds ?? new List<int>());
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}