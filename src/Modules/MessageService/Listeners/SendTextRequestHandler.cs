using NetDream.Shared.Events;
using NetDream.Shared.Events.Notifications;
using NetDream.Shared.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace NetDream.Modules.MessageService.Listeners
{
    public class SendTextRequestHandler(IMessageProtocol protocol) : IRequestHandler<SendTextRequest, bool>
    {
        public Task<bool> Handle(SendTextRequest request, CancellationToken token)
        {
            var res = protocol.Send(request.Target, request.Template, request.Data);
            return Task.FromResult(res.Succeeded);
        }
    }
}
