using SmartNotes.Domain.Entities;
using SmartNotes.Domain.Interfaces;

namespace SmartNotes.Infrastructure.Data
{
    // Временная реализация репозитория (в памяти)
    public class InMemoryNotesRepository : INotesRepository
    {
        private readonly List<Note> _notes = new();

        public Task<List<Note>> GetAllAsync(Guid userId)
        {
            return Task.FromResult(
                _notes.Where(n => n.UserId == userId).ToList()
            );
        }

        public Task<Note?> GetByIdAsync(Guid userId, Guid id)
        {
            var note = _notes.FirstOrDefault(n => n.Id == id && n.UserId == userId);
            return Task.FromResult(note);
        }

        public Task<Note> CreateAsync(Note note)
        {
            note.Id = Guid.NewGuid();
            _notes.Add(note);
            return Task.FromResult(note);
        }

        public Task<Note?> UpdateAsync(Note note)
        {
            var existing = _notes.FirstOrDefault(
                n => n.Id == note.Id && n.UserId == note.UserId
            );

            if (existing == null)
                return Task.FromResult<Note?>(null);

            existing.Title = note.Title;
            existing.Content = note.Content;
            existing.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult<Note?>(existing);
        }

        public Task<bool> DeleteAsync(Note note)
        {
            return Task.FromResult(_notes.Remove(note));
        }
    }
}
