using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CapaTasks.DefectLists
{
    public partial interface IDefectListRepository : IRepository<DefectList, Guid>
    {

        Task DeleteAllAsync(
            string? filterText = null,
            string? name = null,
            int? countMin = null,
            int? countMax = null,
            CancellationToken cancellationToken = default);
        Task<List<DefectList>> GetListAsync(
                    string? filterText = null,
                    string? name = null,
                    int? countMin = null,
                    int? countMax = null,
                    string? sorting = null,
                    int maxResultCount = int.MaxValue,
                    int skipCount = 0,
                    CancellationToken cancellationToken = default
                );

        Task<long> GetCountAsync(
            string? filterText = null,
            string? name = null,
            int? countMin = null,
            int? countMax = null,
            CancellationToken cancellationToken = default);
    }
}