using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.WebSockets;
using System.Threading.Tasks;

namespace NetDream.Api.LongPolling
{
    public class ConnectionHub
    {

        private readonly ConcurrentDictionary<ConnectionClientId, ConnectionClient> Items = [];


        public IEnumerable<ConnectionClient> Get(ConnectionType type)
        {
            foreach (var item in Items)
            {
                if (item.Value.Type == type && item.Value.State == WebSocketState.Open)
                {
                    yield return item.Value;
                }
            }
        }

        public bool TryGet(ConnectionClientId id, [NotNullWhen(true)] out ConnectionClient? client)
        {
            return Items.TryGetValue(id, out client);
        }

        public void Add(ConnectionClient client)
        {
            // 限制同一IP连接数量
            // 限制同一账号连接数量
            var sId = new ConnectionClientId(client);
            Items.TryAdd(sId, client);
        }
        public async Task Remove(ConnectionClientId id)
        {
            try
            {
                if (!Items.TryRemove(id, out var client))
                {
                    return;
                }
                await client.CloseAsync();
            }
            catch (Exception)
            {

            }
        }
        public async Task Remove(ConnectionClient client)
        {
            try
            {
                var id = new ConnectionClientId(client);
                if (!Items.TryRemove(id, out var socket))
                {
                    socket = client;
                }
                await socket.CloseAsync();
            }
            catch (Exception)
            {

            }

        }
    }
}
