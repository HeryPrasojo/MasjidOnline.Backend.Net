using System.Threading.Tasks;
using MasjidOnline.Business.Accountancy.Interface;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface;
using MasjidOnline.Business.Crypt.Interface;
using MasjidOnline.Business.Donation.Interface;
using MasjidOnline.Business.Event.Interface;
using MasjidOnline.Business.Payment.Interface;
using MasjidOnline.Business.Session.Interface;
using MasjidOnline.Business.User.Interface;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.Interface;

public interface IBusiness
{
    IAccountancyBusiness Accountancy { get; }
    IAuthorizationBusiness Authorization { get; }
    IContactListBusiness ContactList { get; }
    ICryptBusiness Crypt { get; }
    IEventBusiness Event { get; }
    IDonationBusiness Donation { get; }
    IPaymentBusiness Payment { get; }
    ISessionBusiness Session { get; }
    IUserBusiness User { get; }
    IExceptionResponseBusiness ExceptionResponse { get; }

    Task InitializeAsync(IData _data);
}


