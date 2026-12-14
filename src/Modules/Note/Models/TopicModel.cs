using NetDream.Modules.Note.Entities;
using NetDream.Shared.Interfaces;

namespace NetDream.Modules.Note.Models
{
    public class TopicModel : TopicEntity, IWithUserModel
    {
        public IUser? User { get; set; }

        public bool IsEditable { get; set; } 

        public NoteListItem[] Data {  get; set; }
    }
}
