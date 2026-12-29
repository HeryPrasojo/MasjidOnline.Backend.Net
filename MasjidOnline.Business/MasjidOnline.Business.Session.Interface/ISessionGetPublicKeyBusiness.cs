using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Business.Model.Session.Sessions;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.Session.Interface;

public interface ISessionGetPublicKeyBusiness
{
    Task<IEnumerable<GetPublicKeyResponse>> GetAsync(IData _data, Model.Session.Session session, GetPublicKeyRequest? getPublicKeyRequest);
}
