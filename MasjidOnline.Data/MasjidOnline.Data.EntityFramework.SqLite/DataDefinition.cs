using System;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.Definition;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.SqLite;

public class DataDefinition<TDataContext>(TDataContext _tDataContext) :
    IDataDefinition,
    IAuthorizationDefinition,
    IAccountancyDefinition,
    IApprovalDefinition,
    IAuditDefinition,
    ICaptchaDefinition,
    IChatDefinition,
    IContactListDefinition,
    ICryptDefinition,
    IDonationsDefinition,
    IEmailDefinition,
    IEventDefinition,
    IPaymentDefinition,
    IPersonDefinition,
    ISessionsDefinition,
    IUsersDefinition,
    IVerificationDefinition
    where TDataContext : DbContext
{
    public async Task<bool> CheckTableExistsAsync(string name)
    {
        FormattableString sql = $"SELECT COUNT(*) Value FROM sqlite_master WHERE type='table' AND name={name}";

        var queryable = _tDataContext.Database.SqlQuery<long>(sql);

        var count = await queryable.SingleAsync();

        var exists = count == 1L;

        return exists;
    }
}
