using NetDream.Shared.Events;
using NetDream.Shared.Events.Notifications;
using NetDream.Shared.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NetDream.Modules.MessageService.Listeners
{
    public class SendCodeRequestHandler(IMessageProtocol protocol) : IRequestHandler<SendCodeRequest, bool>
    {
        public Task<bool> Handle(SendCodeRequest request, CancellationToken token)
        {
            var res = protocol.SendCode(request.Target, request.Template, request.Code, new Dictionary<string, string>()
            {
                {"nickname", request.Nickname }
            });
            return Task.FromResult(res.Succeeded);
        }
    }
}
