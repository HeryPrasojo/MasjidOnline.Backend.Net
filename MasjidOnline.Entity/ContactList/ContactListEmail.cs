namespace MasjidOnline.Entity.ContactList;

public class ContactListEmail
{
    public required int Id { get; set; }
    public int ContactListId { get; set; }
    public string Email { get; set; } = default!;
}
