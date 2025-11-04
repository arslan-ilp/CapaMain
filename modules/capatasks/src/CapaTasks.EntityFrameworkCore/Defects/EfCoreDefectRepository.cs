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

namespace CapaTasks.Defects
{
    public abstract class EfCoreDefectRepositoryBase : EfCoreRepository<CapaTasksDbContext, Defect, Guid>
    {
        public EfCoreDefectRepositoryBase(IDbContextProvider<CapaTasksDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        string? name = null,
            int? countMin = null,
            int? countMax = null,
            CancellationToken cancellationToken = default)
        {

            var query = await GetQueryableAsync();

            query = ApplyFilter(query, filterText, name, countMin, countMax);

            var ids = query.Select(x => x.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<List<Defect>> GetListAsync(
            string? filterText = null,
            string? name = null,
            int? countMin = null,
            int? countMax = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, name, countMin, countMax);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? DefectConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            string? name = null,
            int? countMin = null,
            int? countMax = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetDbSetAsync()), filterText, name, countMin, countMax);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<Defect> ApplyFilter(
            IQueryable<Defect> query,
            string? filterText = null,
            string? name = null,
            int? countMin = null,
            int? countMax = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Name!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.Name.Contains(name))
                    .WhereIf(countMin.HasValue, e => e.Count >= countMin!.Value)
                    .WhereIf(countMax.HasValue, e => e.Count <= countMax!.Value);
        }
    }
}