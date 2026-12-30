using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.Model.Authorization.UserInternalPermission;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.User;
using MasjidOnline.Business.Model.User.User;
using MasjidOnline.Business.User.Interface.User;
using MasjidOnline.Data.Interface;
using MasjidOnline.Entity.Event;
using MasjidOnline.Entity.Person;
using MasjidOnline.Entity.Session;
using MasjidOnline.Entity.User;
using MasjidOnline.Entity.Verification;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;
using Microsoft.Extensions.Options;

namespace MasjidOnline.Business.User.User;

public sealed class VerifyRegisterBusiness(
    IOptionsMonitor<UserOptions> _optionsMonitor,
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

        var verifyRegisterRequestSigningPublicKey = _service.FieldValidator.ValidateRequiredBase64(verifyRegisterRequest.SigningPublicKey, 44);
        var verifyRegisterRequestIdentityPublicKey = _service.FieldValidator.ValidateRequiredBase64(verifyRegisterRequest.IdentityPublicKey, 44);

        verifyRegisterRequest.SignedPreKeyId = _service.FieldValidator.ValidateRequiredPlus(verifyRegisterRequest.SignedPreKeyId);
        var verifyRegisterRequestSignedPreKeyPublicKey = _service.FieldValidator.ValidateRequiredBase64(verifyRegisterRequest.SignedPreKeyPublicKey, 44);
        var verifyRegisterRequestSignedPreKeySignature = _service.FieldValidator.ValidateRequiredBase64(verifyRegisterRequest.SignedPreKeySignature, 88);

        var verifyRegisterRequestOneTimePreKeys = new Dictionary<int, byte[]>(32);
        verifyRegisterRequest.OneTimePreKeys = _service.FieldValidator.ValidateRequired(verifyRegisterRequest.OneTimePreKeys, 32);
        foreach (var oneTimePreKey in verifyRegisterRequest.OneTimePreKeys)
        {
            var clientKeyId = _service.FieldValidator.ValidateRequiredPlus(oneTimePreKey.Id);
            var publicKey = _service.FieldValidator.ValidateRequiredBase64(oneTimePreKey.PublicKey, 44);
            verifyRegisterRequestOneTimePreKeys.Add(clientKeyId, publicKey);
        }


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

        int verifyRegisterRequestContactId = default;

        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            verifyRegisterRequest.Contact = _service.FieldValidator.ValidateRequiredEmailAddress(verifyRegisterRequest.Contact);

            verifyRegisterRequestContactId = await _data.Email.Email.GetIdAsync(verifyRegisterRequest.Contact);

            if (verifyRegisterRequestContactId == default)
                throw new InputMismatchException(_service.Localization["Contact not match", session.CultureInfo]);

            if (verifyRegisterRequestContactId != verificationCode.ContactId)
                throw new InputMismatchException(_service.Localization["Contact not match", session.CultureInfo]);
        }


        if (verificationCode.Type != VerificationCodeType.Register) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));

        if (verificationCode.UseDateTime.HasValue) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));


        var utcNow = DateTime.UtcNow;

        var expireDateTime = verificationCode.DateTime.AddMinutes(_optionsMonitor.CurrentValue.VerificationExpire);

        if (expireDateTime < utcNow) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));


        var id = await _data.Verification.VerificationCode.GetLastIdByContactAsync(verificationCode.ContactType, verificationCode.ContactId);

        if (id == default) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));

        if (id != verificationCode.Id) throw new InputMismatchException(nameof(verifyRegisterRequest.RegisterCode));


        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            var any = await _data.User.UserEmail.AnyAsync(verifyRegisterRequestContactId);

            if (any) throw new DataMismatchException(nameof(verifyRegisterRequest.Contact));
        }


        var userPreferenceApplicationCulture = await _data.User.UserData.GetApplicationCultureAsync(verificationCode.UserId);

        userPreferenceApplicationCulture ??= ApplicationCulture.English;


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
            var userEmail = new UserEmail
            {
                EmailId = verifyRegisterRequestContactId,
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
        session.CultureInfo = Mapper.Mapper.Session.UserPreferenceApplicationCulture[userPreferenceApplicationCulture.Value];

        _data.Session.Session.SetForLogin(
            session.Id,
            session.UserId,
            utcNow,
            userPreferenceApplicationCulture,
            verifyRegisterRequestSigningPublicKey,
            verifyRegisterRequestIdentityPublicKey);


        var signedPreKey = new SignedPreKey
        {
            ClientKeyId = verifyRegisterRequest.SignedPreKeyId.Value,
            Id = _data.IdGenerator.Session.SignedPreKeyId,
            PublicKey = verifyRegisterRequestSignedPreKeyPublicKey,
            SessionId = session.Id,
            Signature = verifyRegisterRequestSignedPreKeySignature,
        };

        await _data.Session.SignedPreKey.AddAsync(signedPreKey);


        var oneTimePreKeys = verifyRegisterRequestOneTimePreKeys.Select(e => new OneTimePreKey
        {
            ClientKeyId = e.Key,
            Id = _data.IdGenerator.Session.OneTimePreKeyId,
            PublicKey = e.Value,
            SessionId = session.Id,
        });

        await _data.Session.OneTimePreKey.AddAsync(oneTimePreKeys);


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

        // todo change to _data.Event.UserVerifyRegister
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
                SessionId = session.Id,
                UserId = user.Id,
                UserType = Mapper.Mapper.User.UserType[user.Type],
            },
        };
    }
}

