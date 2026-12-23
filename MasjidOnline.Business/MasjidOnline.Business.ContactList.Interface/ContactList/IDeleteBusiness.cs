using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactList;

public interface IDeleteBusiness
{
    Task<Response> DeleteAsync(Business.Model.Session.Session session, IData data, DeleteRequest? deleteRequest);
}
