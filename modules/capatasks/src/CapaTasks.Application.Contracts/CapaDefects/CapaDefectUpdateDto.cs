using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities;

namespace CapaTasks.CapaDefects
{
    public abstract class CapaDefectUpdateDtoBase : IHasConcurrencyStamp
    {
        public int Count { get; set; }
        [Required]
        public string Name { get; set; } = null!;

        public string ConcurrencyStamp { get; set; } = null!;
    }
}