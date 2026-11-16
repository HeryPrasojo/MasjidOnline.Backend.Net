using MasjidOnline.Business.ContactList.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList;

public class ContactListBusiness(IService _service) : IContactListBusiness
{
    public IContactListContactListBusiness ContactList { get; } = new ContactListContactListBusiness(_service);
}
