using CapaTasks.Shared;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using CapaTasks.DefectLists;

namespace CapaTasks.Web.Pages.CapaTasks.DefectLists
{
    public class EditModalModel : EditModalModelBase
    {
        public EditModalModel(IDefectListsAppService defectListsAppService)
            : base(defectListsAppService)
        {
        }
    }
}