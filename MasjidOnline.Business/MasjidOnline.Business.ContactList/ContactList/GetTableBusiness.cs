using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.ContactList.Interface.ContactList;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.ContactList.ContactList;

public sealed class GetTableBusiness(IAuthorizationBusiness _authorizationBusiness, IService _service) : IGetTableBusiness
{
    public async Task<Response<TableResponse<TableResponseRecord>>> GetAsync(
        Model.Session.Session session,
        IData data,
        TableRequest? tableRequest)
    {
        _authorizationBusiness.AuthorizeNonAnonymous(session);

        tableRequest = _service.FieldValidator.ValidateRequired(tableRequest);
        tableRequest.Page = _service.FieldValidator.ValidateRequiredPlus(tableRequest.Page);

        const int take = int.MaxValue;

        var getTableResult = await data.ContactList.ContactList.GetTableAsync(
            userId: session.UserId,
            skip: (tableRequest.Page.Value - 1) * take,
            take: take);

        return new()
        {
            ResultCode = ResponseResultCode.Success,
            Data = new()
            {
                PageCount = ((getTableResult.RecordCount - 1) / take) + 1,
                RecordCount = _service.Localization[getTableResult.RecordCount, session.CultureInfo],
                Records = getTableResult.Records.Select(e => new TableResponseRecord
                {
                    Id = e.Id,
                    Name = e.Name,
                }),
            },
        };
    }
}