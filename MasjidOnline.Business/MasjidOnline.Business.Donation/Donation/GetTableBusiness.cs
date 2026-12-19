using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Donation.Interface.Donation;
using MasjidOnline.Business.Model.Donation.Donation;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.Donation.Donation;

public sealed class GetTableBusiness(IService _service) : IGetTableBusiness
{
    public async Task<Response<TableResponse<TableResponseRecord>>> GetAsync(
        Model.Session.Session session,
        IData _data,
        TableRequest? getTableRequest)
    {
        getTableRequest = _service.FieldValidator.ValidateRequired(getTableRequest);
        getTableRequest.Page = _service.FieldValidator.ValidateRequiredPlus(getTableRequest.Page);
        _service.FieldValidator.ValidateOptionalEnums(getTableRequest.Statuses);


        var DonationStatuses = getTableRequest.Statuses?.Select(m => Mapper.Mapper.Donation.DonationStatus[m]);

        var take = 10;

        var getTableResult = await _data.Donation.Donation.GetTableAsync(
            paymentStatuses: DonationStatuses,
            skip: (getTableRequest.Page.Value - 1) * take,
            take: take);

        var paymentIds = getTableResult.Records.Select(e => e.PaymentId);

        var payments = await _data.Payment.Payment.GetForDonationTableAsync(paymentIds);

        return new()
        {
            ResultCode = ResponseResultCode.Success,
            Data = new()
            {
                PageCount = ((getTableResult.RecordCount - 1) / take) + 1,
                RecordCount = _service.Localization[getTableResult.RecordCount, session.CultureInfo],
                Records = getTableResult.Records.Select(e =>
                {
                    var paymentType = payments.FirstOrDefault(p => p.Id == e.PaymentId)?.Type ?? default;

                    return new TableResponseRecord
                    {
                        Amount = _service.Localization[e.Amount, session.CultureInfo],
                        DateTime = _service.Localization[e.DateTime, session.CultureInfo, "yyyy MMM dd, HH:mm"],
                        Id = e.Id,
                        MunfiqName = e.MunfiqName,
                        Status = _service.Localization[Mapper.Mapper.Donation.DonationStatus[e.Status], session.CultureInfo],
                        PaymentType = _service.Localization[Mapper.Mapper.Payment.PaymentType[paymentType], session.CultureInfo],
                    };
                }),
            }
        };
    }
}



