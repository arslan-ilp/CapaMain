using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace CapaTasks;

[DependsOn(
    typeof(CapaTasksApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class CapaTasksHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(CapaTasksApplicationContractsModule).Assembly,
            CapaTasksRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<CapaTasksHttpApiClientModule>();
        });

    }
}
