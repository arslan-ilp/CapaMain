using System;
using System.Collections.Generic;

using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace CapaTasks.DefectLists
{
    public abstract class DefectListDtoBase : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp
    {
        public string Name { get; set; } = null!;
        public int Count { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;

    }
}