using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CapaTasks.CapaDefects
{
    public partial interface ICapaDefectRepository : IRepository<CapaDefect, Guid>
    {

        Task DeleteAllAsync(
            string? filterText = null,
            int? countMin = null,
            int? countMax = null,
            string? name = null,
            CancellationToken cancellationToken = default);
        Task<List<CapaDefect>> GetListAsync(
                    string? filterText = null,
                    int? countMin = null,
                    int? countMax = null,
                    string? name = null,
                    string? sorting = null,
                    int maxResultCount = int.MaxValue,
                    int skipCount = 0,
                    CancellationToken cancellationToken = default
                );

        Task<long> GetCountAsync(
            string? filterText = null,
            int? countMin = null,
            int? countMax = null,
            string? name = null,
            CancellationToken cancellationToken = default);
    }
}