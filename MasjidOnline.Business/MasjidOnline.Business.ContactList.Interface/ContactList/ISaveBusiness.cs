using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactList;

public interface ISaveBusiness
{
    Task<Response> SaveAsync(Business.Model.Session.Session session, IData data, SaveRequest? saveRequest);
}
