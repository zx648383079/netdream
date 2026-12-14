using NetDream.Modules.Chat.Forms;
using NetDream.Shared.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NetDream.Modules.Chat.Listeners
{
    public class SendTextRequestHandler : IRequestHandler<SendTextRequest, bool>
    {
        public Task<bool> Handle(SendTextRequest request, CancellationToken token)
        {
            throw new NotImplementedException();
        }
    }
}
