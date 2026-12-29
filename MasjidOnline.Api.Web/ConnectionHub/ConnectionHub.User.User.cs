using System.Threading.Tasks;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task UserUserLogout(IData _data)
    {
        await _business.User.User.Logout.LogoutAsync(Session, _data);

        await SendCallerUserUserLogoutAsync();
    }

    private async Task SendCallerUserUserLogoutAsync()
    {
        await SendCallerAsync("logout");

        Context.Abort();
    }
}
