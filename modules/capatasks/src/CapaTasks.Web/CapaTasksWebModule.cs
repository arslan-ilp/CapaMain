using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;
using CapaTasks.Localization;
using CapaTasks.Web.Menus;
using Volo.Abp.AspNetCore.Mvc.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;
using Volo.Abp.UI.Navigation;
using Volo.Abp.VirtualFileSystem;
using CapaTasks.Permissions;

namespace CapaTasks.Web;

[DependsOn(
    typeof(CapaTasksApplicationContractsModule),
    typeof(AbpAspNetCoreMvcUiThemeSharedModule),
    typeof(AbpAutoMapperModule)
    )]
public class CapaTasksWebModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.PreConfigure<AbpMvcDataAnnotationsLocalizationOptions>(options =>
        {
            options.AddAssemblyResource(typeof(CapaTasksResource), typeof(CapaTasksWebModule).Assembly);
        });

        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(CapaTasksWebModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpNavigationOptions>(options =>
        {
            options.MenuContributors.Add(new CapaTasksMenuContributor());
        });

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<CapaTasksWebModule>();
        });

        context.Services.AddAutoMapperObjectMapper<CapaTasksWebModule>();
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<CapaTasksWebModule>(validate: true);
        });

        Configure<RazorPagesOptions>(options =>
        {
            //Configure authorization.
            options.Conventions.AuthorizePage("/Defects/Index", CapaTasksPermissions.Defects.Default);
            options.Conventions.AuthorizePage("/DefectLists/Index", CapaTasksPermissions.DefectLists.Default);
            options.Conventions.AuthorizePage("/CapaDefects/Index", CapaTasksPermissions.CapaDefects.Default);
        });
    }
}