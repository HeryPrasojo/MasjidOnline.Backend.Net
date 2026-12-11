using System.Threading.Tasks;
using MasjidOnline.Data.Interface.IdGenerator;

namespace MasjidOnline.Data.Interface;

public interface IIdGenerator
{
    IAccountancyIdGenerator Accountancy { get; }
    IApprovalIdGenerator Approval { get; }
    IAuditIdGenerator Audit { get; }
    IAuthorizationIdGenerator Authorization { get; }
    IContactListIdGenerator ContactList { get; }
    IEmailIdGenerator Email { get; }
    IEventIdGenerator Event { get; }
    IDonationIdGenerator Donation { get; }
    IPaymentIdGenerator Payment { get; }
    IPersonIdGenerator Person { get; }
    ISessionIdGenerator Session { get; }
    IUserIdGenerator User { get; }
    IVerificationIdGenerator Verification { get; }

    Task InitializeAsync(IData _data);
}


