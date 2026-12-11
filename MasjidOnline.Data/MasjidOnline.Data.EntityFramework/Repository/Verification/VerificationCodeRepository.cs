using System;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Verification;
using MasjidOnline.Data.Interface.ViewModel.Verification.VerificationCode;
using MasjidOnline.Entity.User;
using MasjidOnline.Entity.Verification;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Verification;

public class VerificationCodeRepository(DbContext _dbContext) : IVerificationCodeRepository
{
    private readonly DbSet<VerificationCode> _dbSet = _dbContext.Set<VerificationCode>();

    public async Task AddAsync(VerificationCode verificationCode)
    {
        await _dbSet.AddAsync(verificationCode);
    }

    public async Task AddAndSaveAsync(VerificationCode verificationCode)
    {
        await AddAsync(verificationCode);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }

    public async Task<ViewByCode?> GetByCodeAsync(byte[] code)
    {
        return await _dbSet.Where(e => e.Code.SequenceEqual(code))
            .Select(e => new ViewByCode
            {
                ContactType = e.ContactType,
                DateTime = e.DateTime,
                ContactId = e.ContactId,
                Id = e.Id,
                UseDateTime = e.UseDateTime,
                UserId = e.UserId,
                Type = e.Type,
            })
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetLastIdByContactAsync(ContactType contactType, int contactId)
    {
        return await _dbSet.Where(e => (e.ContactType == contactType) && (e.ContactId == contactId))
            .OrderByDescending(e => e.Id)
            .Select(e => e.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetLastIdByUserIdAsync(int userId)
    {
        return await _dbSet.Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Id)
            .Select(e => e.Id)
            .FirstOrDefaultAsync();
    }

    public void SetUseDateTime(int id, DateTime useDateTime)
    {
        var passwordCode = new VerificationCode
        {
            Id = id,
            UseDateTime = useDateTime,
        };

        _dbSet.Attach(passwordCode)
            .Property(e => e.UseDateTime)
            .IsModified = true;
    }
}
