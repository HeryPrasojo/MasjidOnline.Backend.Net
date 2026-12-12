namespace MasjidOnline.Entity.Audit;

public class ContactListEmailLog : Log<ContactListEmailLogType>
{
    public required int ContactListEmailId { get; set; }
    public int ContactListId { get; set; }
    public int EmailId { get; set; }
}
