using System.ComponentModel.DataAnnotations;

namespace NetDream.Modules.Note.Forms
{
    public class TopicForm
    {
        public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [StringLength(255)]
        public string Description { get; set; } = string.Empty;
    }
}
