namespace MasjidOnline.Entity.Audit;

public class ContactListLog : Log<ContactListLogType>
{
    public required int ContactListId { get; set; }
    public required int UserId { get; set; }

    public required int? ContactUserId { get; set; }
    public required string NickName { get; set; }
}
