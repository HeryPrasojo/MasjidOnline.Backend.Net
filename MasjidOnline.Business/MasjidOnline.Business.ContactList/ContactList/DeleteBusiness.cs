using System;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Business.Model.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactList;

public class DeleteBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IDeleteBusiness
{
    public async Task<Response> DeleteAsync(
        Model.Session.Session session,
        IData data,
        DeleteRequest? deleteRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        deleteRequest = _service.FieldValidator.ValidateRequired(deleteRequest);
        deleteRequest.Id = _service.FieldValidator.ValidateRequiredPlus(deleteRequest.Id);


        var contactListView = await data.ContactList.ContactList.GetForDeleteAsync(session.UserId, deleteRequest.Id.Value)
            ?? throw new InputMismatchException($"{nameof(deleteRequest.Id)}: {deleteRequest.Id}");

        var contactList = new Entity.ContactList.ContactList
        {
            ContactUserId = contactListView.ContactUserId,
            Id = deleteRequest.Id.Value,
            Name = contactListView.Name,
            UserId = session.UserId,
        };

        var contactListEmails = (await data.ContactList.ContactListEmail.GetForDeleteAsync(contactList.Id))
            .Select(e => new Entity.ContactList.ContactListEmail
            {
                ContactListId = deleteRequest.Id.Value,
                Email = e.Email,
                Id = e.Id,
            }).ToArray();

        var utcNow = DateTime.UtcNow;


        await data.Transaction.BeginAsync(data.ContactList, data.Audit);

        await data.Audit.ContactListLog.AddDeleteAsync(
            data.IdGenerator.Audit.ContactListLogId,
            utcNow,
            session.UserId,
            contactList);

        await data.Audit.ContactListEmail.AddDeleteAsync(
            contactListEmails.Select(_ => data.IdGenerator.Audit.ContactListEmailLogId),
            utcNow,
            session.UserId,
            contactListEmails);

        await data.ContactList.ContactListEmail.DeleteAsync(deleteRequest.Id.Value);
        await data.ContactList.ContactList.DeleteAsync(session.UserId, deleteRequest.Id.Value);

        await data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
        };
    }
}