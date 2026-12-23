using System.Threading.Tasks;
using MasjidOnline.Business.Accountancy;
using MasjidOnline.Business.Accountancy.Interface;
using MasjidOnline.Business.Authorization;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList;
using MasjidOnline.Business.ContactList.Interface;
using MasjidOnline.Business.Crypt;
using MasjidOnline.Business.Crypt.Interface;
using MasjidOnline.Business.Donation;
using MasjidOnline.Business.Donation.Interface;
using MasjidOnline.Business.Event;
using MasjidOnline.Business.Event.Interface;
using MasjidOnline.Business.Interface;
using MasjidOnline.Business.Model.Options;
using MasjidOnline.Business.Model.Payment;
using MasjidOnline.Business.Model.User;
using MasjidOnline.Business.Payment;
using MasjidOnline.Business.Payment.Interface;
using MasjidOnline.Business.Session;
using MasjidOnline.Business.Session.Interface;
using MasjidOnline.Business.User;
using MasjidOnline.Business.User.Interface;
using MasjidOnline.Data.Interface;
using MasjidOnline.Service.Interface;
using MasjidOnline.Service.Mail.Interface.Model;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace MasjidOnline.Business;

public sealed class Business : IBusiness
{
    public Business(
        IOptionsMonitor<BusinessOptions> _businessOptionsMonitor,
        IOptionsMonitor<PaymentOptions> _paymentOptionsMonitor,
        IOptionsMonitor<UserOptions> _userOptionsMonitor,
        IOptionsMonitor<MailOptions> _mailOptionsMonitor,
        IHostEnvironment _hostEnvironment,
        IService _service
    )
    {
        Authorization = new AuthorizationBusiness(_service);

        Accountancy = new AccountancyBusiness(Authorization, _service);
        ContactList = new ContactListBusiness(Authorization, _service);
        Crypt = new CryptBusiness();
        Event = new EventBusiness();
        ExceptionResponse = _hostEnvironment.IsDevelopment() ? new DevelopmentExceptionResponseBusiness() : new ExceptionResponseBusiness();
        Donation = new DonationBusiness(_paymentOptionsMonitor, Authorization, _service);
        Payment = new PaymentBusiness(_service);
        Session = new SessionBusiness(_service);
        User = new UserBusiness(_userOptionsMonitor, _businessOptionsMonitor, _mailOptionsMonitor, Authorization, _service);
    }

    public IAccountancyBusiness Accountancy { get; }

    public IAuthorizationBusiness Authorization { get; }

    public IContactListBusiness ContactList { get; }

    public ICryptBusiness Crypt { get; }

    public IEventBusiness Event { get; }

    public IExceptionResponseBusiness ExceptionResponse { get; }

    public IDonationBusiness Donation { get; }

    public IPaymentBusiness Payment { get; }

    public ISessionBusiness Session { get; }

    public IUserBusiness User { get; }

    public async Task InitializeAsync(IData _data)
    {
        await User.InitializeAsync(_data);
    }
}


