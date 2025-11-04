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
using CapaTasks.DefectLists;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using CapaTasks.Shared;

namespace CapaTasks.DefectLists
{

    [Authorize(CapaTasksPermissions.DefectLists.Default)]
    public abstract class DefectListsAppServiceBase : CapaTasksAppService
    {
        protected IDistributedCache<DefectListDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IDefectListRepository _defectListRepository;
        protected DefectListManager _defectListManager;

        public DefectListsAppServiceBase(IDefectListRepository defectListRepository, DefectListManager defectListManager, IDistributedCache<DefectListDownloadTokenCacheItem, string> downloadTokenCache)
        {
            _downloadTokenCache = downloadTokenCache;
            _defectListRepository = defectListRepository;
            _defectListManager = defectListManager;

        }

        public virtual async Task<PagedResultDto<DefectListDto>> GetListAsync(GetDefectListsInput input)
        {
            var totalCount = await _defectListRepository.GetCountAsync(input.FilterText, input.Name, input.CountMin, input.CountMax);
            var items = await _defectListRepository.GetListAsync(input.FilterText, input.Name, input.CountMin, input.CountMax, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<DefectListDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<DefectList>, List<DefectListDto>>(items)
            };
        }

        public virtual async Task<DefectListDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<DefectList, DefectListDto>(await _defectListRepository.GetAsync(id));
        }

        [Authorize(CapaTasksPermissions.DefectLists.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _defectListRepository.DeleteAsync(id);
        }

        [Authorize(CapaTasksPermissions.DefectLists.Create)]
        public virtual async Task<DefectListDto> CreateAsync(DefectListCreateDto input)
        {

            var defectList = await _defectListManager.CreateAsync(
            input.Name, input.Count
            );

            return ObjectMapper.Map<DefectList, DefectListDto>(defectList);
        }

        [Authorize(CapaTasksPermissions.DefectLists.Edit)]
        public virtual async Task<DefectListDto> UpdateAsync(Guid id, DefectListUpdateDto input)
        {

            var defectList = await _defectListManager.UpdateAsync(
            id,
            input.Name, input.Count, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<DefectList, DefectListDto>(defectList);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(DefectListExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var items = await _defectListRepository.GetListAsync(input.FilterText, input.Name, input.CountMin, input.CountMax);

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(ObjectMapper.Map<List<DefectList>, List<DefectListExcelDto>>(items));
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "DefectLists.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(CapaTasksPermissions.DefectLists.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> defectlistIds)
        {
            await _defectListRepository.DeleteManyAsync(defectlistIds);
        }

        [Authorize(CapaTasksPermissions.DefectLists.Delete)]
        public virtual async Task DeleteAllAsync(GetDefectListsInput input)
        {
            await _defectListRepository.DeleteAllAsync(input.FilterText, input.Name, input.CountMin, input.CountMax);
        }
        public virtual async Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new DefectListDownloadTokenCacheItem { Token = token },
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