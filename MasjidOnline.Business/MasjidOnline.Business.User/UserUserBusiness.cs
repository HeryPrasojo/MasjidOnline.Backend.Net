using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.Model.Options;
using MasjidOnline.Business.Model.User;
using MasjidOnline.Business.User.Interface;
using MasjidOnline.Business.User.Interface.User;
using MasjidOnline.Business.User.User;
using Microsoft.Extensions.Options;

namespace MasjidOnline.Business.User;

public sealed class UserUserBusiness(
    IOptionsMonitor<BusinessOptions> _optionsMonitor,
    IOptionsMonitor<UserOptions> _userOptionsMonitor,
    IAuthorizationBusiness _authorizationBusiness,
    Service.Interface.IService _service
    ) : IUserUserBusiness
{
    public IRegisterBusiness Register { get; } = new RegisterBusiness(_optionsMonitor, _userOptionsMonitor, _authorizationBusiness, _service);
    public ILoginBusiness Login { get; } = new LoginBusiness(_authorizationBusiness, _service);
    public ILogoutBusiness Logout { get; } = new LogoutBusiness();
    public IVerifyRegisterBusiness VerifyRegister { get; } = new VerifyRegisterBusiness(_userOptionsMonitor, _authorizationBusiness, _service);
    public IVerifySetPasswordBusiness VerifySetPassword { get; } = new VerifySetPasswordBusiness(_authorizationBusiness, _userOptionsMonitor, _service);
}
