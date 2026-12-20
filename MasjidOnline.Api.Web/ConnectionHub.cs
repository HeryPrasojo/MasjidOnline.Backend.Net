using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MasjidOnline.Business.Interface;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.Session;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Library.Extensions;
using Microsoft.AspNetCore.SignalR;

namespace MasjidOnline.Api.Web;

public class ConnectionHub(IBusiness _business) : Hub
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


    public async Task<Response> ContactListContactListAdd(IData _data, Business.Model.ContactList.AddRequest? addRequest)
    {
        return await _business.ContactList.ContactList.Add.AddAsync(Session, _data, addRequest);
    }

    public async Task<Response> ContactListContactListDelete(IData _data, Business.Model.ContactList.DeleteRequest? deleteRequest)
    {
        return await _business.ContactList.ContactList.Delete.DeleteAsync(Session, _data, deleteRequest);
    }

    public async Task<Response> ContactListContactListSave(IData _data, Business.Model.ContactList.SaveRequest? saveRequest)
    {
        return await _business.ContactList.ContactList.Save.SaveAsync(Session, _data, saveRequest);
    }

    public async Task<Response<TableResponse<Business.Model.ContactList.TableResponseRecord>>> ContactListContactListTable(
        IData _data,
        Business.Model.ContactList.TableRequest? tableRequest)
    {
        return await _business.ContactList.ContactList.GetTable.GetAsync(Session, _data, tableRequest);
    }

    public async Task<Response<Business.Model.ContactList.ViewResponse>> ContactListContactListView(
        IData _data,
        Business.Model.ContactList.ViewRequest? viewRequest)
    {
        return await _business.ContactList.ContactList.GetView.GetAsync(Session, _data, viewRequest);
    }


    public async Task<Response> ContactListEmailAdd(
        IData _data,
        Business.Model.ContactListEmail.AddRequest? addRequest)
    {
        return await _business.ContactList.Email.Add.AddAsync(Session, _data, addRequest);
    }

    public async Task<Response<Business.Model.ContactListEmail.ViewResponse>> ContactListEmailView(
        IData _data,
        Business.Model.ContactListEmail.ViewRequest? viewRequest)
    {
        return await _business.ContactList.Email.GetView.GetAsync(Session, _data, viewRequest);
    }

    public async Task<Response> ContactListEmailSave(
        IData _data,
        Business.Model.ContactListEmail.SaveRequest? saveRequest)
    {
        return await _business.ContactList.Email.Save.SaveAsync(Session, _data, saveRequest);
    }

    public async Task<Response> ContactListEmailDelete(
        IData _data,
        Business.Model.ContactListEmail.DeleteRequest? deleteRequest)
    {
        return await _business.ContactList.Email.Delete.DeleteAsync(Session, _data, deleteRequest);
    }


    public async Task<Response> DonationDonationApproveFail(IData _data, Business.Model.Donation.Donation.ApproveFailRequest approveFailRequest)
    {
        return await _business.Donation.Donation.ApproveFail.ApproveAsync(Session, _data, approveFailRequest);
    }

    public async Task<Response> DonationDonationApproveSuccess(IData _data, Business.Model.Donation.Donation.ApproveSuccessRequest approveSuccessRequest)
    {
        return await _business.Donation.Donation.ApproveSuccess.ApproveAsync(Session, _data, approveSuccessRequest);
    }

    public async Task<Response> DonationDonationRejectFail(IData _data, Business.Model.Donation.Donation.RejectFailRequest rejectFailRequest)
    {
        return await _business.Donation.Donation.RejectFail.RejectAsync(Session, _data, rejectFailRequest);
    }

    public async Task<Response> DonationDonationRejectSuccess(IData _data, Business.Model.Donation.Donation.RejectSuccessRequest rejectSuccessRequest)
    {
        return await _business.Donation.Donation.RejectSuccess.RejectAsync(Session, _data, rejectSuccessRequest);
    }

    public async Task<Response> DonationDonationRequestFail(IData _data, Business.Model.Donation.Donation.RequestFailRequest requestFailRequest)
    {
        return await _business.Donation.Donation.RequestFail.RequestAsync(Session, _data, requestFailRequest);
    }


    public async Task<Response> DonationDonationRequestSuccess(IData _data, Business.Model.Donation.Donation.RequestSuccessRequest requestSuccessRequest)
    {
        return await _business.Donation.Donation.RequestSuccess.RequestAsync(Session, _data, requestSuccessRequest);
    }


    public async Task<Response> UserInternalAdd(IData _data, Business.Model.User.Internal.AddRequest? addRequest)
    {
        return await _business.User.Internal.Add.AddAsync(Session, _data, addRequest);
    }

    public async Task<Response> UserInternalApprove(IData _data, Business.Model.User.Internal.ApproveRequest? approveRequest)
    {
        return await _business.User.Internal.Approve.ApproveAsync(Session, _data, approveRequest);
    }

    public async Task<Response> UserInternalCancel(IData _data, Business.Model.User.Internal.CancelRequest? cancelRequest)
    {
        return await _business.User.Internal.Cancel.CancelAsync(Session, _data, cancelRequest);
    }

    public async Task<Response<TableResponse<Business.Model.User.Internal.TableResponseRecord>>> UserInternalTable(
        IData _data,
        Business.Model.User.Internal.TableRequest? tableRequest)
    {
        return await _business.User.Internal.GetTable.GetAsync(Session, _data, tableRequest);
    }

    public async Task<Response<Business.Model.User.Internal.ViewResponse>> UserInternalView(
        IData _data,
        Business.Model.User.Internal.ViewRequest? viewRequest)
    {
        return await _business.User.Internal.GetView.GetAsync(Session, _data, viewRequest);
    }

    public async Task<Response> UserInternalReject(IData _data, Business.Model.User.Internal.RejectRequest? rejectRequest)
    {
        return await _business.User.Internal.Reject.RejectAsync(Session, _data, rejectRequest);
    }


    public async Task<Response> UserInternalPermissionUpdate(
        IData _data,
        Business.Model.Authorization.UserInternalPermission.UpdateRequest? updateRequest)
    {
        return await _business.Authorization.Authorization.UserInternalPermission.Update.UpdateAsync(_data, Session, updateRequest);
    }

    public async Task<Response<Business.Model.Authorization.UserInternalPermission.ViewResponse>> UserInternalPermissionView(
        IData _data,
        Business.Model.Authorization.UserInternalPermission.ViewRequest? viewRequest)
    {
        return await _business.Authorization.Authorization.UserInternalPermission.GetView.GetAsync(Session, _data, viewRequest);
    }


    public async Task UserUserLogout(IData _data)
    {
        await _business.User.User.Logout.LogoutAsync(Session, _data);

        await Clients.Caller.SendAsync("logout");

        Context.Abort();
    }


    public async Task<IEnumerable<int>> TestUserList()
    {
        return _sessions.Where(e => e.Value.Id != Session.Id)
            .Select(e => e.Value.UserId);
    }

    public async Task TestSendText(TestSendTextRequest request)
    {
        await Clients.Client(_sessions.FirstOrDefault(e => e.Value.UserId == request.UserId).Key).InvokeCoreAsync<object>("testSendText", [request.Text], CancellationToken.None);
    }
    public class TestSendTextRequest
    {
        public int UserId { get; set; }
        public string Text { get; set; }
    }
}
