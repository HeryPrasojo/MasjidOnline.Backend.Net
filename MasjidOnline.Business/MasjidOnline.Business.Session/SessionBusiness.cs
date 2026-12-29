using MasjidOnline.Business.Session.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.Session;

public sealed class SessionBusiness(IService _service) : ISessionBusiness
{
    public ISessionAuthenticationBusiness Authentication { get; } = new SessionAuthenticationBusiness(_service);

    public ISessionCreateBusiness Create { get; } = new SessionCreateBusiness(_service);

    public ISessionExpireBusiness Expire { get; } = new SessionExpireBusiness();

    public ISessionExtendExpireBusiness ExtendExpire { get; } = new SessionExtendExpireBusiness();

    public ISessionGetPublicKeyBusiness GetPublicKey { get; } = new SessionGetPublicKeyBusiness(_service);
}
