namespace MasjidOnline.Entity.Audit;

public class ContactListEmailLog : Log<ContactListEmailLogType>
{
    public required int ContactListEmailId { get; set; }
    public int ContactListId { get; set; }
    public string Email { get; set; } = default!;
}
