namespace SmartNotes.Domain.DTOs
{
    // DTO — объект передачи данных
    // Используется ТОЛЬКО для API
    // Не содержит UserId — это контекст, а не данные заметки
    public class NoteDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }
}
