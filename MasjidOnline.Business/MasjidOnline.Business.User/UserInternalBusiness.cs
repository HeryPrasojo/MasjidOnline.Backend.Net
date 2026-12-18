using MasjidOnline.Business.User.Interface;
using MasjidOnline.Business.User.Interface.Internal;
using MasjidOnline.Business.User.Internal;

namespace MasjidOnline.Business.User;

// todo revoke
public sealed class UserInternalBusiness(
    Authorization.Interface.IAuthorizationBusiness _authorizationBusiness,
    Service.Interface.IService _service
    ) : IUserInternalBusiness
{
    public IAddBusiness Add { get; } = new AddBusiness(_authorizationBusiness, _service);
    public IApproveBusiness Approve { get; } = new ApproveBusiness(_authorizationBusiness, _service);
    public ICancelBusiness Cancel { get; } = new CancelBusiness(_authorizationBusiness, _service);
    public IGetTableBusiness GetTable { get; } = new GetTableBusiness(_authorizationBusiness, _service);
    public IGetViewBusiness GetView { get; } = new GetViewBusiness(_authorizationBusiness, _service);
    public IRejectBusiness Reject { get; } = new RejectBusiness(_authorizationBusiness, _service);
}
