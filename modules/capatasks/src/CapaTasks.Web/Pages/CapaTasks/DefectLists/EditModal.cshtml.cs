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
    public abstract class EditModalModelBase : CapaTasksPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public DefectListUpdateViewModel DefectList { get; set; }

        protected IDefectListsAppService _defectListsAppService;

        public EditModalModelBase(IDefectListsAppService defectListsAppService)
        {
            _defectListsAppService = defectListsAppService;

            DefectList = new();
        }

        public virtual async Task OnGetAsync()
        {
            var defectList = await _defectListsAppService.GetAsync(Id);
            DefectList = ObjectMapper.Map<DefectListDto, DefectListUpdateViewModel>(defectList);

        }

        public virtual async Task<NoContentResult> OnPostAsync()
        {

            await _defectListsAppService.UpdateAsync(Id, ObjectMapper.Map<DefectListUpdateViewModel, DefectListUpdateDto>(DefectList));
            return NoContent();
        }
    }

    public class DefectListUpdateViewModel : DefectListUpdateDto
    {
    }
}