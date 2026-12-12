namespace MasjidOnline.Entity.ContactList;

public class ContactListEmail
{
    public required int Id { get; set; }
    public int ContactListId { get; set; }
    public int EmailId { get; set; }
}
