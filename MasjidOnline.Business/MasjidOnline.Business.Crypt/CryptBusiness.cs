using MasjidOnline.Business.Crypt.Interface;

namespace MasjidOnline.Business.Crypt;

public class CryptBusiness : ICryptBusiness
{
    public ICryptEndToEndBusiness EndToEnd { get; } = new CryptEndToEndBusiness();
}
