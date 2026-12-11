using System.Threading.Tasks;
using MasjidOnline.Data.IdGenerators;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.IdGenerator;

namespace MasjidOnline.Data;

public class IdGenerator() : IIdGenerator
{
    private readonly AccountancyIdGenerator _accountancyIdGenerator = new();
    private readonly ApprovalIdGenerator _approvalIdGenerator = new();
    private readonly AuditIdGenerator _auditIdGenerator = new();
    private readonly AuthorizationIdGenerator _authorizationIdGenerator = new();
    private readonly ContactListIdGenerator _contactListIdGenerator = new();
    private readonly EventIdGenerator _eventIdGenerator = new();
    private readonly EmailIdGenerator _emailIdGenerator = new();
    private readonly DonationIdGenerator _DonationIdGenerator = new();
    private readonly PaymentIdGenerator _paymentIdGenerator = new();
    private readonly PersonIdGenerator _personIdGenerator = new();
    private readonly SessionIdGenerator _sessionIdGenerator = new();
    private readonly UserIdGenerator _userIdGenerator = new();
    private readonly VerificationIdGenerator _verificationIdGenerator = new();

    public IAccountancyIdGenerator Accountancy => _accountancyIdGenerator;
    public IApprovalIdGenerator Approval => _approvalIdGenerator;
    public IAuditIdGenerator Audit => _auditIdGenerator;
    public IAuthorizationIdGenerator Authorization => _authorizationIdGenerator;
    public IContactListIdGenerator ContactList => _contactListIdGenerator;
    public IEventIdGenerator Event => _eventIdGenerator;
    public IEmailIdGenerator Email => _emailIdGenerator;
    public IDonationIdGenerator Donation => _DonationIdGenerator;
    public IPaymentIdGenerator Payment => _paymentIdGenerator;
    public IPersonIdGenerator Person => _personIdGenerator;
    public ISessionIdGenerator Session => _sessionIdGenerator;
    public IUserIdGenerator User => _userIdGenerator;
    public IVerificationIdGenerator Verification => _verificationIdGenerator;

    public async Task InitializeAsync(IData _data)
    {
        await _accountancyIdGenerator.InitializeAsync(_data);
        await _approvalIdGenerator.InitializeAsync(_data);
        await _auditIdGenerator.InitializeAsync(_data);
        await _authorizationIdGenerator.InitializeAsync(_data);
        await _contactListIdGenerator.InitializeAsync(_data);
        await _eventIdGenerator.InitializeAsync(_data);
        await _emailIdGenerator.InitializeAsync(_data);
        await _DonationIdGenerator.InitializeAsync(_data);
        await _paymentIdGenerator.InitializeAsync(_data);
        await _personIdGenerator.InitializeAsync(_data);
        await _sessionIdGenerator.InitializeAsync(_data);
        await _userIdGenerator.InitializeAsync(_data);
        await _verificationIdGenerator.InitializeAsync(_data);
    }
}

