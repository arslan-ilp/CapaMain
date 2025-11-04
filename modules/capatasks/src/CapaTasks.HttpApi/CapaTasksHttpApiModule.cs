using Localization.Resources.AbpUi;
using CapaTasks.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace CapaTasks;

[DependsOn(
    typeof(CapaTasksApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class CapaTasksHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(CapaTasksHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<CapaTasksResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
