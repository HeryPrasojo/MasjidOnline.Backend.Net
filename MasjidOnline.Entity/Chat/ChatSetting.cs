namespace MasjidOnline.Entity.Chat;

public class ChatSetting
{
    public required ChatSettingId Id { get; set; }

    public required string Description { get; set; }

    public required string Value { get; set; }
}
