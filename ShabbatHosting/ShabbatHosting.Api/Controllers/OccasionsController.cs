using BLL.Services.Interfaces;
using DTO.Occasions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OccasionsController : ControllerBase
    {
        private readonly IOccasionsService _occasionsService;
        public OccasionsController(IOccasionsService occasionsService)
        {
            _occasionsService = occasionsService;
        }
        [HttpGet]
        public async Task<List<OccasionDto>> GetOccasions()
        {
            return await _occasionsService.GetOccasionsAsync();
        }
        [HttpGet("{id}")]
        public async Task<OccasionDto?> GetOccasionById(int id)
        {
            var occasion = await _occasionsService.GetOccasionByIdAsync(id);
            if (occasion == null) 
            {
                //לטפל בשגיאה
            }
            return occasion;
        }
    }
}
