using Volo.Abp.Application.Dtos;
using System;

namespace CapaTasks.Defects
{
    public abstract class GetDefectsInputBase : PagedAndSortedResultRequestDto
    {
        public string? FilterText { get; set; }

        public string? Name { get; set; }
        public int? CountMin { get; set; }
        public int? CountMax { get; set; }

        public GetDefectsInputBase()
        {

        }
    }
}