using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Business.Model.Session.Sessions;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task<IEnumerable<GetPublicKeyResponse>> SessionSessionGetPublicKey(
        IData _data,
        GetPublicKeyRequest? getPublicKeyRequest)
    {
        return await _business.Session.GetPublicKey.GetAsync(_data, Session, getPublicKeyRequest);
    }
}
