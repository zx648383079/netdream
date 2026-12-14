using System;
using System.Collections.Generic;

namespace NetDream.Shared.Events.Notifications
{
    public record SendCodeRequest(string Target, string Template, string Code, string Nickname, DateTime Timestamp)
        : IRequest<bool>
    {
    }

    public record SendTextRequest(string Target, string Template, IDictionary<string, string> Data, DateTime Timestamp)
        : IRequest<bool>
    {
    }
}
