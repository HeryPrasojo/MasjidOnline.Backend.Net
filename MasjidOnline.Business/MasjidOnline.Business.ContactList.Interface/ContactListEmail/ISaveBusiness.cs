using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactListEmail;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactListEmail;

public interface ISaveBusiness
{
    Task<Response> SaveAsync(Model.Session.Session session, IData data, SaveRequest? saveRequest);
}
