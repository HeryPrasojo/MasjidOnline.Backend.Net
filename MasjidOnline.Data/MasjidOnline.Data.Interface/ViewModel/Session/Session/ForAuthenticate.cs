using MasjidOnline.Entity.User;

namespace MasjidOnline.Data.Interface.ViewModel.Session.Session;

public class ForAuthenticate
{
    public required int Id { get; set; }

    public required int UserId { get; set; }

    public required ApplicationCulture ApplicationCulture { get; set; }
}
