using System;

namespace CapaTasks.CapaDefects
{
    public abstract class CapaDefectExcelDtoBase
    {
        public int Count { get; set; }
        public string Name { get; set; } = null!;
    }
}