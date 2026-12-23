namespace MasjidOnline.Entity.Crypt;

public class CryptSetting
{
    public required CryptSettingId Id { get; set; }

    public required string Description { get; set; }

    public required string Value { get; set; }
}
