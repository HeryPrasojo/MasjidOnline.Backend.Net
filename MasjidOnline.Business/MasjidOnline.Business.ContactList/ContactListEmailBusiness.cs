using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.ContactListEmail;
using MasjidOnline.Business.ContactList.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactListEmail;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList;

public sealed class ContactListEmailBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IContactListEmailBusiness
{
    public IAddBusiness Add { get; } = new AddBusiness(_authorizationBusiness, _service);
    public IDeleteBusiness Delete { get; } = new DeleteBusiness(_authorizationBusiness, _service);
    public IGetViewBusiness GetView { get; } = new GetViewBusiness(_authorizationBusiness, _service);
    public ISaveBusiness Save { get; } = new SaveBusiness(_authorizationBusiness, _service);
}
