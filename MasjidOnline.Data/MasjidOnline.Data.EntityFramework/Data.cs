using System;
using MasjidOnline.Data.EntityFramework.Databases;
using MasjidOnline.Data.EntityFramework.DataContext;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.Databases;
using MasjidOnline.Library.Extensions;

namespace MasjidOnline.Data.EntityFramework;

public class Data(IServiceProvider _serviceProvider) : MasjidOnline.Data.Data()
{
    private IAccountancyDatabase? _accountancyDatabase;
    private IApprovalDatabase? _approvalDatabase;
    private IAuditDatabase? _auditDatabase;
    private IAuthorizationDatabase? _authorizationDatabase;
    private IChatDatabase? _chatDatabase;
    private ICaptchaDatabase? _captchaDatabase;
    private ICryptDatabase? _cryptDatabase;
    private IContactListDatabase? _contactListDatabase;
    private IEventDatabase? _eventDatabase;
    private IEmailDatabase? _emailDatabase;
    private IIdGenerator? _idGenerator;
    private IDonationDatabase? _DonationDatabase;
    private IPaymentDatabase? _paymentDatabase;
    private IPersonDatabase? _personDatabase;
    private ISessionDatabase? _sessionDatabase;
    private IUserDatabase? _userDatabase;
    private IVerificationDatabase? _verificationDatabase;

    public override IAccountancyDatabase Accountancy
    {
        get
        {
            if (_accountancyDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<AccountancyDataContext>();

                _accountancyDatabase = new AccountancyDatabase(dataContext);
            }

            return _accountancyDatabase;
        }
    }

    public override IApprovalDatabase Approval
    {
        get
        {
            if (_approvalDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<ApprovalDataContext>();

                _approvalDatabase = new ApprovalDatabase(dataContext);
            }

            return _approvalDatabase;
        }
    }

    public override IAuditDatabase Audit
    {
        get
        {
            if (_auditDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<AuditDataContext>();

                _auditDatabase = new AuditDatabase(dataContext);
            }

            return _auditDatabase;
        }
    }

    public override IAuthorizationDatabase Authorization
    {
        get
        {
            if (_authorizationDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<AuthorizationDataContext>();

                _authorizationDatabase = new AuthorizationDatabase(dataContext);
            }

            return _authorizationDatabase;
        }
    }

    public override IChatDatabase Chat
    {
        get
        {
            if (_chatDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<ChatDataContext>();

                _chatDatabase = new ChatDatabase(dataContext);
            }

            return _chatDatabase;
        }
    }

    public override ICaptchaDatabase Captcha
    {
        get
        {
            if (_captchaDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<CaptchaDataContext>();

                _captchaDatabase = new CaptchaDatabase(dataContext);
            }

            return _captchaDatabase;
        }
    }

    public override ICryptDatabase Crypt
    {
        get
        {
            if (_cryptDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<CryptDataContext>();

                _cryptDatabase = new CryptDatabase(dataContext);
            }

            return _cryptDatabase;
        }
    }

    public override IContactListDatabase ContactList
    {
        get
        {
            if (_contactListDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<ContactListDataContext>();

                _contactListDatabase = new ContactListDatabase(dataContext);
            }

            return _contactListDatabase;
        }
    }

    public override IDonationDatabase Donation
    {
        get
        {
            if (_DonationDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<DonationDataContext>();

                _DonationDatabase = new DonationDatabase(dataContext);
            }

            return _DonationDatabase;
        }
    }

    public override IEmailDatabase Email
    {
        get
        {
            if (_emailDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<EmailDataContext>();

                _emailDatabase = new EmailDatabase(dataContext);
            }

            return _emailDatabase;
        }
    }

    public override IEventDatabase Event
    {
        get
        {
            if (_eventDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<EventDataContext>();

                _eventDatabase = new EventDatabase(dataContext);
            }

            return _eventDatabase;
        }
    }

    public override IIdGenerator IdGenerator
    {
        get
        {
            if (_idGenerator == default)
            {
                _idGenerator = _serviceProvider.GetServiceOrThrow<IIdGenerator>();
            }

            return _idGenerator;
        }
    }

    public override IPaymentDatabase Payment
    {
        get
        {
            if (_paymentDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<PaymentDataContext>();

                _paymentDatabase = new PaymentDatabase(dataContext);
            }

            return _paymentDatabase;
        }
    }

    public override IPersonDatabase Person
    {
        get
        {
            if (_personDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<PersonDataContext>();

                _personDatabase = new PersonDatabase(dataContext);
            }

            return _personDatabase;
        }
    }

    public override ISessionDatabase Session
    {
        get
        {
            if (_sessionDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<SessionDataContext>();

                _sessionDatabase = new SessionDatabase(dataContext);
            }

            return _sessionDatabase;
        }
    }

    public override IUserDatabase User
    {
        get
        {
            if (_userDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<UserDataContext>();

                _userDatabase = new UserDatabase(dataContext);
            }

            return _userDatabase;
        }
    }

    public override IVerificationDatabase Verification
    {
        get
        {
            if (_verificationDatabase == default)
            {
                var dataContext = _serviceProvider.GetServiceOrThrow<VerificationDataContext>();

                _verificationDatabase = new VerificationDatabase(dataContext);
            }

            return _verificationDatabase;
        }
    }
}


