using System;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactList;

public sealed class SaveBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : ISaveBusiness
{
    public async Task<Response> SaveAsync(
        Model.Session.Session session,
        IData data,
        SaveRequest? saveRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        saveRequest = _service.FieldValidator.ValidateRequired(saveRequest);
        saveRequest.Id = _service.FieldValidator.ValidateRequiredPlus(saveRequest.Id);
        saveRequest.Name = _service.FieldValidator.ValidateRequiredTextDb255(saveRequest.Name);

        var contactListView = await data.ContactList.ContactList.GetForSaveAsync(saveRequest.Id.Value, session.UserId)
            ?? throw new InputMismatchException($"{nameof(saveRequest.Id)}: {saveRequest.Id}");

        if (contactListView.Name == saveRequest.Name) return new()
        {
            ResultCode = ResponseResultCode.Success,
        };



        var contactList = new Entity.ContactList.ContactList
        {
            Id = saveRequest.Id.Value,
            Name = saveRequest.Name,
        };

        await data.Transaction.BeginAsync(data.ContactList, data.Audit);

        data.ContactList.ContactList.Update(contactList);

        await data.Audit.ContactListLog.AddSaveAsync(
            data.IdGenerator.Audit.ContactListLogId,
            DateTime.UtcNow,
            session.UserId,
            contactList);

        await data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
        };
    }
}
