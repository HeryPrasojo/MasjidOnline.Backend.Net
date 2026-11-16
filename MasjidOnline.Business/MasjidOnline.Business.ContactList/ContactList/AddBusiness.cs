using System.Threading.Tasks;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Business.Model.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactList;

public class AddBusiness(IService _service) : IAddBusiness
{
    public async Task<Response> AddAsync(Model.Session.Session session, IData data, AddRequest? addRequest)
    {
        addRequest = _service.FieldValidator.ValidateRequired(addRequest);
        addRequest.ContactType = _service.FieldValidator.ValidateRequiredEnum(addRequest.ContactType);
        addRequest.Contact = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.Contact);
        addRequest.NickName = _service.FieldValidator.ValidateRequiredTextDb255(addRequest.NickName);

        var contactUserId = addRequest.ContactType.Value switch
        {
            Model.User.User.ContactType.Email => await data.User.UserEmail.GetUserIdAsync(addRequest.Contact),
            _ => throw new InputMismatchException(nameof(addRequest.ContactType)),
        };

        if (contactUserId == default) throw new InputMismatchException(nameof(addRequest.Contact));


        var anyExists = await data.ContactList.ContactList.AnyAsync(session.UserId, contactUserId);

        if (anyExists) throw new InputMismatchException(nameof(addRequest.Contact));


        await data.Transaction.BeginAsync(data.ContactList);

        var contactList = new Entity.ContactList.ContactList
        {
            ContactUserId = contactUserId,
            Id = data.IdGenerator.ContactList.ContactListId,
            NickName = addRequest.NickName,
            UserId = session.UserId,
        };

        await data.ContactList.ContactList.AddAsync(contactList);

        await data.Transaction.CommitAsync();

        return new()
        {
            ResultCode = ResponseResultCode.Success,
        };
    }
}
