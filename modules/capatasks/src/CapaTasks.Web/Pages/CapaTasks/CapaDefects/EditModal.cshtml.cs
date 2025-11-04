using CapaTasks.Shared;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using CapaTasks.CapaDefects;

namespace CapaTasks.Web.Pages.CapaTasks.CapaDefects
{
    public abstract class EditModalModelBase : CapaTasksPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public CapaDefectUpdateViewModel CapaDefect { get; set; }

        protected ICapaDefectsAppService _capaDefectsAppService;

        public EditModalModelBase(ICapaDefectsAppService capaDefectsAppService)
        {
            _capaDefectsAppService = capaDefectsAppService;

            CapaDefect = new();
        }

        public virtual async Task OnGetAsync()
        {
            var capaDefect = await _capaDefectsAppService.GetAsync(Id);
            CapaDefect = ObjectMapper.Map<CapaDefectDto, CapaDefectUpdateViewModel>(capaDefect);

        }

        public virtual async Task<NoContentResult> OnPostAsync()
        {

            await _capaDefectsAppService.UpdateAsync(Id, ObjectMapper.Map<CapaDefectUpdateViewModel, CapaDefectUpdateDto>(CapaDefect));
            return NoContent();
        }
    }

    public class CapaDefectUpdateViewModel : CapaDefectUpdateDto
    {
    }
}