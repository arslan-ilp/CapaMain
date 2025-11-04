using CapaTasks.CapaDefects;
using CapaTasks.DefectLists;
using CapaTasks.Defects;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace CapaTasks.EntityFrameworkCore;

[ConnectionStringName(CapaTasksDbProperties.ConnectionStringName)]
public class CapaTasksDbContext : AbpDbContext<CapaTasksDbContext>, ICapaTasksDbContext
{
    public DbSet<CapaDefect> CapaDefects { get; set; } = null!;
    public DbSet<DefectList> DefectLists { get; set; } = null!;
    public DbSet<Defect> Defects { get; set; } = null!;
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public CapaTasksDbContext(DbContextOptions<CapaTasksDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(CapaTasksDbProperties.DbSchema);
        builder.ConfigureCapaTasks();
    }
}