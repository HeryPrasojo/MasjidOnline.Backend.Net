namespace MasjidOnline.Data.Interface.IdGenerator;

public interface IAuditIdGenerator
{
    int ContactListLogId { get; }
    int ContactListEmailLogId { get; }
    int PermissionLogId { get; }
    int PersonLogId { get; }
    int UserLogId { get; }
    int UserEmailLogId { get; }
    int UserDataLogId { get; }
}
