using Asp.Versioning;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using CapaTasks.DefectLists;
using Volo.Abp.Content;
using CapaTasks.Shared;

namespace CapaTasks.DefectLists
{
    [RemoteService(Name = "CapaTasks")]
    [Area("capaTasks")]
    [ControllerName("DefectList")]
    [Route("api/capa-tasks/defect-lists")]
    public abstract class DefectListControllerBase : AbpController
    {
        protected IDefectListsAppService _defectListsAppService;

        public DefectListControllerBase(IDefectListsAppService defectListsAppService)
        {
            _defectListsAppService = defectListsAppService;
        }

        [HttpGet]
        public virtual Task<PagedResultDto<DefectListDto>> GetListAsync(GetDefectListsInput input)
        {
            return _defectListsAppService.GetListAsync(input);
        }

        [HttpGet]
        [Route("{id}")]
        public virtual Task<DefectListDto> GetAsync(Guid id)
        {
            return _defectListsAppService.GetAsync(id);
        }

        [HttpPost]
        public virtual Task<DefectListDto> CreateAsync(DefectListCreateDto input)
        {
            return _defectListsAppService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public virtual Task<DefectListDto> UpdateAsync(Guid id, DefectListUpdateDto input)
        {
            return _defectListsAppService.UpdateAsync(id, input);
        }

        [HttpDelete]
        [Route("{id}")]
        public virtual Task DeleteAsync(Guid id)
        {
            return _defectListsAppService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("as-excel-file")]
        public virtual Task<IRemoteStreamContent> GetListAsExcelFileAsync(DefectListExcelDownloadDto input)
        {
            return _defectListsAppService.GetListAsExcelFileAsync(input);
        }

        [HttpGet]
        [Route("download-token")]
        public virtual Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            return _defectListsAppService.GetDownloadTokenAsync();
        }

        [HttpDelete]
        [Route("")]
        public virtual Task DeleteByIdsAsync(List<Guid> defectlistIds)
        {
            return _defectListsAppService.DeleteByIdsAsync(defectlistIds);
        }

        [HttpDelete]
        [Route("all")]
        public virtual Task DeleteAllAsync(GetDefectListsInput input)
        {
            return _defectListsAppService.DeleteAllAsync(input);
        }
    }
}