
using MasjidOnline.Business.Model.User.User;

namespace MasjidOnline.Business.Model.ContactList;

public class AddRequest
{
    public ContactType? ContactType { get; set; }
    public string? Contact { get; set; }
    public string? NickName { get; set; }
}
