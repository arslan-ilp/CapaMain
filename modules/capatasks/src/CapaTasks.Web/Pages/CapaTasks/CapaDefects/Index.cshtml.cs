using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;
using CapaTasks.CapaDefects;
using CapaTasks.Shared;

namespace CapaTasks.Web.Pages.CapaTasks.CapaDefects
{
    public abstract class IndexModelBase : AbpPageModel
    {
        public int? CountFilterMin { get; set; }

        public int? CountFilterMax { get; set; }
        public string? NameFilter { get; set; }

        protected ICapaDefectsAppService _capaDefectsAppService;

        public IndexModelBase(ICapaDefectsAppService capaDefectsAppService)
        {
            _capaDefectsAppService = capaDefectsAppService;
        }

        public virtual async Task OnGetAsync()
        {

            await Task.CompletedTask;
        }
    }
}