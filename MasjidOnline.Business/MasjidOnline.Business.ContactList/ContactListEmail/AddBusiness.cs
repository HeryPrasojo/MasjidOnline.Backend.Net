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

public sealed class AddBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IAddBusiness
{
    public async Task<Response> AddAsync(Model.Session.Session session, IData _data, AddRequest? addRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        addRequest = _service.FieldValidator.ValidateRequired(addRequest);
        addRequest.ContactListId = _service.FieldValidator.ValidateRequiredPlus(addRequest.ContactListId);
        addRequest.Email = _service.FieldValidator.ValidateRequiredEmailAddress(addRequest.Email);


        var contactListIds = await _data.ContactList.ContactList.GetIdsByUserIdAsync(session.UserId);

        if (!contactListIds.Contains(addRequest.ContactListId.Value)) throw new InputMismatchException(nameof(addRequest.ContactListId));


        var emailId = await _data.Email.Email.GetIdAsync(addRequest.Email);

        if (emailId != default)
        {
            var any = await _data.ContactList.ContactListEmail.AnyAsync(contactListIds, emailId);

            if (any) throw new InputMismatchException(nameof(addRequest.Email));
        }


        await _data.Transaction.BeginAsync(_data.ContactList, _data.Email, _data.Audit);

        if (emailId == default)
        {
            emailId = _data.IdGenerator.Email.EmailId;

            await _data.Email.Email.AddAsync(new Entity.Email.Email
            {
                Address = addRequest.Email,
                Id = emailId,
            });
        }

        var contactListEmail = new Entity.ContactList.ContactListEmail
        {
            ContactListId = addRequest.ContactListId.Value,
            EmailId = emailId,
            Id = _data.IdGenerator.ContactList.ContactListEmailId,
        };

        await _data.ContactList.ContactListEmail.AddAsync(contactListEmail);

        await _data.Audit.ContactListEmail.AddAddAsync(
            _data.IdGenerator.Audit.ContactListEmailLogId,
            DateTime.UtcNow,
            session.UserId,
            contactListEmail);

        await _data.Transaction.CommitAsync();

        return new() { ResultCode = ResponseResultCode.Success };
    }
}
