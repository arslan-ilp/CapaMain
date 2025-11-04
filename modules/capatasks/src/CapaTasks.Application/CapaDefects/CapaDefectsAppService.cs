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
using CapaTasks.CapaDefects;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using CapaTasks.Shared;

namespace CapaTasks.CapaDefects
{

    [Authorize(CapaTasksPermissions.CapaDefects.Default)]
    public abstract class CapaDefectsAppServiceBase : CapaTasksAppService
    {
        protected IDistributedCache<CapaDefectDownloadTokenCacheItem, string> _downloadTokenCache;
        protected ICapaDefectRepository _capaDefectRepository;
        protected CapaDefectManager _capaDefectManager;

        public CapaDefectsAppServiceBase(ICapaDefectRepository capaDefectRepository, CapaDefectManager capaDefectManager, IDistributedCache<CapaDefectDownloadTokenCacheItem, string> downloadTokenCache)
        {
            _downloadTokenCache = downloadTokenCache;
            _capaDefectRepository = capaDefectRepository;
            _capaDefectManager = capaDefectManager;

        }

        public virtual async Task<PagedResultDto<CapaDefectDto>> GetListAsync(GetCapaDefectsInput input)
        {
            var totalCount = await _capaDefectRepository.GetCountAsync(input.FilterText, input.CountMin, input.CountMax, input.Name);
            var items = await _capaDefectRepository.GetListAsync(input.FilterText, input.CountMin, input.CountMax, input.Name, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<CapaDefectDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<CapaDefect>, List<CapaDefectDto>>(items)
            };
        }

        public virtual async Task<CapaDefectDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<CapaDefect, CapaDefectDto>(await _capaDefectRepository.GetAsync(id));
        }

        [Authorize(CapaTasksPermissions.CapaDefects.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _capaDefectRepository.DeleteAsync(id);
        }

        [Authorize(CapaTasksPermissions.CapaDefects.Create)]
        public virtual async Task<CapaDefectDto> CreateAsync(CapaDefectCreateDto input)
        {

            var capaDefect = await _capaDefectManager.CreateAsync(
            input.Count, input.Name
            );

            return ObjectMapper.Map<CapaDefect, CapaDefectDto>(capaDefect);
        }

        [Authorize(CapaTasksPermissions.CapaDefects.Edit)]
        public virtual async Task<CapaDefectDto> UpdateAsync(Guid id, CapaDefectUpdateDto input)
        {

            var capaDefect = await _capaDefectManager.UpdateAsync(
            id,
            input.Count, input.Name, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<CapaDefect, CapaDefectDto>(capaDefect);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(CapaDefectExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var items = await _capaDefectRepository.GetListAsync(input.FilterText, input.CountMin, input.CountMax, input.Name);

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(ObjectMapper.Map<List<CapaDefect>, List<CapaDefectExcelDto>>(items));
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "CapaDefects.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(CapaTasksPermissions.CapaDefects.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> capadefectIds)
        {
            await _capaDefectRepository.DeleteManyAsync(capadefectIds);
        }

        [Authorize(CapaTasksPermissions.CapaDefects.Delete)]
        public virtual async Task DeleteAllAsync(GetCapaDefectsInput input)
        {
            await _capaDefectRepository.DeleteAllAsync(input.FilterText, input.CountMin, input.CountMax, input.Name);
        }
        public virtual async Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new CapaDefectDownloadTokenCacheItem { Token = token },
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