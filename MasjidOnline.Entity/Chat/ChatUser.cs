namespace MasjidOnline.Entity.Chat;

public class ChatUser
{
    public required int Id { get; set; }
    public required int ChatId { get; set; }
    public required int UserId { get; set; }
}
