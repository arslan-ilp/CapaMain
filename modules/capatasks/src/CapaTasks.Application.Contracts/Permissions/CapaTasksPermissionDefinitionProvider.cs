using CapaTasks.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace CapaTasks.Permissions;

public class CapaTasksPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(CapaTasksPermissions.GroupName, L("Permission:CapaTasks"));

        var defectPermission = myGroup.AddPermission(CapaTasksPermissions.Defects.Default, L("Permission:Defects"));
        defectPermission.AddChild(CapaTasksPermissions.Defects.Create, L("Permission:Create"));
        defectPermission.AddChild(CapaTasksPermissions.Defects.Edit, L("Permission:Edit"));
        defectPermission.AddChild(CapaTasksPermissions.Defects.Delete, L("Permission:Delete"));

        var defectListPermission = myGroup.AddPermission(CapaTasksPermissions.DefectLists.Default, L("Permission:DefectLists"));
        defectListPermission.AddChild(CapaTasksPermissions.DefectLists.Create, L("Permission:Create"));
        defectListPermission.AddChild(CapaTasksPermissions.DefectLists.Edit, L("Permission:Edit"));
        defectListPermission.AddChild(CapaTasksPermissions.DefectLists.Delete, L("Permission:Delete"));

        var capaDefectPermission = myGroup.AddPermission(CapaTasksPermissions.CapaDefects.Default, L("Permission:CapaDefects"));
        capaDefectPermission.AddChild(CapaTasksPermissions.CapaDefects.Create, L("Permission:Create"));
        capaDefectPermission.AddChild(CapaTasksPermissions.CapaDefects.Edit, L("Permission:Edit"));
        capaDefectPermission.AddChild(CapaTasksPermissions.CapaDefects.Delete, L("Permission:Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CapaTasksResource>(name);
    }
}