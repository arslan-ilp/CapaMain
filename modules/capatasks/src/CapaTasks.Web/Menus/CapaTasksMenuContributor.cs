using CapaTasks.Permissions;
using CapaTasks.Localization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Volo.Abp.UI.Navigation;

namespace CapaTasks.Web.Menus;

public class CapaTasksMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }

        var moduleMenu = AddModuleMenuItem(context);
        AddMenuItemDefects(context, moduleMenu);

        AddMenuItemDefectLists(context, moduleMenu);

        AddMenuItemCapaDefects(context, moduleMenu);
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        //Add main menu items.
        context.Menu.AddItem(new ApplicationMenuItem(CapaTasksMenus.Prefix, displayName: "CapaTasks", "~/CapaTasks", icon: "fa fa-globe"));

        return Task.CompletedTask;
    }

    private static ApplicationMenuItem AddModuleMenuItem(MenuConfigurationContext context)
    {
        var moduleMenu = new ApplicationMenuItem(
            CapaTasksMenus.Prefix,
            context.GetLocalizer<CapaTasksResource>()["Menu:CapaTasks"],
            icon: "fa fa-folder"
        );

        context.Menu.Items.AddIfNotContains(moduleMenu);
        return moduleMenu;
    }
    private static void AddMenuItemDefects(MenuConfigurationContext context, ApplicationMenuItem parentMenu)
    {
        parentMenu.AddItem(
            new ApplicationMenuItem(
                Menus.CapaTasksMenus.Defects,
                context.GetLocalizer<CapaTasksResource>()["Menu:Defects"],
                "/CapaTasks/Defects",
                icon: "fa fa-file-alt",
                requiredPermissionName: CapaTasksPermissions.Defects.Default
            )
        );
    }

    private static void AddMenuItemDefectLists(MenuConfigurationContext context, ApplicationMenuItem parentMenu)
    {
        parentMenu.AddItem(
            new ApplicationMenuItem(
                Menus.CapaTasksMenus.DefectLists,
                context.GetLocalizer<CapaTasksResource>()["Menu:DefectLists"],
                "/CapaTasks/DefectLists",
                icon: "fa fa-file-alt",
                requiredPermissionName: CapaTasksPermissions.DefectLists.Default
            )
        );
    }

    private static void AddMenuItemCapaDefects(MenuConfigurationContext context, ApplicationMenuItem parentMenu)
    {
        parentMenu.AddItem(
            new ApplicationMenuItem(
                Menus.CapaTasksMenus.CapaDefects,
                context.GetLocalizer<CapaTasksResource>()["Menu:CapaDefects"],
                "/CapaTasks/CapaDefects",
                icon: "fa fa-file-alt",
                requiredPermissionName: CapaTasksPermissions.CapaDefects.Default
            )
        );
    }
}