using System.Collections.Generic;

namespace MasjidOnline.Business.Model.ContactList;

public class ViewResponse
{
    public required int Id { get; set; }
    public required int? ContactUserId { get; set; }
    public required IEnumerable<ViewEmailResponse> Emails { get; set; }
    public required string Name { get; set; }
}

public class ViewEmailResponse
{
    public required int Id { get; set; }
    public required int ContactListId { get; set; }
    public required string Email { get; set; }
}
