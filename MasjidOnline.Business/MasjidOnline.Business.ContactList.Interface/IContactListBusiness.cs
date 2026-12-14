namespace MasjidOnline.Business.ContactList.Interface;

public interface IContactListBusiness
{
    IContactListContactListBusiness ContactList { get; }
    IContactListEmailBusiness Email { get; }
}
