namespace MasjidOnline.Entity.Email;

public class EmailSetting
{
    public required EmailSettingId Id { get; set; }

    public required string Description { get; set; }

    public required string Value { get; set; }
}
