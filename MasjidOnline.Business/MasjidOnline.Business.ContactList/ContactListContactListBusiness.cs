using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.ContactList;
using MasjidOnline.Business.ContactList.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList;

public class ContactListContactListBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IContactListContactListBusiness
{
    public IAddBusiness Add { get; } = new AddBusiness(_authorizationBusiness, _service);
    public IDeleteBusiness Delete { get; } = new DeleteBusiness(_authorizationBusiness, _service);
    public IGetTableBusiness GetTable { get; } = new GetTableBusiness(_authorizationBusiness, _service);
    public IGetViewBusiness GetView { get; } = new GetViewBusiness(_authorizationBusiness, _service);
    public ISaveBusiness Save { get; } = new SaveBusiness(_authorizationBusiness, _service);
}
