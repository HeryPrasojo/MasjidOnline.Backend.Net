using System.Threading.Tasks;
using MasjidOnline.Business.Model.Crypt.EndToEnd;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task<Response> CryptEndToEndUploadBundle(
        IData _data,
        UploadBundleRequest request)
    {
        return await _business.Crypt.EndToEnd.UploadBundle.UploadAsync(_data, Session, request);
    }

    public async Task<Response<GetBundleResponse?>> CryptEndToEndGetBundle(
        IData _data,
        GetBundleRequest request)
    {
        return await _business.Crypt.EndToEnd.GetBundle.GetAsync(_data, request);
    }
}
