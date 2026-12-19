using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.Donation.Donation;
using MasjidOnline.Entity.Payment;

namespace MasjidOnline.Data.Interface.Repository.Payment;

public interface IPaymentRepository
{
    Task AddAsync(Entity.Payment.Payment payment);
    Task<IEnumerable<ForDonationTable>> GetForDonationTableAsync(IEnumerable<int> ids);
    Task<int> GetMaxIdAsync();
    Task<PaymentType> GetTypeAsync(int id);
    void SetStatus(int id, PaymentStatus paymentStatus);
}
