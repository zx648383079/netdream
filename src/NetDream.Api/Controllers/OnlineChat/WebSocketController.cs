using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetDream.Api.LongPolling;
using NetDream.Shared.Interfaces;
using System.Threading.Tasks;

namespace NetDream.Api.Controllers.OnlineChat
{
    [Route("open/chat")]
    [Authorize]
    public class WebSocketController(ConnectionHandler socketHandler, IClientContext client) : ControllerBase
    {
        [Route("/ws")]
        public async Task Get()
        {
            if (HttpContext.WebSockets.IsWebSocketRequest)
            {
                await socketHandler.ConnectAsync(client);
            }
            else
            {
                HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
        }
    }
}
