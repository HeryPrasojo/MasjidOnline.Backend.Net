namespace MasjidOnline.Entity.Audit;

public class ContactListEmailLog : Log<ContactListEmailLogType>
{
    public required int ContactListEmailId { get; set; }
    public required int ContactListId { get; set; }
    public required string Email { get; set; }
}
