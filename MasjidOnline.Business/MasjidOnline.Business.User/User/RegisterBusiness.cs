using System;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.Model;
using MasjidOnline.Business.Model.Options;
using MasjidOnline.Business.Model.User;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.User.User;
using MasjidOnline.Business.User.Interface.User;
using MasjidOnline.Data.Interface;
using MasjidOnline.Entity.Verification;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;
using MasjidOnline.Service.Mail.Interface.Model;
using Microsoft.Extensions.Options;

namespace MasjidOnline.Business.User.User;

public sealed class RegisterBusiness(
    IOptionsMonitor<BusinessOptions> _optionsMonitor,
    IOptionsMonitor<UserOptions> _userOptionsMonitor,
    IAuthorizationBusiness _authorizationBusiness,
    IService _service) : IRegisterBusiness
{
    public async Task<Response> RegisterAsync(IData _data, Model.Session.Session session, RegisterRequest? registerRequest)
    {
        _authorizationBusiness.AuthorizeAnonymous(session);

        registerRequest = _service.FieldValidator.ValidateRequired(registerRequest);
        registerRequest.CaptchaToken = _service.FieldValidator.ValidateRequired(registerRequest.CaptchaToken);
        registerRequest.ContactType = _service.FieldValidator.ValidateRequiredEnum(registerRequest.ContactType);


        var contactType = Mapper.Mapper.User.ContactType[registerRequest.ContactType.Value];

        registerRequest.Contact = contactType switch
        {
            Entity.User.ContactType.Email => _service.FieldValidator.ValidateRequiredEmailAddress(registerRequest.Contact),
            _ => throw new InputInvalidException(nameof(registerRequest.Contact)),
        };


        var isCaptchaVerified = await _service.Captcha.VerifyRegisterAsync(registerRequest.CaptchaToken);

        if (!isCaptchaVerified) throw new InputMismatchException(nameof(registerRequest.CaptchaToken));


        await _data.Transaction.BeginAsync(_data.Email, _data.Verification);

        int contactId;

        if (contactType == Entity.User.ContactType.Email)
        {
            contactId = await _data.Email.Email.GetIdAsync(registerRequest.Contact);

            if (contactId == default)
            {
                contactId = _data.IdGenerator.Email.EmailId;

                var email = new Entity.Email.Email
                {
                    Address = registerRequest.Contact,
                    Id = contactId,
                };

                await _data.Email.Email.AddAsync(email);
            }
            else
            {
                var any = await _data.User.UserEmail.AnyAsync(contactId);

                if (any) throw new InputMismatchException(_service.Localization["Contact already exists", session.CultureInfo]);
            }
        }
        else throw new InputInvalidException(nameof(registerRequest.Contact));


        var verificationCode = new VerificationCode
        {
            ContactId = contactId,
            ContactType = contactType,
            Code = _service.Hash512.RandomByteArray,
            DateTime = DateTime.UtcNow,
            Id = _data.IdGenerator.Verification.VerificationCodeId,
            UserId = Constant.UserId.Anonymous,
            Type = VerificationCodeType.Register,
        };

        await _data.Verification.VerificationCode.AddAsync(verificationCode);

        await _data.Transaction.CommitAsync();


        var codeBase64Url = _service.Encryption256kService.EncryptBase64Url(verificationCode.Code.AsSpan());

        var businessOptions = _optionsMonitor.CurrentValue;
        var userOptions = _userOptionsMonitor.CurrentValue;

        var uri = businessOptions.Uri.WebOrigin + userOptions.RegisterEmailUrl + codeBase64Url;

        if (contactType == Entity.User.ContactType.Email)
        {
            var mailMessage = new MailMessage
            {
                BodyHtml = $"<p>Please use the following link to to continue signup: <a href='{uri}'>{uri}</a></p>",
                BodyText = "Please use the following link to continue signup: " + uri,
                Subject = "MasjidOnline Signup Email Verification",
                To = [new MailAddress(registerRequest.Contact, registerRequest.Contact)],
            };

            await _service.MailSender.SendMailAsync(mailMessage);
        }

        return new() { ResultCode = ResponseResultCode.Success };
    }
}
