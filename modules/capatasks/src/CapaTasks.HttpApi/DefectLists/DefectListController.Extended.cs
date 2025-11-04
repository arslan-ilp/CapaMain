using Asp.Versioning;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using CapaTasks.DefectLists;

namespace CapaTasks.DefectLists
{
    [RemoteService(Name = "CapaTasks")]
    [Area("capaTasks")]
    [ControllerName("DefectList")]
    [Route("api/capa-tasks/defect-lists")]
    public class DefectListController : DefectListControllerBase, IDefectListsAppService
    {
        public DefectListController(IDefectListsAppService defectListsAppService) : base(defectListsAppService)
        {
        }
    }
}