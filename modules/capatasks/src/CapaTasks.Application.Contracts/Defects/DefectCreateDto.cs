using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace CapaTasks.Defects
{
    public abstract class DefectCreateDtoBase
    {
        [Required]
        public string Name { get; set; } = null!;
        public int Count { get; set; } = 0;
    }
}