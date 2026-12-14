using NetDream.Shared.Interfaces;

namespace NetDream.Modules.Note.Entities
{
    public class TopicEntity: IIdEntity, ICreatedEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int UserId { get; set; }

        public byte Status { get; set; }

        public int CreatedAt { get; set; }
    }
}
