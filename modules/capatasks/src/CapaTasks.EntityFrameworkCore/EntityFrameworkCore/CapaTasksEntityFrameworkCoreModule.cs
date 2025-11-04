using CapaTasks.CapaDefects;
using CapaTasks.DefectLists;
using CapaTasks.Defects;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace CapaTasks.EntityFrameworkCore;

[DependsOn(
    typeof(CapaTasksDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class CapaTasksEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<CapaTasksDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);

            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
            options.AddRepository<Defect, Defects.EfCoreDefectRepository>();

            options.AddRepository<DefectList, DefectLists.EfCoreDefectListRepository>();

            options.AddRepository<CapaDefect, CapaDefects.EfCoreCapaDefectRepository>();

        });
    }
}