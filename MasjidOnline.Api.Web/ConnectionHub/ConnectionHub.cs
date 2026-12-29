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
using MasjidOnline.Service.Interface;
using Microsoft.AspNetCore.SignalR;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub(IBusiness _business) : Hub, IConnectionHub
{
    // hack handle flood
    private static readonly ConcurrentDictionary<int, string> _connections = new();
    private static readonly ConcurrentDictionary<string, Session> _sessions = new();

    private Session Session => _sessions[Context.ConnectionId];


    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext() ?? throw new ErrorException("GetHttpContext fail");

        var _session = httpContext.RequestServices.GetServiceOrThrow<Session>();

        var result = _sessions.TryAdd(Context.ConnectionId, _session);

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


    private async Task<bool> SendAsync<TObject>(int sessionId, string method, TObject tObject)
    {
        var tryResult = _connections.TryGetValue(sessionId, out var connectionId);

        if (!tryResult) return false;


        await Clients.Client(connectionId!)
            .SendAsync(method, tObject, CancellationToken.None);

        return true;
    }

    private async Task SendCallerAsync(string method)
    {
        await Clients.Caller.SendAsync(method);
    }


    public async Task<IEnumerable<int>> TestUserList()
    {
        return _sessions.Where(e => e.Value.UserId != Session.UserId)
            .Select(e => e.Value.Id);
    }

    public async Task TestSendText(TestSendTextRequest request)
    {
        foreach (var requestSession in request.Sessions)
        {
            await Clients.Client(_sessions.FirstOrDefault(e => e.Value.Id == requestSession.SessionId).Key)
                .InvokeCoreAsync<object>("testSendText", [requestSession.Text], CancellationToken.None);
        }
    }
    public class TestSendTextRequest
    {
        public IEnumerable<TestSendTextRequestSession> Sessions { get; set; }
    }
    public class TestSendTextRequestSession
    {
        public int SessionId { get; set; }
        public string Text { get; set; }
    }
}
