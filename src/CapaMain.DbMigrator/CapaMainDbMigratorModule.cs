using CapaMain.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace CapaMain.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(CapaMainEntityFrameworkCoreModule),
    typeof(CapaMainApplicationContractsModule)
)]
public class CapaMainDbMigratorModule : AbpModule
{
}
