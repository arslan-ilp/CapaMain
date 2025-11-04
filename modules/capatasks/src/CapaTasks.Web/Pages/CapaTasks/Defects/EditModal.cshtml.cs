using CapaTasks.Shared;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using CapaTasks.Defects;

namespace CapaTasks.Web.Pages.CapaTasks.Defects
{
    public abstract class EditModalModelBase : CapaTasksPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public DefectUpdateViewModel Defect { get; set; }

        protected IDefectsAppService _defectsAppService;

        public EditModalModelBase(IDefectsAppService defectsAppService)
        {
            _defectsAppService = defectsAppService;

            Defect = new();
        }

        public virtual async Task OnGetAsync()
        {
            var defect = await _defectsAppService.GetAsync(Id);
            Defect = ObjectMapper.Map<DefectDto, DefectUpdateViewModel>(defect);

        }

        public virtual async Task<NoContentResult> OnPostAsync()
        {

            await _defectsAppService.UpdateAsync(Id, ObjectMapper.Map<DefectUpdateViewModel, DefectUpdateDto>(Defect));
            return NoContent();
        }
    }

    public class DefectUpdateViewModel : DefectUpdateDto
    {
    }
}