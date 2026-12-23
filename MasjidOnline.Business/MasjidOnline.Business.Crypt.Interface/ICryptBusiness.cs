namespace MasjidOnline.Business.Crypt.Interface;

public interface ICryptBusiness
{
    ICryptEndToEndBusiness EndToEnd { get; }
}
