namespace MasjidOnline.Data.Interface.ViewModel.Session.OneTimePreKey;

public class ForGetPublicKey
{
    public required int Id { get; set; }
    public required int SessionId { get; set; }
    public required int ClientKeyId { get; set; }
    public required byte[] PublicKey { get; set; }
}
