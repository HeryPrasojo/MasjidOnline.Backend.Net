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

public sealed class GetViewBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IGetViewBusiness
{
    public async Task<Response<ViewResponse>> GetAsync(
        Model.Session.Session session,
        IData data,
        ViewRequest? viewRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        viewRequest = _service.FieldValidator.ValidateRequired(viewRequest);
        viewRequest.Id = _service.FieldValidator.ValidateRequiredPlus(viewRequest.Id);


        var contactListIds = await data.ContactList.ContactList.GetIdsByUserIdAsync(session.UserId);

        var contactListEmail = await data.ContactList.ContactListEmail.GetViewAsync(viewRequest.Id.Value)
            ?? throw new InputMismatchException(nameof(viewRequest.Id));

        if (!contactListIds.Contains(contactListEmail.ContactListId))
            throw new InputMismatchException(nameof(viewRequest.Id));

        var email = await data.Email.Email.GetAddressAsync(contactListEmail.EmailId)
            ?? throw new DataMismatchException(nameof(contactListEmail.EmailId));

        return new()
        {
            ResultCode = ResponseResultCode.Success,
            Data = new()
            {
                Email = email,
                Id = contactListEmail.Id,
            },
        };
    }
}
