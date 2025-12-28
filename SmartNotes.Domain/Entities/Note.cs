namespace SmartNotes.Domain.Entities
{
    // Сущность домена (Entity)
    // Отражает то, как данные реально хранятся в системе
    public class Note
    {
        // Уникальный идентификатор заметки
        public Guid Id { get; set; }

        // Владелец заметки (ключевая бизнес-логика)
        public Guid UserId { get; set; }

        // Заголовок заметки
        public string Title { get; set; } = string.Empty;

        // Основной текст заметки
        public string Content { get; set; } = string.Empty;

        // Дата создания
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Дата последнего изменения
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
