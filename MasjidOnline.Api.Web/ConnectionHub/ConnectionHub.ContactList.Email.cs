using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactListEmail;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task<Response> ContactListEmailAdd(
       IData _data,
       AddRequest? addRequest)
    {
        return await _business.ContactList.Email.Add.AddAsync(Session, _data, addRequest);
    }

    public async Task<Response<ViewResponse>> ContactListEmailView(
         IData _data,
         ViewRequest? viewRequest)
    {
        return await _business.ContactList.Email.GetView.GetAsync(Session, _data, viewRequest);
    }

    public async Task<Response> ContactListEmailSave(
        IData _data,
        SaveRequest? saveRequest)
    {
        return await _business.ContactList.Email.Save.SaveAsync(Session, _data, saveRequest);
    }

    public async Task<Response> ContactListEmailDelete(
        IData _data,
        DeleteRequest? deleteRequest)
    {
        return await _business.ContactList.Email.Delete.DeleteAsync(Session, _data, deleteRequest);
    }
}
