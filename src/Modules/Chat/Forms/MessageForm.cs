using NetDream.Shared.Models;

namespace NetDream.Modules.Chat.Forms
{

    public class MessageBaseRequest
    {
        public byte Type { get; set; }

        public int Id { get; set; }
    }

    public class MessageTextForm : MessageBaseRequest
    {
        public string Content { get; set; } = string.Empty;
    }
    public class MessageForm : MessageTextForm
    {
        public LinkExtraRule[]? ExtraRule { get; set; }
    }
}
