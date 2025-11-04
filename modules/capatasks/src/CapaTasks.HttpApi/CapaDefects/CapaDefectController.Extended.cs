using Asp.Versioning;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using CapaTasks.CapaDefects;

namespace CapaTasks.CapaDefects
{
    [RemoteService(Name = "CapaTasks")]
    [Area("capaTasks")]
    [ControllerName("CapaDefect")]
    [Route("api/capa-tasks/capa-defects")]
    public class CapaDefectController : CapaDefectControllerBase, ICapaDefectsAppService
    {
        public CapaDefectController(ICapaDefectsAppService capaDefectsAppService) : base(capaDefectsAppService)
        {
        }
    }
}