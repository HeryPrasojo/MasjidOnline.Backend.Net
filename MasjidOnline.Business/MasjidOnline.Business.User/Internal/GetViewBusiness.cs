using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.User.Internal;
using MasjidOnline.Business.User.Interface.Internal;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.User.Internal;

public sealed class GetViewBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IGetViewBusiness
{
    public async Task<Response<ViewResponse>> GetAsync(
        Model.Session.Session session,
        IData _data,
        ViewRequest? viewRequest)
    {
        await _authorizationBusiness.User.Internal.AuthorizeGetAync(session, _data);


        viewRequest = _service.FieldValidator.ValidateRequired(viewRequest);
        viewRequest.Id = _service.FieldValidator.ValidateRequiredPlus(viewRequest.Id);


        var internalUser = await _data.User.InternalUser.GetFirstOrDefaultAsync(viewRequest.Id.Value)
            ?? throw new InputMismatchException($"{nameof(viewRequest.Id)}: {viewRequest.Id}");


        var userIds = new List<int>
        {
            internalUser.AddUserId,
            internalUser.UserId,
        };

        if (internalUser.UpdateUserId.HasValue) userIds.Add(internalUser.UpdateUserId.Value);

        var userDatas = await _data.User.UserData.GetForInternalUserViewAsync(userIds);


        var userEmailIds = new List<int>();

        var userData = userDatas.FirstOrDefault(e => e.UserId == internalUser.UserId)
            ?? throw new DataMismatchException(nameof(internalUser.UserId));

        var addUserData = userDatas.FirstOrDefault(e => e.UserId == internalUser.AddUserId)
            ?? throw new DataMismatchException(nameof(internalUser.AddUserId));

        var updateUserData = internalUser.UpdateUserId.HasValue
            ? userDatas.FirstOrDefault(e => e.UserId == internalUser.UpdateUserId)
                ?? throw new DataMismatchException(nameof(internalUser.UpdateUserId))
            : default;


        if (userData.MainContactType == Entity.User.ContactType.Email) userEmailIds.Add(userData.MainContactId);
        else throw new DataMismatchException(nameof(userData.MainContactType));

        if (addUserData.MainContactType == Entity.User.ContactType.Email) userEmailIds.Add(addUserData.MainContactId);
        else throw new DataMismatchException(nameof(addUserData.MainContactType));

        if (updateUserData != default)
        {
            if (updateUserData.MainContactType == Entity.User.ContactType.Email) userEmailIds.Add(updateUserData.MainContactId);
            else throw new DataMismatchException(nameof(updateUserData.MainContactType));
        }


        var persons = await _data.Person.Person.GetForInternalUserViewAsync(userIds)
            ?? throw new DataMismatchException(nameof(userIds));

        var person = persons.FirstOrDefault(e => e.UserId == internalUser.UserId)
            ?? throw new DataMismatchException(nameof(internalUser.UserId));

        var addPerson = persons.FirstOrDefault(e => e.UserId == internalUser.AddUserId)
            ?? throw new DataMismatchException(nameof(internalUser.AddUserId));

        var editPerson = internalUser.UpdateUserId.HasValue
            ? persons.FirstOrDefault(e => e.UserId == internalUser.UpdateUserId)
                ?? throw new DataMismatchException(nameof(internalUser.UpdateUserId))
            : default;


        var status = Mapper.Mapper.User.InternalUserStatus[internalUser.Status];

        if (!session.IsUserAnonymous)
        {
            var userType = await _data.User.User.GetTypeAsync(session.UserId);

            if (userType == Entity.User.UserType.Internal)
            {
                string? contact = default;
                string? addContact = default;
                string? editContact = default;

                Entity.User.ContactType contactType = default;
                Entity.User.ContactType addContactType = default;
                Entity.User.ContactType? editContactType = default;

                if (userEmailIds.Count > 0)
                {
                    var userEmails = await _data.User.UserEmail.GetForInternalUserViewAsync(userEmailIds);

                    var emailIds = userEmails.Select(e => e.EmailId);

                    var emails = await _data.Email.Email.GetForUserInternalViewAsync(emailIds);


                    var userUserEmail = userEmails.FirstOrDefault(e => e.Id == userData.MainContactId)
                        ?? throw new DataMismatchException($"{nameof(userData.MainContactId)}: {userData.MainContactId}");

                    var userEmail = emails.FirstOrDefault(e => e.Id == userUserEmail.EmailId)
                        ?? throw new DataMismatchException($"{nameof(userUserEmail.EmailId)}: {userUserEmail.EmailId}");

                    contact = userEmail.Address;
                    contactType = Entity.User.ContactType.Email;


                    var addUserEmail = userEmails.FirstOrDefault(e => e.Id == addUserData.MainContactId)
                        ?? throw new DataMismatchException($"{nameof(addUserData.MainContactId)}: {addUserData.MainContactId}");

                    var addEmail = emails.FirstOrDefault(e => e.Id == addUserEmail.EmailId)
                        ?? throw new DataMismatchException($"{nameof(addUserEmail.EmailId)}: {addUserEmail.EmailId}");

                    addContact = addEmail.Address;
                    addContactType = Entity.User.ContactType.Email;


                    if (updateUserData != default)
                    {
                        var updateUserEmail = userEmails.FirstOrDefault(e => e.Id == updateUserData.MainContactId)
                            ?? throw new DataMismatchException($"{nameof(updateUserData.MainContactId)}: {updateUserData.MainContactId}");

                        var updateEmail = emails.FirstOrDefault(e => e.Id == updateUserEmail.EmailId)
                            ?? throw new DataMismatchException($"{nameof(updateUserEmail.EmailId)}: {updateUserEmail.EmailId}");

                        editContact = updateEmail.Address;
                        editContactType = Entity.User.ContactType.Email;
                    }
                }

                if (contactType == default) throw new DataMismatchException(nameof(contactType));
                if (addContactType == default) throw new DataMismatchException(nameof(addContactType));

                return new()
                {
                    ResultCode = ResponseResultCode.Success,
                    Data = new()
                    {
                        AddContact = addContact,
                        AddContactType = _service.Localization[Mapper.Mapper.User.ContactType[addContactType], session.CultureInfo],
                        AddPersonName = addPerson.Name,
                        Contact = contact,
                        ContactType = _service.Localization[Mapper.Mapper.User.ContactType[contactType], session.CultureInfo],
                        DateTime = _service.Localization[internalUser.DateTime, session.CultureInfo, "yyyy MMM d, HH:mm"],
                        Description = internalUser.Description,
                        EditDateTime = _service.Localization[internalUser.UpdateDateTime, session.CultureInfo, "yyyy MMM d, HH:mm"],
                        EditContact = editContact,
                        EditContactType = editContactType.HasValue
                            ? _service.Localization[Mapper.Mapper.User.ContactType[editContactType.Value], session.CultureInfo]
                            : default,
                        EditPersonName = editPerson?.Name,
                        PersonName = person.Name,
                        Status = status,
                        StatusText = _service.Localization[status, session.CultureInfo],
                        UserId = internalUser.UserId,
                    },
                };
            }
        }

        return new()
        {
            ResultCode = ResponseResultCode.Success,
            Data = new()
            {
                AddPersonName = addPerson.Name,
                DateTime = _service.Localization[internalUser.DateTime, session.CultureInfo, "yyyy MMM d, HH:mm"],
                Description = internalUser.Description,
                EditDateTime = _service.Localization[internalUser.UpdateDateTime, session.CultureInfo, "yyyy MMM d, HH:mm"],
                EditPersonName = editPerson?.Name,
                PersonName = person.Name,
                Status = status,
                StatusText = _service.Localization[Mapper.Mapper.User.InternalUserStatus[internalUser.Status], session.CultureInfo],
                UserId = internalUser.UserId,
            },
        };
    }
}
