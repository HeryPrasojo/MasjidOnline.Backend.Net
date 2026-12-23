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

public sealed class DeleteBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IDeleteBusiness
{
    public async Task<Response> DeleteAsync(
        Model.Session.Session session,
        IData data,
        DeleteRequest? deleteRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        deleteRequest = _service.FieldValidator.ValidateRequired(deleteRequest);
        deleteRequest.Id = _service.FieldValidator.ValidateRequiredPlus(deleteRequest.Id);


        var any = await data.ContactList.ContactList.AnyAsync(deleteRequest.Id.Value, session.UserId);

        if (!any) throw new InputMismatchException($"{nameof(deleteRequest.Id)}: {deleteRequest.Id}");


        var contactList = new Entity.ContactList.ContactList
        {
            Id = deleteRequest.Id.Value,
            UserId = session.UserId,
        };

        var contactListEmailIds = await data.ContactList.ContactListEmail.GetIdsByContactListIdAsync(contactList.Id);

        var utcNow = DateTime.UtcNow;


        await data.Transaction.BeginAsync(data.ContactList, data.Audit);

        await data.ContactList.ContactList.DeleteAsync(deleteRequest.Id.Value, session.UserId);

        await data.ContactList.ContactListEmail.DeleteAsync(deleteRequest.Id.Value);

        await data.Audit.ContactListLog.AddDeleteAsync(
            data.IdGenerator.Audit.ContactListLogId,
            utcNow,
            session.UserId,
            contactList);

        await data.Audit.ContactListEmail.AddDeleteAsync(
            contactListEmailIds.Select(_ => data.IdGenerator.Audit.ContactListEmailLogId),
            utcNow,
            session.UserId,
            contactListEmailIds);

        await data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
        };
    }
}