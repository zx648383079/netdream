using NetDream.Modules.Chat.Forms;
using NetDream.Shared.Events;
using System;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace NetDream.Api.LongPolling
{
    public sealed class OnlineChatHandler(ConnectionHub hub, IEventBus mediator) : ConnectionHandler(hub)
    {
        const string MESSAGE_PREFIX = "ws-message:";
        const string MESSAGE_SEPARATOR = ";";

        public override async Task ReceiveAsync(ConnectionClient socket, WebSocketReceiveResult result, byte[] buffer)
        {
            var message = DecdoeMessage(Encoding.UTF8.GetString(buffer, 0, result.Count));
            switch (message.Event)
            {
                case "chat/message":

                    break;
                case "chat/message/ping":
                    break;
                case "chat/message/send_text":
                    var data = JsonSerializer.Deserialize<MessageTextForm>(message.Content);
                    await mediator.Send(new SendTextRequest(socket.AuthId, data.Type, data.Id, data.Content, DateTime.Now));
                    break;
                default:
                    break;
            }
            // await SendMessageToAllAsync(message);
        }

        private static string EncdoeMessage(string even, string data)
        {
            return EncdoeMessage(even, ChatMessageType.STRING, data);
        }

        private static string EncdoeMessage(string even, int data)
        {
            return EncdoeMessage(even, ChatMessageType.INT, data.ToString());
        }

        private static string EncdoeMessage(string even, bool data)
        {
            return EncdoeMessage(even, ChatMessageType.BOOL, data.ToString());
        }

        private static string EncdoeMessage(string even, object data)
        {
            return EncdoeMessage(even, ChatMessageType.JSON, JsonSerializer.Serialize(data));
        }

        private static string EncdoeMessage(string even, ChatMessageType type, string data)
        {
            return $"{MESSAGE_PREFIX}{even}{MESSAGE_SEPARATOR}{type}{MESSAGE_SEPARATOR}{data}";
        }

        private static ChatMessageBundle DecdoeMessage(string data)
        {
            if (!data.StartsWith(MESSAGE_PREFIX))
            {
                return new ChatMessageBundle()
                {
                    Type = ChatMessageType.UNKNOW,
                    Content = data
                };
            }
            var msg = new ChatMessageBundle();
            var start = MESSAGE_PREFIX.Length;
            msg.Event = data[start..data.IndexOf(MESSAGE_SEPARATOR, start)];
            start += MESSAGE_SEPARATOR.Length + msg.Event.Length;
            msg.Type = (ChatMessageType)int.Parse(data[start..data.IndexOf(MESSAGE_SEPARATOR, start)]);
            start += MESSAGE_SEPARATOR.Length + msg.Type.ToString().Length;
            msg.Content = data[start..data.IndexOf(MESSAGE_SEPARATOR, start)];
            return msg;
        }
    }

    class ChatMessageBundle
    {
        public ChatMessageType Type { get; set; }

        public string Content { get; set; } = string.Empty;

        public string Event { get; set; } = string.Empty;
    }

    enum ChatMessageType
    {
        STRING,
        INT,
        BOOL,
        JSON = 4,
        UNKNOW = 99,
    }
}
