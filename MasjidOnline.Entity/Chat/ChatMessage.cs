using System;

namespace MasjidOnline.Entity.Chat;

public class ChatMessage
{
    public required int Id { get; set; }
    public required int ChatId { get; set; }
    public required DateTime DateTime { get; set; }
    public required int UserId { get; set; }
    public string? Text { get; set; }
}
