using SmartNotes.Domain.DTOs;

namespace SmartNotes.Domain.Interfaces
{
    // Сервис — бизнес-логика приложения
    public interface INotesService
    {
        Task<List<NoteDto>> GetAllAsync(Guid userId);

        Task<NoteDto?> GetByIdAsync(Guid userId, Guid noteId);

        Task<NoteDto> CreateAsync(Guid userId, NoteDto note);

        Task<NoteDto?> UpdateAsync(Guid userId, NoteDto note);

        Task<bool> DeleteAsync(Guid userId, Guid noteId);
    }
}
