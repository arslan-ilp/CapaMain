using Asp.Versioning;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using CapaTasks.Defects;
using Volo.Abp.Content;
using CapaTasks.Shared;

namespace CapaTasks.Defects
{
    [RemoteService(Name = "CapaTasks")]
    [Area("capaTasks")]
    [ControllerName("Defect")]
    [Route("api/capa-tasks/defects")]
    public abstract class DefectControllerBase : AbpController
    {
        protected IDefectsAppService _defectsAppService;

        public DefectControllerBase(IDefectsAppService defectsAppService)
        {
            _defectsAppService = defectsAppService;
        }

        [HttpGet]
        public virtual Task<PagedResultDto<DefectDto>> GetListAsync(GetDefectsInput input)
        {
            return _defectsAppService.GetListAsync(input);
        }

        [HttpGet]
        [Route("{id}")]
        public virtual Task<DefectDto> GetAsync(Guid id)
        {
            return _defectsAppService.GetAsync(id);
        }

        [HttpPost]
        public virtual Task<DefectDto> CreateAsync(DefectCreateDto input)
        {
            return _defectsAppService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public virtual Task<DefectDto> UpdateAsync(Guid id, DefectUpdateDto input)
        {
            return _defectsAppService.UpdateAsync(id, input);
        }

        [HttpDelete]
        [Route("{id}")]
        public virtual Task DeleteAsync(Guid id)
        {
            return _defectsAppService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("as-excel-file")]
        public virtual Task<IRemoteStreamContent> GetListAsExcelFileAsync(DefectExcelDownloadDto input)
        {
            return _defectsAppService.GetListAsExcelFileAsync(input);
        }

        [HttpGet]
        [Route("download-token")]
        public virtual Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            return _defectsAppService.GetDownloadTokenAsync();
        }

        [HttpDelete]
        [Route("")]
        public virtual Task DeleteByIdsAsync(List<Guid> defectIds)
        {
            return _defectsAppService.DeleteByIdsAsync(defectIds);
        }

        [HttpDelete]
        [Route("all")]
        public virtual Task DeleteAllAsync(GetDefectsInput input)
        {
            return _defectsAppService.DeleteAllAsync(input);
        }
    }
}