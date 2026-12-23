using MasjidOnline.Business.Crypt.Interface.EndToEnd;

namespace MasjidOnline.Business.Crypt.Interface;

public interface ICryptEndToEndBusiness
{
    IUploadBundleBusiness UploadBundle { get; }
    IGetBundleBusiness GetBundle { get; }
}