using Microsoft.AspNetCore.SignalR;
using StructuresOfClassFunction.DTO;

namespace project_ecommers.Hubs
{
    public sealed class ProductHub : Hub
    {
        //khi thêm product mới, gọi client
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("JoinedGroup", groupName);
        }
        // rời 1 group
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("LeftGroup", groupName);
        }


    }
}
