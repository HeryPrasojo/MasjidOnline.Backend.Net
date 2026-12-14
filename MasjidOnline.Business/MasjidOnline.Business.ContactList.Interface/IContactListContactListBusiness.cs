using MasjidOnline.Business.ContactList.Interface.ContactList;

namespace MasjidOnline.Business.ContactList.Interface;

public interface IContactListContactListBusiness
{
    ContactList.IAddBusiness Add { get; }
    ContactListEmail.IAddBusiness EmailAdd { get; }
    IDeleteBusiness Delete { get; }
    IGetTableBusiness GetTable { get; }
    IGetViewBusiness GetView { get; }
    ISaveBusiness Save { get; }
}
