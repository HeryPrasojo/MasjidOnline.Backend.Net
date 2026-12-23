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

        var contactList = await data.ContactList.ContactList.GetViewAsync(viewRequest.Id.Value, session.UserId)
            ?? throw new InputMismatchException($"{nameof(viewRequest.Id)}: {viewRequest.Id}");

        var contactLists = await data.ContactList.ContactListEmail.GetViewsAsync(contactList.Id);

        var emailIds = contactLists.Select(e => e.EmailId);

        var emails = await data.Email.Email.GetForContactListViewAsync(emailIds);

        return new()
        {
            ResultCode = ResponseResultCode.Success,
            Data = new()
            {
                Emails = contactLists.Select(e =>
                {
                    var email = emails.FirstOrDefault(emailView => emailView.Id == e.EmailId)
                        ?? throw new DataMismatchException($"EmailId: {e.EmailId}");

                    return new ViewEmailResponse
                    {
                        Id = e.Id,
                        Email = email.Address,
                    };
                }),
                Id = contactList.Id,
                Name = contactList.Name,
            },
        };
    }
}