using System;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactList;

public sealed class AddBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IAddBusiness
{
    public async Task<Response> AddAsync(Model.Session.Session session, IData _data, AddRequest? addRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        addRequest = _service.FieldValidator.ValidateRequired(addRequest);
        addRequest.Contact = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.Contact);
        addRequest.Name = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.Name);


        var isContactEmailAddress = _service.FieldValidator.IsEmailAddress(addRequest.Contact);
        var emailId = default(int);

        var ids = await _data.ContactList.ContactList.GetIdsByUserIdAsync(session.UserId);

        if (isContactEmailAddress)
        {
            emailId = await _data.Email.Email.GetIdAsync(addRequest.Contact);

            if (emailId != default && ids.Any())
            {
                var any = await _data.ContactList.ContactListEmail.AnyAsync(ids, emailId);

                if (any) throw new InputMismatchException(nameof(addRequest.Contact));
            }
        }


        await _data.Transaction.BeginAsync(_data.ContactList, _data.Email, _data.Audit);

        if (isContactEmailAddress && emailId == default)
        {
            emailId = _data.IdGenerator.Email.EmailId;

            var email = new Entity.Email.Email
            {
                Address = addRequest.Contact,
                Id = emailId,
            };

            await _data.Email.Email.AddAsync(email);
        }

        var contactList = new Entity.ContactList.ContactList
        {
            Id = _data.IdGenerator.ContactList.ContactListId,
            Name = addRequest.Name,
            UserId = session.UserId,
        };

        await _data.ContactList.ContactList.AddAsync(contactList);

        await _data.Audit.ContactListLog.AddAddAsync(
            _data.IdGenerator.Audit.ContactListLogId,
            DateTime.UtcNow,
            session.UserId,
            contactList);

        if (isContactEmailAddress)
        {
            var contactListEmail = new Entity.ContactList.ContactListEmail
            {
                Id = _data.IdGenerator.ContactList.ContactListEmailId,
                ContactListId = contactList.Id,
                EmailId = emailId,
            };

            await _data.ContactList.ContactListEmail.AddAsync(contactListEmail);

            await _data.Audit.ContactListEmail.AddAddAsync(
                _data.IdGenerator.Audit.ContactListEmailLogId,
                DateTime.UtcNow,
                session.UserId,
                contactListEmail);
        }

        await _data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
        };
    }
}
