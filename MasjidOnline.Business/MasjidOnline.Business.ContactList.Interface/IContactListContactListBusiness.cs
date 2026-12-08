using MasjidOnline.Business.ContactList.Interface.ContactList;

namespace MasjidOnline.Business.ContactList.Interface;

public interface IContactListContactListBusiness
{
    IAddBusiness Add { get; }
    IDeleteBusiness Delete { get; }
    IGetTableBusiness GetTable { get; }
    IGetViewBusiness GetView { get; }
    ISaveBusiness Save { get; }
}
