using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.Authorization;

public sealed class AuthorizationBusiness : IAuthorizationBusiness
{
    public AuthorizationBusiness(IService _service)
    {
        Authorization = new AuthorizationAuthorizationBusiness(this, _service);
    }

    public IAuthorizationAuthorizationBusiness Authorization { get; }
    public IAccountancyAuthorizationBusiness Accountancy { get; } = new AccountancyAuthorizationBusiness();
    public IDonationAuthorizationBusiness Donation { get; } = new DonationAuthorizationBusiness();
    public IUserAuthorizationBusiness User { get; } = new UserAuthorizationBusiness();

    // todo move to endpoint
    public void AuthorizeAnonymous(Model.Session.Session session)
    {
        if (!session.IsUserAnonymous) throw new PermissionException(nameof(session.IsUserAnonymous));
    }

    // todo move to endpoint
    public void AuthorizeNonAnonymous(Model.Session.Session session)
    {
        if (session.IsUserAnonymous) throw new PermissionException(nameof(session.IsUserAnonymous));
    }
}


