using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.IServices;
using Microsoft.AspNetCore.SignalR;

namespace ChatAppServer.Application.SignalR
{
    public class ChatHub : Hub
    {
        private readonly IMessageService _service;

        public ChatHub(IMessageService service)
        {
            _service = service;
        }

        public async Task SendMessage(MessageDTO message)
        {
            await _service.CreateMessageAsync(message);
            await Clients.Group(message.ConversationId.ToString()).SendAsync("ReceiveMessage", message);
        }
    }
}
