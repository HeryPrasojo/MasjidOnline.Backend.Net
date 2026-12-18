using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList;

public sealed class ContactListBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IContactListBusiness
{
    public IContactListContactListBusiness ContactList { get; } = new ContactListContactListBusiness(_authorizationBusiness, _service);
    public IContactListEmailBusiness Email { get; } = new ContactListEmailBusiness(_authorizationBusiness, _service);
}
