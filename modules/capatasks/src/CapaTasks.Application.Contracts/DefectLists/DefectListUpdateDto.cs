using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities;

namespace CapaTasks.DefectLists
{
    public abstract class DefectListUpdateDtoBase : IHasConcurrencyStamp
    {
        [Required(AllowEmptyStrings = true)]
        public string Name { get; set; } = null!;
        public int Count { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;
    }
}