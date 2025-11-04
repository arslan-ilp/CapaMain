using Volo.Abp.Application.Dtos;
using System;

namespace CapaTasks.DefectLists
{
    public abstract class DefectListExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public string? Name { get; set; }
        public int? CountMin { get; set; }
        public int? CountMax { get; set; }

        public DefectListExcelDownloadDtoBase()
        {

        }
    }
}