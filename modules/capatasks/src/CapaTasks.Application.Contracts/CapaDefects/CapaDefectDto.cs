using System;
using System.Collections.Generic;

using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace CapaTasks.CapaDefects
{
    public abstract class CapaDefectDtoBase : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp
    {
        public int Count { get; set; }
        public string Name { get; set; } = null!;

        public string ConcurrencyStamp { get; set; } = null!;

    }
}