using SmartNotes.Domain.DTOs;
using SmartNotes.Domain.Entities;
using SmartNotes.Domain.Interfaces;

namespace SmartNotes.Application
{
    // Реализация бизнес-логики
    public class NotesService : INotesService
    {
        private readonly INotesRepository _repository;

        public NotesService(INotesRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<NoteDto>> GetAllAsync(Guid userId)
        {
            var notes = await _repository.GetAllAsync(userId);

            return notes.Select(n => new NoteDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content
            }).ToList();
        }

        public async Task<NoteDto?> GetByIdAsync(Guid userId, Guid noteId)
        {
            var note = await _repository.GetByIdAsync(userId, noteId);
            if (note == null) return null;

            return new NoteDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content
            };
        }

        public async Task<NoteDto> CreateAsync(Guid userId, NoteDto dto)
        {
            var note = new Note
            {
                UserId = userId,
                Title = dto.Title,
                Content = dto.Content
            };

            var created = await _repository.CreateAsync(note);

            return new NoteDto
            {
                Id = created.Id,
                Title = created.Title,
                Content = created.Content
            };
        }

        public async Task<NoteDto?> UpdateAsync(Guid userId, NoteDto dto)
        {
            var note = new Note
            {
                Id = dto.Id,
                UserId = userId,
                Title = dto.Title,
                Content = dto.Content
            };

            var updated = await _repository.UpdateAsync(note);
            if (updated == null) return null;

            return new NoteDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Content = updated.Content
            };
        }

        public async Task<bool> DeleteAsync(Guid userId, Guid noteId)
        {
            var note = await _repository.GetByIdAsync(userId, noteId);
            if (note == null) return false;

            return await _repository.DeleteAsync(note);
        }
    }
}
