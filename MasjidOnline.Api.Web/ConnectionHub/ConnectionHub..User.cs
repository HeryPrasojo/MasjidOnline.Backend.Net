using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using Microsoft.AspNetCore.SignalR;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task UserUserLogout(IData _data)
    {
        await _business.User.User.Logout.LogoutAsync(Session, _data);

        await Clients.Caller.SendAsync("logout");

        Context.Abort();
    }
}
