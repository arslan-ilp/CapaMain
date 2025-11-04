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
    public class EfCoreDefectRepository : EfCoreDefectRepositoryBase, IDefectRepository
    {
        public EfCoreDefectRepository(IDbContextProvider<CapaTasksDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
    }
}