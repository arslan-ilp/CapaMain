using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using CapaTasks.Shared;

namespace CapaTasks.DefectLists
{
    public partial interface IDefectListsAppService : IApplicationService
    {

        Task<PagedResultDto<DefectListDto>> GetListAsync(GetDefectListsInput input);

        Task<DefectListDto> GetAsync(Guid id);

        Task DeleteAsync(Guid id);

        Task<DefectListDto> CreateAsync(DefectListCreateDto input);

        Task<DefectListDto> UpdateAsync(Guid id, DefectListUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(DefectListExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> defectlistIds);

        Task DeleteAllAsync(GetDefectListsInput input);
        Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}