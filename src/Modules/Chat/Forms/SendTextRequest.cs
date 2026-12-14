using NetDream.Shared.Events;
using System;

namespace NetDream.Modules.Chat.Forms
{
    public record SendTextRequest(int From, byte ToType, int To, string Content, DateTime Timestamp) : IRequest<bool>
    {

    }
}
