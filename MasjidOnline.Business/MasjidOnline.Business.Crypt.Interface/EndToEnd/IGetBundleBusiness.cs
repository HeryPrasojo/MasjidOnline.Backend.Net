using System.Threading.Tasks;
using MasjidOnline.Business.Model.Crypt.EndToEnd;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.Crypt.Interface.EndToEnd;

public interface IGetBundleBusiness
{
    Task<Response<GetBundleResponse?>> GetAsync(IData data, GetBundleRequest request);
}
