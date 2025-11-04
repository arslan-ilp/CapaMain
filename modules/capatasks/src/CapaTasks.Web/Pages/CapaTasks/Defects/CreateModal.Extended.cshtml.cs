using CapaTasks.Shared;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CapaTasks.Defects;

namespace CapaTasks.Web.Pages.CapaTasks.Defects
{
    public class CreateModalModel : CreateModalModelBase
    {
        public CreateModalModel(IDefectsAppService defectsAppService)
            : base(defectsAppService)
        {
        }
    }
}