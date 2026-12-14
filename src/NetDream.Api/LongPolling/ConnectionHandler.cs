using NetDream.Shared.Interfaces;
using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace NetDream.Api.LongPolling
{
    public abstract class ConnectionHandler(ConnectionHub hub)
    {
        public ConnectionHub Hub => hub;

        public virtual async Task OnConnected(ConnectionClient client)
        {
            Hub.Add(client);
        }

        public virtual async Task OnDisconnected(ConnectionClient client)
        {
            await Hub.Remove(client);
        }

        public async Task SendMessageAsync(ConnectionClient client, string message)
        {
            if (client.State != WebSocketState.Open)
            {
                return;
            }

            await client.SendAsync(message);
        }

        public async Task SendMessageAsync(ConnectionClientId socketId, string message)
        {
            if (Hub.TryGet(socketId, out var client))
            {
                await SendMessageAsync(client, message);
            }

        }

        public async Task SendMessageAsync(ConnectionType type, string message)
        {
            foreach (var client in Hub.Get(type))
            {
                await SendMessageAsync(client, message);
            }
        }

        public abstract Task ReceiveAsync(ConnectionClient client, WebSocketReceiveResult result, byte[] buffer);


        public async Task ConnectAsync(IClientContext client)
        {
            if (!client.IsWebSocketRequest)
            {
                return;
            }

            var socket = await client.AcceptWebSocketAsync();
            if (client.UserId == 0)
            {
                await socket.CloseOutputAsync(WebSocketCloseStatus.ProtocolError, "auth error", CancellationToken.None);
                return;
            }
            var socketItem = new ConnectionClient(socket)
            {
                AuthType = ConnectionAuthType.User,
                AuthId = client.UserId
            };
            await OnConnected(socketItem);
            var buffer = new byte[1024 * 4];

            while (socket.State == WebSocketState.Open)
            {
                var result = await socket.ReceiveAsync(buffer: new ArraySegment<byte>(buffer),
                                                       cancellationToken: CancellationToken.None);

                switch (result.MessageType)
                {
                    case WebSocketMessageType.Text:
                        await ReceiveAsync(socketItem, result, buffer);
                        break;
                    case WebSocketMessageType.Binary:
                        break;
                    case WebSocketMessageType.Close:
                        await OnDisconnected(socketItem);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
