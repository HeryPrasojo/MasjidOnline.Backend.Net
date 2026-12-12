using System;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Business.Model.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactList;

public class AddBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IAddBusiness
{
    // todo rename data to _data
    public async Task<Response> AddAsync(Model.Session.Session session, IData data, AddRequest? addRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        addRequest = _service.FieldValidator.ValidateRequired(addRequest);
        addRequest.Contact = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.Contact);
        addRequest.Name = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.Name);


        var isContactEmailAddress = _service.FieldValidator.IsEmailAddress(addRequest.Contact);
        var emailId = default(int);

        var ids = await data.ContactList.ContactList.GetIdsByUserIdAsync(session.UserId);

        if (isContactEmailAddress)
        {
            emailId = await data.Email.Email.GetIdAsync(addRequest.Contact);

            if (emailId != default && ids.Any())
            {
                var any = await data.ContactList.ContactListEmail.AnyAsync(ids, emailId);

                if (any) return new() { ResultCode = ResponseResultCode.InputMismatch };
            }
        }


        await data.Transaction.BeginAsync(data.ContactList, data.Email, data.Audit);

        if (isContactEmailAddress && emailId == default)
        {
            emailId = data.IdGenerator.Email.EmailId;

            var email = new Entity.Email.Email
            {
                Address = addRequest.Contact,
                Id = emailId,
                Verified = "1",
            };

            await data.Email.Email.AddAsync(email);
        }

        var contactList = new Entity.ContactList.ContactList
        {
            Id = data.IdGenerator.ContactList.ContactListId,
            Name = addRequest.Name,
            UserId = session.UserId,
        };

        await data.ContactList.ContactList.AddAsync(contactList);

        await data.Audit.ContactListLog.AddAddAsync(
            data.IdGenerator.Audit.ContactListLogId,
            DateTime.UtcNow,
            session.UserId,
            contactList);

        if (isContactEmailAddress)
        {
            var contactListEmail = new Entity.ContactList.ContactListEmail
            {
                Id = data.IdGenerator.ContactList.ContactListId,
                ContactListId = contactList.Id,
                EmailId = emailId,
            };

            await data.ContactList.ContactListEmail.AddAsync(contactListEmail);

            await data.Audit.ContactListEmail.AddAddAsync(
                data.IdGenerator.Audit.ContactListEmailLogId,
                DateTime.UtcNow,
                session.UserId,
                contactListEmail);
        }

        await data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
        };
    }
}
