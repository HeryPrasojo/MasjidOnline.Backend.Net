namespace MasjidOnline.Entity.ContactList;

public class ContactList
{
    public required int Id { get; set; }
    public required int UserId { get; set; }

    public int? ContactUserId { get; set; }
    public string Name { get; set; } = default!;
}
