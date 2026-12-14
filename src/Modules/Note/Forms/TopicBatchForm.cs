using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetDream.Modules.Note.Forms
{
    public class TopicBatchForm
    {
        [Required]
        public int Id { get; set; }
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [StringLength(255)]
        public string Description { get; set; } = string.Empty;

        public IList<NoteBatchItem> Items = [];
    }

    public class NoteBatchItem
    {
        [Required]
        public int Id { get; set; }

        public string Properties { get; set; } = string.Empty;
    }
}
