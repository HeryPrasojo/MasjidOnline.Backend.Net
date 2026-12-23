using System.Threading.Tasks;
using MasjidOnline.Business.Model.Crypt.EndToEnd;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.Session;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.Crypt.Interface.EndToEnd;

public interface IUploadBundleBusiness
{
    Task<Response> UploadAsync(IData data, Session session, UploadBundleRequest request);
}
