using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.Model.Authorization.UserInternalPermission;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.User.User;
using MasjidOnline.Business.User.Interface.User;
using MasjidOnline.Data.Interface;
using MasjidOnline.Entity.Event;
using MasjidOnline.Entity.Session;
using MasjidOnline.Entity.User;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.User.User;

public sealed class LoginBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : ILoginBusiness
{
    public async Task<Response<LoginResponse>> LoginAsync(IData _data, Model.Session.Session session, LoginRequest? loginRequest)
    {
        _authorizationBusiness.AuthorizeAnonymous(session);

        loginRequest = _service.FieldValidator.ValidateRequired(loginRequest);

        loginRequest.CaptchaToken = _service.FieldValidator.ValidateRequired(loginRequest.CaptchaToken);
        loginRequest.Client = _service.FieldValidator.ValidateRequiredEnum(loginRequest.Client);
        loginRequest.ContactType = _service.FieldValidator.ValidateRequiredEnum(loginRequest.ContactType);
        loginRequest.Password = _service.FieldValidator.ValidateRequiredTextDb255(loginRequest.Password);

        var loginRequestSigningPublicKey = _service.FieldValidator.ValidateRequiredBase64(loginRequest.SigningPublicKey, 44);
        var loginRequestIdentityPublicKey = _service.FieldValidator.ValidateRequiredBase64(loginRequest.IdentityPublicKey, 44);

        loginRequest.SignedPreKeyId = _service.FieldValidator.ValidateRequiredPlus(loginRequest.SignedPreKeyId);
        var loginRequestSignedPreKeyPublicKey = _service.FieldValidator.ValidateRequiredBase64(loginRequest.SignedPreKeyPublicKey, 44);
        var loginRequestSignedPreKeySignature = _service.FieldValidator.ValidateRequiredBase64(loginRequest.SignedPreKeySignature, 88);

        var loginRequestOneTimePreKeys = new Dictionary<int, byte[]>(32);
        loginRequest.OneTimePreKeys = _service.FieldValidator.ValidateRequired(loginRequest.OneTimePreKeys, 32);
        foreach (var oneTimePreKey in loginRequest.OneTimePreKeys)
        {
            var clientKeyId = _service.FieldValidator.ValidateRequiredPlus(oneTimePreKey.Id);
            var publicKey = _service.FieldValidator.ValidateRequiredBase64(oneTimePreKey.PublicKey, 44);
            loginRequestOneTimePreKeys.Add(clientKeyId, publicKey);
        }


        var contactType = Mapper.Mapper.User.ContactType[loginRequest.ContactType.Value];

        loginRequest.Contact = contactType switch
        {
            Entity.User.ContactType.Email => _service.FieldValidator.ValidateRequiredEmailAddress(loginRequest.Contact),
            _ => throw new InputInvalidException(nameof(loginRequest.Contact)),
        };


        var isCaptchaVerified = await _service.Captcha.VerifyLoginAsync(loginRequest.CaptchaToken);

        if (!isCaptchaVerified) throw new InputMismatchException(nameof(loginRequest.CaptchaToken));


        int userId;

        if (contactType == Entity.User.ContactType.Email)
        {
            var emailId = await _data.Email.Email.GetIdAsync(loginRequest.Contact);

            if (emailId == default) throw new InputMismatchException(nameof(loginRequest.Contact));


            userId = await _data.User.UserEmail.GetUserIdAsync(emailId);

            if (userId == default) throw new InputMismatchException(nameof(loginRequest.Contact));
        }
        else
        {
            throw new ErrorException(nameof(contactType));
        }


        var user = await _data.User.User.GetForLoginAsync(userId);

        if (user == default) throw new InputMismatchException(nameof(loginRequest.Contact) + " or " + nameof(loginRequest.Password));

        if (user.Status != UserStatus.Active) throw new InputMismatchException(nameof(user.Status));

        if (user.Password == default) throw new InputMismatchException(nameof(user.Password));


        var requestPasswordHashBytes = _service.Hash512.Hash(loginRequest.Password);

        if (!requestPasswordHashBytes.SequenceEqual(user.Password))
            throw new InputMismatchException(nameof(loginRequest.Contact) + " or " + nameof(loginRequest.Password));


        var personName = await _data.Person.Person.GetNameAsync(userId);


        ForLoginResponse? userInternalPermissionResponse = default;

        var userInternalPermission = await _data.Authorization.UserInternalPermission.FirstOrDefaultAsync(userId);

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


        var userPreferenceApplicationCulture = await _data.User.UserData.GetApplicationCultureAsync(userId);

        userPreferenceApplicationCulture ??= ApplicationCulture.English;


        await _data.Transaction.BeginAsync(_data.Session, _data.Event);

        var utcNow = DateTime.UtcNow;

        session.UserId = userId;
        session.CultureInfo = Mapper.Mapper.Session.UserPreferenceApplicationCulture[userPreferenceApplicationCulture.Value];

        _data.Session.Session.SetForLogin(
            session.Id,
            session.UserId,
            utcNow,
            userPreferenceApplicationCulture,
            loginRequestSigningPublicKey,
            loginRequestIdentityPublicKey);


        var signedPreKey = new SignedPreKey
        {
            ClientKeyId = loginRequest.SignedPreKeyId.Value,
            Id = _data.IdGenerator.Session.SignedPreKeyId,
            PublicKey = loginRequestSignedPreKeyPublicKey,
            SessionId = session.Id,
            Signature = loginRequestSignedPreKeySignature,
        };

        await _data.Session.SignedPreKey.AddAsync(signedPreKey);


        var oneTimePreKeys = loginRequestOneTimePreKeys.Select(e => new OneTimePreKey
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
            Contact = loginRequest.Contact,
            ContactType = contactType,
            Id = _data.IdGenerator.Event.UserLoginId,
            IpAddress = loginRequest.IpAddress,
            LocationAltitude = loginRequest.LocationAltitude,
            LocationAltitudePrecision = loginRequest.LocationAltitudePrecision,
            LocationLatitude = loginRequest.LocationLatitude,
            LocationLongitude = loginRequest.LocationLongitude,
            LocationPrecision = loginRequest.LocationPrecision,
            Client = Mapper.Mapper.Event.UserLoginClient[loginRequest.Client.Value],
            SessionId = session.Id,
            UserAgent = loginRequest.UserAgent,
            UserId = session.UserId,
        };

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
                UserId = userId,
                UserType = Mapper.Mapper.User.UserType[user.Type],
            },
        };
    }
}

