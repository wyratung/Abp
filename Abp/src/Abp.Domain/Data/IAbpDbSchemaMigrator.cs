using System.Threading.Tasks;

namespace Abp.Data;

public interface IAbpDbSchemaMigrator
{
    Task MigrateAsync();
}
