namespace CapaTasks.DefectLists
{
    public static class DefectListConsts
    {
        private const string DefaultSorting = "{0}CreationTime desc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "DefectList." : string.Empty);
        }

    }
}