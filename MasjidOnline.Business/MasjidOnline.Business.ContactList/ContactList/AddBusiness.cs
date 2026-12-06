using System;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Business.Model.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactList;

public class AddBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IAddBusiness
{
    public async Task<Response> AddAsync(Model.Session.Session session, IData data, AddRequest? addRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        addRequest = _service.FieldValidator.ValidateRequired(addRequest);
        addRequest.Contact = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.Contact);
        addRequest.Name = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.Name);


        var isContactEmailAddress = _service.FieldValidator.IsEmailAddress(addRequest.Contact);

        int? contactUserId = default;

        if (isContactEmailAddress)
        {
            contactUserId = await data.User.UserEmail.GetUserIdAsync(addRequest.Contact);
        }

        if (contactUserId == default) throw new InputMismatchException(nameof(addRequest.Contact));


        var anyExists = await data.ContactList.ContactList.AnyAsync(session.UserId, contactUserId!.Value);

        if (anyExists) throw new InputMismatchException(nameof(addRequest.Contact));


        await data.Transaction.BeginAsync(data.ContactList, data.Audit);

        var contactList = new Entity.ContactList.ContactList
        {
            ContactUserId = contactUserId,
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
                Email = addRequest.Contact,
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
