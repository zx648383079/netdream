using NetDream.Shared.Interfaces;

namespace NetDream.Modules.Note.Entities
{
    
    public class NoteEntity: IIdEntity, ITimestampEntity
    {
        
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string ExtraRule { get; set; } = string.Empty;
        public string Properties { get; set; } = string.Empty;

        public int UserId { get; set; }
        
        public int TopicId { get; set; }
        public byte Status { get; set; }
        public int UpdatedAt { get; set; }
        public int CreatedAt { get; set; }
    }
}
