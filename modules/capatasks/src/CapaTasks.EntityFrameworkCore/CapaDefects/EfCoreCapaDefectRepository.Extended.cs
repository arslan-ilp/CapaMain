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
    public class EfCoreCapaDefectRepository : EfCoreCapaDefectRepositoryBase, ICapaDefectRepository
    {
        public EfCoreCapaDefectRepository(IDbContextProvider<CapaTasksDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
    }
}