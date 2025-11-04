using System.Threading.Tasks;

namespace CapaMain.Data;

public interface ICapaMainDbSchemaMigrator
{
    Task MigrateAsync();
}
