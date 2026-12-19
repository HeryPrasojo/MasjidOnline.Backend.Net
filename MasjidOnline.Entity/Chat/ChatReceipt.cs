using System;

namespace MasjidOnline.Entity.Chat;

public class ChatReceipt
{
    public required int Id { get; set; }
    public required int ChatMessageId { get; set; }
    public required int UserId { get; set; }
    public required DateTime ReceiveDateTime { get; set; }
    public DateTime? ReadDateTime { get; set; }
}
