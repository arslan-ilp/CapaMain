using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities;

namespace CapaTasks.Defects
{
    public abstract class DefectUpdateDtoBase : IHasConcurrencyStamp
    {
        [Required]
        public string Name { get; set; } = null!;
        public int Count { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;
    }
}