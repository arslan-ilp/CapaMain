using System;
using System.Collections.Generic;

using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace CapaTasks.Defects
{
    public abstract class DefectDtoBase : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp
    {
        public string Name { get; set; } = null!;
        public int Count { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;

    }
}