using CapaTasks.Shared;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CapaTasks.DefectLists;

namespace CapaTasks.Web.Pages.CapaTasks.DefectLists
{
    public abstract class CreateModalModelBase : CapaTasksPageModel
    {

        [BindProperty]
        public DefectListCreateViewModel DefectList { get; set; }

        protected IDefectListsAppService _defectListsAppService;

        public CreateModalModelBase(IDefectListsAppService defectListsAppService)
        {
            _defectListsAppService = defectListsAppService;

            DefectList = new();
        }

        public virtual async Task OnGetAsync()
        {
            DefectList = new DefectListCreateViewModel();

            await Task.CompletedTask;
        }

        public virtual async Task<IActionResult> OnPostAsync()
        {

            await _defectListsAppService.CreateAsync(ObjectMapper.Map<DefectListCreateViewModel, DefectListCreateDto>(DefectList));
            return NoContent();
        }
    }

    public class DefectListCreateViewModel : DefectListCreateDto
    {
    }
}