using Microsoft.AspNetCore.Mvc;
using SmartNotes.Domain.DTOs;
using SmartNotes.Domain.Interfaces;

namespace SmartNotes.Api.Controllers
{
    [ApiController]
    [Route("api/users/{userId}/notes")]
    public class NotesController : ControllerBase
    {
        private readonly INotesService _service;

        public NotesController(INotesService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(Guid userId)
        {
            return Ok(await _service.GetAllAsync(userId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid userId, Guid id)
        {
            var note = await _service.GetByIdAsync(userId, id);
            return note == null ? NotFound() : Ok(note);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Guid userId, NoteDto dto)
        {
            var created = await _service.CreateAsync(userId, dto);

            return CreatedAtAction(
                nameof(GetById),
                new { userId = userId, id = created.Id },
                created
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid userId, Guid id, NoteDto dto)
        {
            dto.Id = id;

            var updated = await _service.UpdateAsync(userId, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid userId, Guid id)
        {
            var removed = await _service.DeleteAsync(userId, id);
            return removed ? NoContent() : NotFound();
        }
    }
}
