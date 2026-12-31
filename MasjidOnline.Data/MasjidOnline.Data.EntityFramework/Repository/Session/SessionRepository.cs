using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Session;
using MasjidOnline.Data.Interface.ViewModel.Session.Session;
using MasjidOnline.Entity.User;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Session;

public class SessionRepository(DbContext _dbContext) : ISessionRepository
{
    private readonly DbSet<Entity.Session.Session> _dbSet = _dbContext.Set<Entity.Session.Session>();

    public async Task AddAsync(Entity.Session.Session session)
    {
        await _dbSet.AddAsync(session);
    }

    public async Task AddAndSaveAsync(Entity.Session.Session session)
    {
        await _dbSet.AddAsync(session);

        await _dbContext.SaveChangesAsync();
    }


    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }

    public async Task<ApplicationCulture> GetApplicationCultureAsync(int id)
    {
        return await _dbSet.Where(e => e.Id == id)
            .Select(e => e.ApplicationCulture)
            .FirstOrDefaultAsync();
    }


    public async Task<ForAuthenticate?> GetForAuthenticateAsync(IEnumerable<byte> code)
    {
        return await _dbSet.Where(e => e.Code.SequenceEqual(code))
            .Select(e => new ForAuthenticate
            {
                ApplicationCulture = e.ApplicationCulture,
                Id = e.Id,
                UserId = e.UserId,
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ForGetPublicKey>> GetForGetPublicKeyAsync(IEnumerable<int> sessionIds)
    {
        return await _dbSet.Where(e => sessionIds.Contains(e.Id))
            .Select(e => new ForGetPublicKey
            {
                IdentityPublicKey = e.IdentityPublicKey,
                SessionId = e.Id,
                SigningPublicKey = e.SigningPublicKey,
            })
            .ToArrayAsync();
    }


    public async Task RemoveExpireAsync(DateTime dateTime)
    {
        await _dbSet.Where(e => e.DateTime < dateTime)
            .ExecuteDeleteAsync();
    }


    public async Task SetDateTimeAsync(int id, DateTime dateTime)
    {
        var session = new Entity.Session.Session
        {
            DateTime = dateTime,
            Id = id,
        };

        var entityEntry = _dbSet.Attach(session);

        entityEntry.Property(e => e.DateTime).IsModified = true;

        await _dbContext.SaveChangesAsync();
    }

    public void SetUserId(int id, int userId, DateTime dateTime)
    {
        var session = new Entity.Session.Session
        {
            DateTime = dateTime,
            Id = id,
            UserId = userId,
        };

        var entityEntry = _dbSet.Attach(session);

        entityEntry.Property(e => e.UserId).IsModified = true;
        entityEntry.Property(e => e.DateTime).IsModified = true;
    }

    public async Task SetForLogoutAsync(int id, int userId, DateTime dateTime)
    {
        var session = new Entity.Session.Session
        {
            DateTime = dateTime,
            Id = id,
            UserId = userId,
        };

        var entityEntry = _dbSet.Attach(session);

        entityEntry.Property(e => e.DateTime).IsModified = true;
        entityEntry.Property(e => e.UserId).IsModified = true;
        entityEntry.Property(e => e.IdentityPublicKey).IsModified = true;
        entityEntry.Property(e => e.SigningPublicKey).IsModified = true;
    }


    public async Task SetForAuthenticateAsync(int id, DateTime dateTime)
    {
        Console.WriteLine("-----SetForAuthenticateAsync start");
        var session = new Entity.Session.Session
        {
            DateTime = dateTime,
            Id = id,
        };

        var entityEntry = _dbSet.Attach(session);

        entityEntry.Property(e => e.DateTime).IsModified = true;

        await _dbContext.SaveChangesAsync();

        _dbContext.ChangeTracker.Clear();
        Console.WriteLine("-----SetForAuthenticateAsync finish");
    }

    public void SetForLogin(
        int id,
        int userId,
        DateTime dateTime,
        ApplicationCulture? applicationCulture,
        byte[] signingPublicKey,
        byte[] identityPublicKey)
    {
        var session = new Entity.Session.Session
        {
            ApplicationCulture = applicationCulture ?? default,
            DateTime = dateTime,
            SigningPublicKey = signingPublicKey,
            Id = id,
            UserId = userId,
            IdentityPublicKey = identityPublicKey,
        };

        var entityEntry = _dbSet.Attach(session);

        entityEntry.Property(e => e.DateTime).IsModified = true;
        entityEntry.Property(e => e.SigningPublicKey).IsModified = true;
        entityEntry.Property(e => e.UserId).IsModified = true;
        entityEntry.Property(e => e.IdentityPublicKey).IsModified = true;

        if (applicationCulture != default)
            entityEntry.Property(e => e.ApplicationCulture).IsModified = true;
    }
}
