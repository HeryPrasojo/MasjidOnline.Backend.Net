using MasjidOnline.Business.Crypt.EndToEnd;
using MasjidOnline.Business.Crypt.Interface;
using MasjidOnline.Business.Crypt.Interface.EndToEnd;

namespace MasjidOnline.Business.Crypt;

public sealed class CryptEndToEndBusiness : ICryptEndToEndBusiness
{
    public IUploadBundleBusiness UploadBundle { get; } = new UploadBundleBusiness();
    public IGetBundleBusiness GetBundle { get; } = new GetBundleBusiness();
}