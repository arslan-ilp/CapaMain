namespace CapaTasks.Defects
{
    public static class DefectConsts
    {
        private const string DefaultSorting = "{0}CreationTime desc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "Defect." : string.Empty);
        }

    }
}