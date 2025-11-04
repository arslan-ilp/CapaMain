using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace CapaTasks;

[DependsOn(
    typeof(CapaTasksDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class CapaTasksApplicationContractsModule : AbpModule
{

}
