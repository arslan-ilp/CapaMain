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
    public abstract class CreateModalModelBase : CapaTasksPageModel
    {

        [BindProperty]
        public DefectCreateViewModel Defect { get; set; }

        protected IDefectsAppService _defectsAppService;

        public CreateModalModelBase(IDefectsAppService defectsAppService)
        {
            _defectsAppService = defectsAppService;

            Defect = new();
        }

        public virtual async Task OnGetAsync()
        {
            Defect = new DefectCreateViewModel();

            await Task.CompletedTask;
        }

        public virtual async Task<IActionResult> OnPostAsync()
        {

            await _defectsAppService.CreateAsync(ObjectMapper.Map<DefectCreateViewModel, DefectCreateDto>(Defect));
            return NoContent();
        }
    }

    public class DefectCreateViewModel : DefectCreateDto
    {
    }
}