namespace CapaTasks.CapaDefects
{
    public static class CapaDefectConsts
    {
        private const string DefaultSorting = "{0}CreationTime desc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "CapaDefect." : string.Empty);
        }

    }
}