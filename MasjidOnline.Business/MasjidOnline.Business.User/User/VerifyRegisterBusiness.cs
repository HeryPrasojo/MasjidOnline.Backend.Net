using System;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.Model.Authorization.UserInternalPermission;
using MasjidOnline.Business.Model.Options;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.User.User;
using MasjidOnline.Business.User.Interface.User;
using MasjidOnline.Data.Interface;
using MasjidOnline.Entity.Event;
using MasjidOnline.Entity.Person;
using MasjidOnline.Entity.User;
using MasjidOnline.Entity.Verification;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;
using Microsoft.Extensions.Options;

namespace MasjidOnline.Business.User.User;

public class VerifyRegisterBusiness(
    IOptionsMonitor<BusinessOptions> _optionsMonitor,
    IAuthorizationBusiness _authorizationBusiness,
    IService _service) : IVerifyRegisterBusiness
{
    public async Task<Response<LoginResponse>> VerifyAsync(Model.Session.Session session, IData _data, VerifyRegisterRequest? verifyRegisterRequest)
    {
        _authorizationBusiness.AuthorizeAnonymous(session);

        verifyRegisterRequest = _service.FieldValidator.ValidateRequired(verifyRegisterRequest);

        verifyRegisterRequest.CaptchaToken = _service.FieldValidator.ValidateRequired(verifyRegisterRequest.CaptchaToken);
        verifyRegisterRequest.Client = _service.FieldValidator.ValidateRequiredEnum(verifyRegisterRequest.Client);
        verifyRegisterRequest.ContactType = _service.FieldValidator.ValidateRequiredEnum(verifyRegisterRequest.ContactType);
        verifyRegisterRequest.Contact = _service.FieldValidator.ValidateRequiredTextDb255(verifyRegisterRequest.Contact);
        verifyRegisterRequest.IsAcceptAgreement = _service.FieldValidator.ValidateRequiredTrue(verifyRegisterRequest.IsAcceptAgreement);
        verifyRegisterRequest.Name = _service.FieldValidator.ValidateOptionalTextDb255(verifyRegisterRequest.Name);
        verifyRegisterRequest.Password = _service.FieldValidator.ValidateRequiredPassword(verifyRegisterRequest.Password);
        verifyRegisterRequest.Password2 = _service.FieldValidator.ValidateRequired(verifyRegisterRequest.Password2);

        var codeBytes = _service.FieldValidator.ValidateRequiredBase64Url(verifyRegisterRequest.RegisterCode, 126);


        if (verifyRegisterRequest.Password != verifyRegisterRequest.Password2)
            throw new InputInvalidException(nameof(verifyRegisterRequest.Password2));


        var isCaptchaVerified = await _service.Captcha.VerifyVerifyRegisterAsync(verifyRegisterRequest.CaptchaToken);

        if (!isCaptchaVerified) throw new InputMismatchException(nameof(verifyRegisterRequest.CaptchaToken));


        var codeDecrypted = _service.Encryption256kService.Decrypt(codeBytes);

        if (codeDecrypted == default) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));


        var contactType = Mapper.Mapper.User.ContactType[verifyRegisterRequest.ContactType.Value];

        var verificationCode = await _data.Verification.VerificationCode.GetByCodeAsync(codeDecrypted);

        if (verificationCode == default) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));

        if (verificationCode.ContactType != contactType) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));

        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            verificationCode.Contact = _service.FieldValidator.ValidateRequiredEmailAddress(verificationCode.Contact);
        }

        if (verificationCode.Contact != verifyRegisterRequest.Contact) throw new InputMismatchException(_service.Localization["Contact not match", session.CultureInfo]);

        if (verificationCode.Type != VerificationCodeType.Register) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));

        if (verificationCode.UseDateTime.HasValue) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));


        var utcNow = DateTime.UtcNow;

        var expireDateTime = verificationCode.DateTime.AddMinutes(_optionsMonitor.CurrentValue.VerificationExpire);

        if (expireDateTime < utcNow) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));


        var id = await _data.Verification.VerificationCode.GetLastIdByContactAsync(verificationCode.ContactType, verificationCode.Contact);

        if (id == default) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));

        if (id != verificationCode.Id) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));


        int emailId = default;

        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            emailId = await _data.Email.Email.GetIdAsync(verificationCode.Contact);

            if (emailId != default)
            {
                var any = await _data.User.UserEmail.AnyAsync(emailId);

                if (any) throw new DataMismatchException(nameof(verifyRegisterRequest.Contact));
            }
        }


        var userPreferenceApplicationCulture = await _data.User.UserData.GetApplicationCultureAsync(verificationCode.UserId);

        ForLoginResponse? userInternalPermissionResponse = default;

        var userInternalPermission = await _data.Authorization.UserInternalPermission.FirstOrDefaultAsync(verificationCode.UserId);

        if (userInternalPermission != default)
        {
            userInternalPermissionResponse = new()
            {
                AccountancyExpenditureAdd = userInternalPermission.AccountancyExpenditureAdd,
                AccountancyExpenditureApprove = userInternalPermission.AccountancyExpenditureApprove,

                DonationStatusApprove = userInternalPermission.DonationStatusApprove,
                DonationStatusRequest = userInternalPermission.DonationStatusRequest,

                UserInternalAdd = userInternalPermission.UserInternalAdd,
                UserInternalApprove = userInternalPermission.UserInternalApprove,

                UserInternalPermissionUpdate = userInternalPermission.UserInternalPermissionUpdate,
            };
        }


        await _data.Transaction.BeginAsync(_data.User, _data.Email, _data.Audit, _data.Person, _data.Verification, _data.Session, _data.Event);

        var user = new Entity.User.User
        {
            Id = _data.IdGenerator.User.UserId,
            Password = _service.Hash512.Hash(verifyRegisterRequest.Password),
            Status = UserStatus.Active,
            Type = Entity.User.UserType.External,
        };

        await _data.User.User.AddAsync(user);

        await _data.Audit.UserLog.AddAddAsync(_data.IdGenerator.Audit.UserLogId, utcNow, user.Id, user);


        int mainContactId;

        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            if (emailId == default)
            {
                emailId = _data.IdGenerator.Email.EmailId;

                var email = new Entity.Email.Email
                {
                    Address = verifyRegisterRequest.Contact,
                    Id = emailId,
                    Verified = "1",
                };

                await _data.Email.Email.AddAsync(email);
            }

            var userEmail = new UserEmail
            {
                EmailId = emailId,
                Id = _data.IdGenerator.User.UserEmailId,
                UserId = user.Id,
            };

            await _data.User.UserEmail.AddAsync(userEmail);

            await _data.Audit.UserEmailLog.AddAddAsync(_data.IdGenerator.Audit.UserEmailLogId, utcNow, user.Id, userEmail);

            mainContactId = userEmail.Id;
        }
        else throw new ErrorException(nameof(verificationCode.ContactType));


        var userData = new UserData
        {
            IsAcceptAgreement = verifyRegisterRequest.IsAcceptAgreement.Value,
            MainContactId = mainContactId,
            MainContactType = verificationCode.ContactType,
            UserId = user.Id,
        };

        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            userData.MainEmailId = mainContactId;
        }


        await _data.User.UserData.AddAsync(userData);

        await _data.Audit.UserDataLog.AddAddAsync(_data.IdGenerator.Audit.UserDataLogId, utcNow, user.Id, userData);


        var person = new Person
        {
            Id = _data.IdGenerator.Person.PersonId,
            Name = verifyRegisterRequest.Name,
            UserId = user.Id,
        };

        await _data.Person.Person.AddAsync(person);

        await _data.Audit.PersonLog.AddAddAsync(_data.IdGenerator.Audit.PersonLogId, utcNow, user.Id, person);


        _data.Verification.VerificationCode.SetUseDateTime(verificationCode.Id, utcNow);


        session.UserId = user.Id;

        if (userPreferenceApplicationCulture != default)
            session.CultureInfo = Mapper.Mapper.Session.UserPreferenceApplicationCulture[userPreferenceApplicationCulture.Value];

        _data.Session.Session.SetForLogin(session.Id, session.UserId, utcNow, userPreferenceApplicationCulture);


        var userLogin = new UserLogin
        {
            DateTime = utcNow,
            Contact = verifyRegisterRequest.Contact,
            ContactType = contactType,
            Id = _data.IdGenerator.Event.UserLoginId,
            IpAddress = verifyRegisterRequest.IpAddress,
            LocationAltitude = verifyRegisterRequest.LocationAltitude,
            LocationAltitudePrecision = verifyRegisterRequest.LocationAltitudePrecision,
            LocationLatitude = verifyRegisterRequest.LocationLatitude,
            LocationLongitude = verifyRegisterRequest.LocationLongitude,
            LocationPrecision = verifyRegisterRequest.LocationPrecision,
            Client = Mapper.Mapper.Event.UserLoginClient[verifyRegisterRequest.Client.Value],
            SessionId = session.Id,
            UserAgent = verifyRegisterRequest.UserAgent,
            UserId = session.UserId,
        };

        await _data.Event.UserLogin.AddAsync(userLogin);

        await _data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
            Data = new()
            {
                ApplicationCulture = (userPreferenceApplicationCulture == default)
                    ? null
                    : Mapper.Mapper.User.UserPreferenceApplicationCulture[userPreferenceApplicationCulture.Value],
                Permission = userInternalPermissionResponse,
                PersonName = person.Name,
                UserId = user.Id,
                UserType = Mapper.Mapper.User.UserType[user.Type],
            },
        };
    }
}

