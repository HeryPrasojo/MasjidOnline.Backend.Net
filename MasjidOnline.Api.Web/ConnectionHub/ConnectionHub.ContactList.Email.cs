using System.Threading.Tasks;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task<Response<Business.Model.ContactListEmail.ViewResponse>> ContactListEmailView(
        IData _data,
        Business.Model.ContactListEmail.ViewRequest? viewRequest)
    {
        return await _business.ContactList.Email.GetView.GetAsync(Session, _data, viewRequest);
    }

    public async Task<Response> ContactListEmailSave(
        IData _data,
        Business.Model.ContactListEmail.SaveRequest? saveRequest)
    {
        return await _business.ContactList.Email.Save.SaveAsync(Session, _data, saveRequest);
    }

    public async Task<Response> ContactListEmailDelete(
        IData _data,
        Business.Model.ContactListEmail.DeleteRequest? deleteRequest)
    {
        return await _business.ContactList.Email.Delete.DeleteAsync(Session, _data, deleteRequest);
    }
}
