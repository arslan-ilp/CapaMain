using System;

namespace CapaTasks.Defects
{
    public abstract class DefectExcelDtoBase
    {
        public string Name { get; set; } = null!;
        public int Count { get; set; }
    }
}