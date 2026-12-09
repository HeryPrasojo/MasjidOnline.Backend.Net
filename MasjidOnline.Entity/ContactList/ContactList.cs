namespace MasjidOnline.Entity.ContactList;

public class ContactList
{
    public required int Id { get; set; }
    public int UserId { get; set; }

    public string Name { get; set; } = default!;
}
