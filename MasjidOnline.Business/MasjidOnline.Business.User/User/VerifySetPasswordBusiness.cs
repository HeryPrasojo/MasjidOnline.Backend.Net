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
using MasjidOnline.Entity.Session;
using MasjidOnline.Entity.User;
using MasjidOnline.Entity.Verification;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;
using Microsoft.Extensions.Options;

namespace MasjidOnline.Business.User.User;

public sealed class VerifySetPasswordBusiness(
    IAuthorizationBusiness _authorizationBusiness,
    IOptionsMonitor<UserOptions> _optionsMonitor,
    IService _service) : IVerifySetPasswordBusiness
{
    public async Task<Response<LoginResponse>> VerifyAsync(Model.Session.Session session, IData _data, VerifySetPasswordRequest? verifySetPasswordRequest)
    {
        _authorizationBusiness.AuthorizeAnonymous(session);

        verifySetPasswordRequest = _service.FieldValidator.ValidateRequired(verifySetPasswordRequest);

        verifySetPasswordRequest.CaptchaToken = _service.FieldValidator.ValidateRequired(verifySetPasswordRequest.CaptchaToken);
        verifySetPasswordRequest.Client = _service.FieldValidator.ValidateRequiredEnum(verifySetPasswordRequest.Client);
        verifySetPasswordRequest.ContactType = _service.FieldValidator.ValidateRequiredEnum(verifySetPasswordRequest.ContactType);
        verifySetPasswordRequest.Contact = _service.FieldValidator.ValidateRequiredTextDb255(verifySetPasswordRequest.Contact);
        verifySetPasswordRequest.Password = _service.FieldValidator.ValidateRequiredPassword(verifySetPasswordRequest.Password);
        verifySetPasswordRequest.Password2 = _service.FieldValidator.ValidateRequired(verifySetPasswordRequest.Password2);


        var verifySetPasswordRequestSigningPublicKey = _service.FieldValidator.ValidateRequiredBase64(verifySetPasswordRequest.SigningPublicKey, 44);
        var verifySetPasswordRequestIdentityPublicKey = _service.FieldValidator.ValidateRequiredBase64(verifySetPasswordRequest.IdentityPublicKey, 44);

        verifySetPasswordRequest.SignedPreKeyId = _service.FieldValidator.ValidateRequiredPlus(verifySetPasswordRequest.SignedPreKeyId);
        var verifySetPasswordRequestSignedPreKeyPublicKey = _service.FieldValidator.ValidateRequiredBase64(verifySetPasswordRequest.SignedPreKeyPublicKey, 44);
        var verifySetPasswordRequestSignedPreKeySignature = _service.FieldValidator.ValidateRequiredBase64(verifySetPasswordRequest.SignedPreKeySignature, 88);

        var verifySetPasswordRequestOneTimePreKeys = new Dictionary<int, byte[]>(32);
        verifySetPasswordRequest.OneTimePreKeys = _service.FieldValidator.ValidateRequired(verifySetPasswordRequest.OneTimePreKeys, 32);
        foreach (var oneTimePreKey in verifySetPasswordRequest.OneTimePreKeys)
        {
            var clientKeyId = _service.FieldValidator.ValidateRequiredPlus(oneTimePreKey.Id);
            var publicKey = _service.FieldValidator.ValidateRequiredBase64(oneTimePreKey.PublicKey, 44);
            verifySetPasswordRequestOneTimePreKeys.Add(clientKeyId, publicKey);
        }


        var codeBytes = _service.FieldValidator.ValidateRequiredBase64Url(verifySetPasswordRequest.PasswordCode, 126);

        if (verifySetPasswordRequest.Password != verifySetPasswordRequest.Password2)
            throw new InputInvalidException(nameof(verifySetPasswordRequest.Password2));


        var isCaptchaVerified = await _service.Captcha.VerifyVerifySetPasswordAsync(verifySetPasswordRequest.CaptchaToken);

        if (!isCaptchaVerified) throw new InputMismatchException(nameof(verifySetPasswordRequest.CaptchaToken));


        var codeDecrypted = _service.Encryption256kService.Decrypt(codeBytes);

        if (codeDecrypted == default) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));


        var contactType = Mapper.Mapper.User.ContactType[verifySetPasswordRequest.ContactType.Value];

        var verificationCode = await _data.Verification.VerificationCode.GetByCodeAsync(codeDecrypted);

        if (verificationCode == default) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));

        if (verificationCode.ContactType != contactType) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));

        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            verifySetPasswordRequest.Contact = _service.FieldValidator.ValidateRequiredEmailAddress(verifySetPasswordRequest.Contact);

            var verificationEmailAddress = await _data.Email.Email.GetAddressAsync(verificationCode.ContactId);

            if (verificationEmailAddress == default) throw new InputMismatchException(nameof(verifySetPasswordRequest.Contact));

            if (verificationEmailAddress != verifySetPasswordRequest.Contact) throw new InputMismatchException(nameof(verifySetPasswordRequest.Contact));
        }

        if (verificationCode.Type != VerificationCodeType.Password) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));

        if (verificationCode.UseDateTime.HasValue) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));


        var utcNow = DateTime.UtcNow;

        var expireDateTime = verificationCode.DateTime.AddMinutes(_optionsMonitor.CurrentValue.VerificationExpire);

        if (expireDateTime < utcNow) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));

        if (!session.IsUserAnonymous)
        {
            if (verificationCode.UserId != session.UserId) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));
        }


        var id = await _data.Verification.VerificationCode.GetLastIdByUserIdAsync(verificationCode.UserId);

        if (id == default) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));

        if (id != verificationCode.Id) throw new InputMismatchException(nameof(verifySetPasswordRequest.PasswordCode));


        if (verificationCode.ContactType == Entity.User.ContactType.Email)
        {
            var userId = await _data.User.UserEmail.GetUserIdAsync(verificationCode.ContactId);

            if (userId == default) throw new InputMismatchException(nameof(verifySetPasswordRequest.Contact));

            if (userId != verificationCode.UserId) throw new InputMismatchException(nameof(verifySetPasswordRequest.Contact));
        }


        var user = await _data.User.User.GetForSetPasswordAsync(verificationCode.UserId);

        if (user == default) throw new DataMismatchException(nameof(user));

        if (user.Status != UserStatus.Active) throw new DataMismatchException(nameof(user));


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


        var userPreferenceApplicationCulture = await _data.User.UserData.GetApplicationCultureAsync(verificationCode.UserId);

        userPreferenceApplicationCulture ??= ApplicationCulture.English;


        var personName = await _data.Person.Person.GetNameAsync(verificationCode.UserId);


        await _data.Transaction.BeginAsync(_data.User, _data.Audit, _data.Verification, _data.Session, _data.Event);

        var passwordBytes = _service.Hash512.Hash(verifySetPasswordRequest.Password);

        var passwordUser = _data.User.User.SetPassword(verificationCode.UserId, passwordBytes);

        await _data.Audit.UserLog.AddSetPasswordAsync(_data.IdGenerator.Audit.UserLogId, utcNow, verificationCode.UserId, passwordUser);


        _data.Verification.VerificationCode.SetUseDateTime(verificationCode.Id, utcNow);


        session.UserId = verificationCode.UserId;
        session.CultureInfo = Mapper.Mapper.Session.UserPreferenceApplicationCulture[userPreferenceApplicationCulture.Value];

        _data.Session.Session.SetForLogin(
            session.Id,
            session.UserId,
            utcNow,
            userPreferenceApplicationCulture,
            verifySetPasswordRequestSigningPublicKey,
            verifySetPasswordRequestIdentityPublicKey);


        var signedPreKey = new SignedPreKey
        {
            ClientKeyId = verifySetPasswordRequest.SignedPreKeyId.Value,
            Id = _data.IdGenerator.Session.SignedPreKeyId,
            PublicKey = verifySetPasswordRequestSignedPreKeyPublicKey,
            SessionId = session.Id,
            Signature = verifySetPasswordRequestSignedPreKeySignature,
        };

        await _data.Session.SignedPreKey.AddAsync(signedPreKey);


        var oneTimePreKeys = verifySetPasswordRequestOneTimePreKeys.Select(e => new OneTimePreKey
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
            Contact = verifySetPasswordRequest.Contact,
            ContactType = contactType,
            Id = _data.IdGenerator.Event.UserLoginId,
            IpAddress = verifySetPasswordRequest.IpAddress,
            LocationAltitude = verifySetPasswordRequest.LocationAltitude,
            LocationAltitudePrecision = verifySetPasswordRequest.LocationAltitudePrecision,
            LocationLatitude = verifySetPasswordRequest.LocationLatitude,
            LocationLongitude = verifySetPasswordRequest.LocationLongitude,
            LocationPrecision = verifySetPasswordRequest.LocationPrecision,
            Client = Mapper.Mapper.Event.UserLoginClient[verifySetPasswordRequest.Client.Value],
            SessionId = session.Id,
            UserAgent = verifySetPasswordRequest.UserAgent,
            UserId = session.UserId,
        };

        // todo change to _data.Event.UserVerifySetPassword
        await _data.Event.UserLogin.AddAsync(userLogin);

        await _data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
            Data = new()
            {
                ApplicationCulture = Mapper.Mapper.User.UserPreferenceApplicationCulture[userPreferenceApplicationCulture.Value],
                Permission = userInternalPermissionResponse,
                PersonName = personName,
                SessionId = session.Id,
                UserId = verificationCode.UserId,
                UserType = Mapper.Mapper.User.UserType[user.Type],
            },
        };
    }
}

