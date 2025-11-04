using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using CapaTasks.Shared;

namespace CapaTasks.Defects
{
    public partial interface IDefectsAppService : IApplicationService
    {

        Task<PagedResultDto<DefectDto>> GetListAsync(GetDefectsInput input);

        Task<DefectDto> GetAsync(Guid id);

        Task DeleteAsync(Guid id);

        Task<DefectDto> CreateAsync(DefectCreateDto input);

        Task<DefectDto> UpdateAsync(Guid id, DefectUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(DefectExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> defectIds);

        Task DeleteAllAsync(GetDefectsInput input);
        Task<CapaTasks.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}