using MasjidOnline.Business.ContactList.Interface.ContactListEmail;

namespace MasjidOnline.Business.ContactList.Interface;

public interface IContactListEmailBusiness
{
    IAddBusiness Add { get; }
    IGetViewBusiness GetView { get; }
    ISaveBusiness Save { get; }
}
