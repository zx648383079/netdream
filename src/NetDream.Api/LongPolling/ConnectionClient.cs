using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NetDream.Api.LongPolling
{
    public class ConnectionClient(WebSocket socket)
    {
        public WebSocket Socket => socket;

        public ConnectionAuthType AuthType { get; set; }
        public int AuthId { get; set; }

        public ConnectionType Type { get; set; }
        public int TargetId { get; set; }

        public WebSocketState State => Socket.State;


        public async Task SendAsync(string text)
        {
            await Socket.SendAsync(buffer: new ArraySegment<byte>(array: Encoding.UTF8.GetBytes(text),
                                                                  offset: 0,
                                                                  count: text.Length),
                                   messageType: WebSocketMessageType.Text,
                                   endOfMessage: true,
                                   cancellationToken: CancellationToken.None);
        }

        public async Task CloseAsync()
        {
            await Socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None);
        }
    }
}
