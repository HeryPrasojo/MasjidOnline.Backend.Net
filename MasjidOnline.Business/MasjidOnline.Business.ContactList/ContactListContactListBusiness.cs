using MasjidOnline.Business.ContactList.ContactList;
using MasjidOnline.Business.ContactList.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList;

public class ContactListContactListBusiness(IService _service) : IContactListContactListBusiness
{
    public IAddBusiness Add { get; } = new AddBusiness(_service);
    public IGetTableBusiness GetTable { get; } = new GetTableBusiness(_service);
}
