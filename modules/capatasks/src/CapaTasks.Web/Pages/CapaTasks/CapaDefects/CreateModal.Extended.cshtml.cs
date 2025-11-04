using CapaTasks.Shared;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CapaTasks.CapaDefects;

namespace CapaTasks.Web.Pages.CapaTasks.CapaDefects
{
    public class CreateModalModel : CreateModalModelBase
    {
        public CreateModalModel(ICapaDefectsAppService capaDefectsAppService)
            : base(capaDefectsAppService)
        {
        }
    }
}