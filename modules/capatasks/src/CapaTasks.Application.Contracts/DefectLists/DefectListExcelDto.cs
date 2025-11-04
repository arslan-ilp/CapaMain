using System;

namespace CapaTasks.DefectLists
{
    public abstract class DefectListExcelDtoBase
    {
        public string Name { get; set; } = null!;
        public int Count { get; set; }
    }
}