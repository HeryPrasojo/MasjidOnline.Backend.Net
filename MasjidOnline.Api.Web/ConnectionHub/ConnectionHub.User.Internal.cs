using System.Threading.Tasks;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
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
}
