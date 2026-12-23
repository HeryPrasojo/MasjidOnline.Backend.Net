using System;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactListEmail;
using MasjidOnline.Business.Model.ContactList.ContactListEmail;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactListEmail;

public sealed class SaveBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : ISaveBusiness
{
    public async Task<Response> SaveAsync(Model.Session.Session session, IData data, SaveRequest? saveRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        saveRequest = _service.FieldValidator.ValidateRequired(saveRequest);
        saveRequest.Id = _service.FieldValidator.ValidateRequiredPlus(saveRequest.Id);
        saveRequest.Email = _service.FieldValidator.ValidateRequiredEmailAddress(saveRequest.Email);


        var contactListIds = await data.ContactList.ContactList.GetIdsByUserIdAsync(session.UserId);

        var contactListEmailView = await data.ContactList.ContactListEmail.GetViewAsync(saveRequest.Id.Value)
            ?? throw new InputMismatchException(nameof(saveRequest.Id));

        if (!contactListIds.Contains(contactListEmailView.ContactListId))
            throw new InputMismatchException(nameof(saveRequest.Id));


        var emailId = await data.Email.Email.GetIdAsync(saveRequest.Email);

        if (emailId == contactListEmailView.EmailId) return new() { ResultCode = ResponseResultCode.Success };

        if (emailId != default)
        {
            var any = await data.ContactList.ContactListEmail.AnyAsync(contactListIds, emailId);

            if (any) throw new InputMismatchException(nameof(saveRequest.Email));
        }


        await data.Transaction.BeginAsync(data.ContactList, data.Email, data.Audit);

        if (emailId == default)
        {
            emailId = data.IdGenerator.Email.EmailId;

            var email = new Entity.Email.Email
            {
                Address = saveRequest.Email,
                Id = emailId,
            };

            await data.Email.Email.AddAsync(email);
        }

        var contactListEmail = new Entity.ContactList.ContactListEmail
        {
            ContactListId = contactListEmailView.ContactListId,
            EmailId = emailId,
            Id = contactListEmailView.Id,
        };

        data.ContactList.ContactListEmail.Update(contactListEmail);

        await data.Audit.ContactListEmail.AddSaveAsync(
            data.IdGenerator.Audit.ContactListEmailLogId,
            DateTime.UtcNow,
            session.UserId,
            contactListEmail);

        await data.Transaction.CommitAsync();

        return new() { ResultCode = ResponseResultCode.Success };
    }
}
