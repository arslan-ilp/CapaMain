using Volo.Abp.Reflection;

namespace CapaTasks.Permissions;

public class CapaTasksPermissions
{
    public const string GroupName = "CapaTasks";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(CapaTasksPermissions));
    }

    public static class Defects
    {
        public const string Default = GroupName + ".Defects";
        public const string Edit = Default + ".Edit";
        public const string Create = Default + ".Create";
        public const string Delete = Default + ".Delete";
    }

    public static class DefectLists
    {
        public const string Default = GroupName + ".DefectLists";
        public const string Edit = Default + ".Edit";
        public const string Create = Default + ".Create";
        public const string Delete = Default + ".Delete";
    }

    public static class CapaDefects
    {
        public const string Default = GroupName + ".CapaDefects";
        public const string Edit = Default + ".Edit";
        public const string Create = Default + ".Create";
        public const string Delete = Default + ".Delete";
    }
}