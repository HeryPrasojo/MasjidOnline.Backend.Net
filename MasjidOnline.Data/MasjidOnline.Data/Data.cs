using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.Databases;

namespace MasjidOnline.Data;

public abstract class Data() : IData
{
    private IDataTransaction? _dataTransaction;

    public IDataTransaction Transaction => _dataTransaction ??= new DataTransaction();

    public abstract IAccountancyDatabase Accountancy { get; }
    public abstract IApprovalDatabase Approval { get; }
    public abstract IAuditDatabase Audit { get; }
    public abstract IAuthorizationDatabase Authorization { get; }
    public abstract ICaptchaDatabase Captcha { get; }
    public abstract IChatDatabase Chat { get; }
    public abstract ICryptDatabase Crypt { get; }
    public abstract IContactListDatabase ContactList { get; }
    public abstract IEventDatabase Event { get; }
    public abstract IEmailDatabase Email { get; }
    public abstract IDonationDatabase Donation { get; }
    public abstract IIdGenerator IdGenerator { get; }
    public abstract IPaymentDatabase Payment { get; }
    public abstract IPersonDatabase Person { get; }
    public abstract ISessionDatabase Session { get; }
    public abstract IUserDatabase User { get; }
    public abstract IVerificationDatabase Verification { get; }
}


