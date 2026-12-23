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

public sealed class DeleteBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IDeleteBusiness
{
    public async Task<Response> DeleteAsync(Model.Session.Session session, IData data, DeleteRequest? deleteRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        deleteRequest = _service.FieldValidator.ValidateRequired(deleteRequest);
        deleteRequest.Id = _service.FieldValidator.ValidateRequiredPlus(deleteRequest.Id);


        var contactListIds = await data.ContactList.ContactList.GetIdsByUserIdAsync(session.UserId);

        var contactListEmail = await data.ContactList.ContactListEmail.GetViewAsync(deleteRequest.Id.Value)
            ?? throw new InputMismatchException(nameof(deleteRequest.Id));

        if (!contactListIds.Contains(contactListEmail.ContactListId))
            throw new InputMismatchException(nameof(deleteRequest.Id));


        await data.Transaction.BeginAsync(data.ContactList, data.Audit);

        data.ContactList.ContactListEmail.Delete(deleteRequest.Id.Value);

        await data.Audit.ContactListEmail.AddDeleteAsync(
            data.IdGenerator.Audit.ContactListEmailLogId,
            System.DateTime.UtcNow,
            session.UserId,
            deleteRequest.Id.Value);

        await data.Transaction.CommitAsync();

        return new() { ResultCode = ResponseResultCode.Success };
    }
}
