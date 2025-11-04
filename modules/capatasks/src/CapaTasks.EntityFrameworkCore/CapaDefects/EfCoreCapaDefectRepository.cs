using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using CapaTasks.EntityFrameworkCore;

namespace CapaTasks.CapaDefects
{
    public abstract class EfCoreCapaDefectRepositoryBase : EfCoreRepository<CapaTasksDbContext, CapaDefect, Guid>
    {
        public EfCoreCapaDefectRepositoryBase(IDbContextProvider<CapaTasksDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        int? countMin = null,
            int? countMax = null,
            string? name = null,
            CancellationToken cancellationToken = default)
        {

            var query = await GetQueryableAsync();

            query = ApplyFilter(query, filterText, countMin, countMax, name);

            var ids = query.Select(x => x.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<List<CapaDefect>> GetListAsync(
            string? filterText = null,
            int? countMin = null,
            int? countMax = null,
            string? name = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, countMin, countMax, name);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? CapaDefectConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            int? countMin = null,
            int? countMax = null,
            string? name = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetDbSetAsync()), filterText, countMin, countMax, name);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<CapaDefect> ApplyFilter(
            IQueryable<CapaDefect> query,
            string? filterText = null,
            int? countMin = null,
            int? countMax = null,
            string? name = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Name!.Contains(filterText!))
                    .WhereIf(countMin.HasValue, e => e.Count >= countMin!.Value)
                    .WhereIf(countMax.HasValue, e => e.Count <= countMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.Name.Contains(name));
        }
    }
}