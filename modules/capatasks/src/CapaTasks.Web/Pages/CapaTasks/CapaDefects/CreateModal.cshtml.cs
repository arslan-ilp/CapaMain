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
    public abstract class CreateModalModelBase : CapaTasksPageModel
    {

        [BindProperty]
        public CapaDefectCreateViewModel CapaDefect { get; set; }

        protected ICapaDefectsAppService _capaDefectsAppService;

        public CreateModalModelBase(ICapaDefectsAppService capaDefectsAppService)
        {
            _capaDefectsAppService = capaDefectsAppService;

            CapaDefect = new();
        }

        public virtual async Task OnGetAsync()
        {
            CapaDefect = new CapaDefectCreateViewModel();

            await Task.CompletedTask;
        }

        public virtual async Task<IActionResult> OnPostAsync()
        {

            await _capaDefectsAppService.CreateAsync(ObjectMapper.Map<CapaDefectCreateViewModel, CapaDefectCreateDto>(CapaDefect));
            return NoContent();
        }
    }

    public class CapaDefectCreateViewModel : CapaDefectCreateDto
    {
    }
}