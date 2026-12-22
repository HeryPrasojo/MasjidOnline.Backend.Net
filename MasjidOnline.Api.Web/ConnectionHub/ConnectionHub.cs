using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MasjidOnline.Business.Interface;
using MasjidOnline.Business.Model.Session;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Library.Extensions;
using Microsoft.AspNetCore.SignalR;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub(IBusiness _business) : Hub
{
    // hack handle flood
    private static readonly ConcurrentDictionary<string, Session> _sessions = new();

    private Session Session => _sessions[Context.ConnectionId];


    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext() ?? throw new ErrorException("GetHttpContext fail");

        var _session = httpContext.RequestServices.GetServiceOrThrow<Session>();

        //var newSession = new Session
        //{
        //    Id = _session.Id,
        //    UserId = _session.UserId,
        //    CultureInfo = _session.CultureInfo.,
        //};

        var result = _sessions.TryAdd(Context.ConnectionId, _session);
        //var result = _sessions.TryAdd(Context.ConnectionId, newSession);

        await base.OnConnectedAsync();

        if (!result)
        {
            Context.Abort();
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var httpContext = Context.GetHttpContext() ?? throw new ErrorException("GetHttpContext fail");

        var _data = httpContext.RequestServices.GetServiceOrThrow<IData>();

        await _business.Session.ExtendExpire.ExtendAsync(_data, Session);


        var result = _sessions.TryRemove(Context.ConnectionId, out var _);

        await base.OnDisconnectedAsync(exception);

        if (!result) throw new ErrorException("Session removal fail");
    }


    public async Task<IEnumerable<string>> TestUserList()
    {
        return _sessions.Where(e => e.Value.Id != Session.Id)
            .Select(e => e.Value.UserId.ToString());
    }

    public async Task TestSendText(TestSendTextRequest request)
    {
        await Clients.Client(_sessions.FirstOrDefault(e => e.Value.UserId.ToString() == request.UserId).Key).InvokeCoreAsync<object>("testSendText", [request.Text], CancellationToken.None);
    }
    public class TestSendTextRequest
    {
        public string UserId { get; set; }
        public string Text { get; set; }
    }
}
