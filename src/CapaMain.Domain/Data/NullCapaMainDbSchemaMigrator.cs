using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace CapaMain.Data;

/* This is used if database provider does't define
 * ICapaMainDbSchemaMigrator implementation.
 */
public class NullCapaMainDbSchemaMigrator : ICapaMainDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
