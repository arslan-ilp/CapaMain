using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace CapaTasks.CapaDefects
{
    public abstract class CapaDefectCreateDtoBase
    {
        public int Count { get; set; }
        [Required]
        public string Name { get; set; } = null!;
    }
}