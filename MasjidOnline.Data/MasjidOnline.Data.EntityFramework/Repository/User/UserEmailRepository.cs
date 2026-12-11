using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.User;
using MasjidOnline.Data.Interface.ViewModel.User.UserEmail;
using MasjidOnline.Entity.User;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.User;

public class UserEmailRepository(DbContext _dbContext) : IUserEmailRepository
{
    private readonly DbSet<UserEmail> _dbSet = _dbContext.Set<UserEmail>();

    public async Task AddAsync(UserEmail userEmail)
    {
        await _dbSet.AddAsync(userEmail);
    }

    public async Task<bool> AnyAsync(int emailId)
    {
        return await _dbSet.AnyAsync(e => e.EmailId == emailId);
    }


    public async Task<int> GetEmailIdAsync(int id)
    {
        return await _dbSet.Where(e => e.Id == id).Select(e => e.EmailId).FirstOrDefaultAsync();
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }


    public async Task<int> GetUserIdAsync(int emailId)
    {
        return await _dbSet.Where(e => e.EmailId == emailId)
            .Select(e => e.UserId)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ForInternalUserView>> GetForInternalUserViewAsync(IEnumerable<int> ids)
    {
        return await _dbSet.Where(e => ids.Contains(e.Id))
            .Select(e => new ForInternalUserView
            {
                EmailId = e.EmailId,
                Id = e.Id,
            })
            .ToArrayAsync();
    }
}
