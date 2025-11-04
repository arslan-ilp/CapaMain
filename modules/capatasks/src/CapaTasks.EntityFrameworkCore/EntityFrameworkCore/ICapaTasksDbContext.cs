using CapaTasks.CapaDefects;
using CapaTasks.DefectLists;
using CapaTasks.Defects;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace CapaTasks.EntityFrameworkCore;

[ConnectionStringName(CapaTasksDbProperties.ConnectionStringName)]
public interface ICapaTasksDbContext : IEfCoreDbContext
{
    DbSet<CapaDefect> CapaDefects { get; set; }
    DbSet<DefectList> DefectLists { get; set; }
    DbSet<Defect> Defects { get; set; }
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}