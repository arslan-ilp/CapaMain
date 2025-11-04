using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using CapaTasks.Shared;

namespace CapaTasks.CapaDefects
{
    public partial interface ICapaDefectsAppService : IApplicationService
    {

        Task<PagedResultDto<CapaDefectDto>> GetListAsync(GetCapaDefectsInput input);

        Task<CapaDefectDto> GetAsync(Guid id);

        Task DeleteAsync(Guid id);

        Task<CapaDefectDto> CreateAsync(CapaDefectCreateDto input);

        Task<CapaDefectDto> UpdateAsync(Guid id, CapaDefectUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(CapaDefectExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> capadefectIds);

        Task DeleteAllAsync(GetCapaDefectsInput input);
        Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}