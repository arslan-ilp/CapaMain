using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace CapaTasks.DefectLists
{
    public abstract class DefectListCreateDtoBase
    {
        [Required(AllowEmptyStrings = true)]
        public string Name { get; set; } = null!;
        public int Count { get; set; } = 0;
    }
}