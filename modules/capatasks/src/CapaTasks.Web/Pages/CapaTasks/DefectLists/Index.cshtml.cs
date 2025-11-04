using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;
using CapaTasks.DefectLists;
using CapaTasks.Shared;

namespace CapaTasks.Web.Pages.CapaTasks.DefectLists
{
    public abstract class IndexModelBase : AbpPageModel
    {
        public string? NameFilter { get; set; }
        public int? CountFilterMin { get; set; }

        public int? CountFilterMax { get; set; }

        protected IDefectListsAppService _defectListsAppService;

        public IndexModelBase(IDefectListsAppService defectListsAppService)
        {
            _defectListsAppService = defectListsAppService;
        }

        public virtual async Task OnGetAsync()
        {

            await Task.CompletedTask;
        }
    }
}