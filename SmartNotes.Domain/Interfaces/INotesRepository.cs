using SmartNotes.Domain.Entities;

namespace SmartNotes.Domain.Interfaces
{
    // Репозиторий — слой доступа к данным
    public interface INotesRepository
    {
        Task<List<Note>> GetAllAsync(Guid userId);

        Task<Note?> GetByIdAsync(Guid userId, Guid id);

        Task<Note> CreateAsync(Note note);

        Task<Note?> UpdateAsync(Note note);

        Task<bool> DeleteAsync(Note note);
    }
}
