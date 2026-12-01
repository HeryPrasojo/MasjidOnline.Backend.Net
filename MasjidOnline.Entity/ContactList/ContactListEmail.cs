namespace MasjidOnline.Entity.ContactList;

public class ContactListEmail
{
    public required int Id { get; set; }
    public required int ContactListId { get; set; }
    public required string Email { get; set; }
}
