using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Payment;
using MasjidOnline.Data.Interface.ViewModel.Donation.Donation;
using MasjidOnline.Entity.Payment;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Payment;

public class PaymentRepository(DbContext _dbContext) : IPaymentRepository
{
    private readonly DbSet<Entity.Payment.Payment> _dbSet = _dbContext.Set<Entity.Payment.Payment>();

    public async Task AddAsync(Entity.Payment.Payment payment)
    {
        await _dbSet.AddAsync(payment);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }

    public async Task<PaymentType> GetTypeAsync(int id)
    {
        return await _dbSet.Where(e => e.Id == id)
            .Select(e => e.Type)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ForDonationTable>> GetForDonationTableAsync(IEnumerable<int> ids)
    {
        return await _dbSet.Where(e => ids.Contains(e.Id))
            .Select(e => new ForDonationTable
            {
                Id = e.Id,
                Type = e.Type,
            })
            .ToArrayAsync();
    }

    public void SetStatus(int id, PaymentStatus paymentStatus)
    {
        var payment = new Entity.Payment.Payment
        {
            Id = id,
            Status = paymentStatus,
        };

        var entityEntry = _dbSet.Attach(payment);

        entityEntry.Property(e => e.Status).IsModified = true;
    }
}
