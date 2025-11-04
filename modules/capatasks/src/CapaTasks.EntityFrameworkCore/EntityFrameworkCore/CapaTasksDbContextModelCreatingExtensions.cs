using CapaTasks.CapaDefects;
using CapaTasks.DefectLists;
using Volo.Abp.EntityFrameworkCore.Modeling;
using CapaTasks.Defects;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;

namespace CapaTasks.EntityFrameworkCore;

public static class CapaTasksDbContextModelCreatingExtensions
{
    public static void ConfigureCapaTasks(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        /* Configure all entities here. Example:

        builder.Entity<Question>(b =>
        {
            //Configure table & schema name
            b.ToTable(CapaTasksDbProperties.DbTablePrefix + "Questions", CapaTasksDbProperties.DbSchema);

            b.ConfigureByConvention();

            //Properties
            b.Property(q => q.Title).IsRequired().HasMaxLength(QuestionConsts.MaxTitleLength);

            //Relations
            b.HasMany(question => question.Tags).WithOne().HasForeignKey(qt => qt.QuestionId);

            //Indexes
            b.HasIndex(q => q.CreationTime);
        });
        */
        if (builder.IsHostDatabase())
        {

        }
        if (builder.IsHostDatabase())
        {

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<Defect>(b =>
            {
                b.ToTable(CapaTasksDbProperties.DbTablePrefix + "Defects", CapaTasksDbProperties.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Name).HasColumnName(nameof(Defect.Name)).IsRequired();
                b.Property(x => x.Count).HasColumnName(nameof(Defect.Count));
            });

        }
        if (builder.IsHostDatabase())
        {

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<DefectList>(b =>
            {
                b.ToTable(CapaTasksDbProperties.DbTablePrefix + "DefectLists", CapaTasksDbProperties.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Name).HasColumnName(nameof(DefectList.Name)).IsRequired();
                b.Property(x => x.Count).HasColumnName(nameof(DefectList.Count));
            });

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<CapaDefect>(b =>
            {
                b.ToTable(CapaTasksDbProperties.DbTablePrefix + "CapaDefects", CapaTasksDbProperties.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Count).HasColumnName(nameof(CapaDefect.Count));
                b.Property(x => x.Name).HasColumnName(nameof(CapaDefect.Name)).IsRequired();
            });

        }
    }
}