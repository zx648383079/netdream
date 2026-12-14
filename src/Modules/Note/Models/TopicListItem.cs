using NetDream.Shared.Interfaces;

namespace NetDream.Modules.Note.Models
{
    public class TopicListItem: IWithUserModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int UserId { get; set; }

        public int CreatedAt { get; set; }

        public IUser? User { get; set; }

    }
}
