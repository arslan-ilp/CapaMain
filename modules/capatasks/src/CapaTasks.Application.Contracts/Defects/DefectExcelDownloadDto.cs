using Volo.Abp.Application.Dtos;
using System;

namespace CapaTasks.Defects
{
    public abstract class DefectExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public string? Name { get; set; }
        public int? CountMin { get; set; }
        public int? CountMax { get; set; }

        public DefectExcelDownloadDtoBase()
        {

        }
    }
}