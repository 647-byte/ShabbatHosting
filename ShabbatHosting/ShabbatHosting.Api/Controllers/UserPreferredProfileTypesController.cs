using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserPreferredProfileTypesController : ControllerBase
    {
        private readonly IUserPreferredProfileTypeService _userPreferredProfileTypeService;

        public UserPreferredProfileTypesController(IUserPreferredProfileTypeService userPreferredProfileTypeService)
        {
            _userPreferredProfileTypeService = userPreferredProfileTypeService;
        }

        [HttpGet("{userId:int}")]
        public async Task<ActionResult<List<int>>> GetByUserId(int userId)
        {
            var ids = await _userPreferredProfileTypeService.GetPreferredProfileTypeIdsByUserIdAsync(userId);
            return Ok(ids);
        }

        [HttpPut("{userId:int}")]
        public async Task<IActionResult> SetPreferredProfileTypes(int userId, [FromBody] List<int> profileTypeIds)
        {
            try
            {
                await _userPreferredProfileTypeService.SetPreferredProfileTypesAsync(userId, profileTypeIds ?? new List<int>());
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}