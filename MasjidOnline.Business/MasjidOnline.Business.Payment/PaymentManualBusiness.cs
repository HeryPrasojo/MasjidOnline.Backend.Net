using MasjidOnline.Business.Payment.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.Payment;

public sealed class PaymentManualBusiness(IService _service) : IPaymentManualBusiness
{
}
