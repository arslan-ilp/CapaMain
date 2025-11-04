using Asp.Versioning;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using CapaTasks.Defects;

namespace CapaTasks.Defects
{
    [RemoteService(Name = "CapaTasks")]
    [Area("capaTasks")]
    [ControllerName("Defect")]
    [Route("api/capa-tasks/defects")]
    public class DefectController : DefectControllerBase, IDefectsAppService
    {
        public DefectController(IDefectsAppService defectsAppService) : base(defectsAppService)
        {
        }
    }
}