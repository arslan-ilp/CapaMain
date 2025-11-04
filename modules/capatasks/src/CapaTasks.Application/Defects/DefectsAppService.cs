using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using CapaTasks.Permissions;
using CapaTasks.Defects;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using CapaTasks.Shared;

namespace CapaTasks.Defects
{

    [Authorize(CapaTasksPermissions.Defects.Default)]
    public abstract class DefectsAppServiceBase : CapaTasksAppService
    {
        protected IDistributedCache<DefectDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IDefectRepository _defectRepository;
        protected DefectManager _defectManager;

        public DefectsAppServiceBase(IDefectRepository defectRepository, DefectManager defectManager, IDistributedCache<DefectDownloadTokenCacheItem, string> downloadTokenCache)
        {
            _downloadTokenCache = downloadTokenCache;
            _defectRepository = defectRepository;
            _defectManager = defectManager;

        }

        public virtual async Task<PagedResultDto<DefectDto>> GetListAsync(GetDefectsInput input)
        {
            var totalCount = await _defectRepository.GetCountAsync(input.FilterText, input.Name, input.CountMin, input.CountMax);
            var items = await _defectRepository.GetListAsync(input.FilterText, input.Name, input.CountMin, input.CountMax, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<DefectDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Defect>, List<DefectDto>>(items)
            };
        }

        public virtual async Task<DefectDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<Defect, DefectDto>(await _defectRepository.GetAsync(id));
        }

        [Authorize(CapaTasksPermissions.Defects.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _defectRepository.DeleteAsync(id);
        }

        [Authorize(CapaTasksPermissions.Defects.Create)]
        public virtual async Task<DefectDto> CreateAsync(DefectCreateDto input)
        {

            var defect = await _defectManager.CreateAsync(
            input.Name, input.Count
            );

            return ObjectMapper.Map<Defect, DefectDto>(defect);
        }

        [Authorize(CapaTasksPermissions.Defects.Edit)]
        public virtual async Task<DefectDto> UpdateAsync(Guid id, DefectUpdateDto input)
        {

            var defect = await _defectManager.UpdateAsync(
            id,
            input.Name, input.Count, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<Defect, DefectDto>(defect);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(DefectExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var items = await _defectRepository.GetListAsync(input.FilterText, input.Name, input.CountMin, input.CountMax);

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(ObjectMapper.Map<List<Defect>, List<DefectExcelDto>>(items));
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "Defects.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(CapaTasksPermissions.Defects.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> defectIds)
        {
            await _defectRepository.DeleteManyAsync(defectIds);
        }

        [Authorize(CapaTasksPermissions.Defects.Delete)]
        public virtual async Task DeleteAllAsync(GetDefectsInput input)
        {
            await _defectRepository.DeleteAllAsync(input.FilterText, input.Name, input.CountMin, input.CountMax);
        }
        public virtual async Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new DefectDownloadTokenCacheItem { Token = token },
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
                });

            return new CapaTasks.Shared.DownloadTokenResultDto
            {
                Token = token
            };
        }
    }
}