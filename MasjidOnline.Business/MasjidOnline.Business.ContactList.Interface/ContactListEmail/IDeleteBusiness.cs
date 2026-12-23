using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactListEmail;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactListEmail;

public interface IDeleteBusiness
{
    Task<Response> DeleteAsync(Model.Session.Session session, IData data, DeleteRequest? deleteRequest);
}
