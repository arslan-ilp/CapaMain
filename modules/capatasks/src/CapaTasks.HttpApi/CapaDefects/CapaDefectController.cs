using Asp.Versioning;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using CapaTasks.CapaDefects;
using Volo.Abp.Content;
using CapaTasks.Shared;

namespace CapaTasks.CapaDefects
{
    [RemoteService(Name = "CapaTasks")]
    [Area("capaTasks")]
    [ControllerName("CapaDefect")]
    [Route("api/capa-tasks/capa-defects")]
    public abstract class CapaDefectControllerBase : AbpController
    {
        protected ICapaDefectsAppService _capaDefectsAppService;

        public CapaDefectControllerBase(ICapaDefectsAppService capaDefectsAppService)
        {
            _capaDefectsAppService = capaDefectsAppService;
        }

        [HttpGet]
        public virtual Task<PagedResultDto<CapaDefectDto>> GetListAsync(GetCapaDefectsInput input)
        {
            return _capaDefectsAppService.GetListAsync(input);
        }

        [HttpGet]
        [Route("{id}")]
        public virtual Task<CapaDefectDto> GetAsync(Guid id)
        {
            return _capaDefectsAppService.GetAsync(id);
        }

        [HttpPost]
        public virtual Task<CapaDefectDto> CreateAsync(CapaDefectCreateDto input)
        {
            return _capaDefectsAppService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public virtual Task<CapaDefectDto> UpdateAsync(Guid id, CapaDefectUpdateDto input)
        {
            return _capaDefectsAppService.UpdateAsync(id, input);
        }

        [HttpDelete]
        [Route("{id}")]
        public virtual Task DeleteAsync(Guid id)
        {
            return _capaDefectsAppService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("as-excel-file")]
        public virtual Task<IRemoteStreamContent> GetListAsExcelFileAsync(CapaDefectExcelDownloadDto input)
        {
            return _capaDefectsAppService.GetListAsExcelFileAsync(input);
        }

        [HttpGet]
        [Route("download-token")]
        public virtual Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            return _capaDefectsAppService.GetDownloadTokenAsync();
        }

        [HttpDelete]
        [Route("")]
        public virtual Task DeleteByIdsAsync(List<Guid> capadefectIds)
        {
            return _capaDefectsAppService.DeleteByIdsAsync(capadefectIds);
        }

        [HttpDelete]
        [Route("all")]
        public virtual Task DeleteAllAsync(GetCapaDefectsInput input)
        {
            return _capaDefectsAppService.DeleteAllAsync(input);
        }
    }
}