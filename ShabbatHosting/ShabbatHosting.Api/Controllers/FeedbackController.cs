using BLL.Services.Interfaces;
using DTO.Feedback;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;

        public FeedbackController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        [HttpGet]
        public async Task<ActionResult<List<FeedbackGetDto>>> GetAll()
        {
            var items = await _feedbackService.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FeedbackGetDto>> GetById(int id)
        {
            var item = await _feedbackService.GetByIdAsync(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpGet("request/{requestId:int}")]
        public async Task<ActionResult<List<FeedbackGetDto>>> GetByRequestId(int requestId)
        {
            var items = await _feedbackService.GetByRequestIdAsync(requestId);
            return Ok(items);
        }

        [HttpGet("author/{authorId:int}")]
        public async Task<ActionResult<List<FeedbackGetDto>>> GetByAuthorId(int authorId)
        {
            var items = await _feedbackService.GetByAuthorIdAsync(authorId);
            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<FeedbackGetDto>> Create([FromBody] FeedbackCreateDto dto)
        {
            var created = await _feedbackService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<FeedbackGetDto>> Update(int id, [FromBody] FeedbackUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "מזהה המשוב בכתובת אינו תואם למזהה בבקשה." });

            var updated = await _feedbackService.UpdateAsync(dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _feedbackService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}