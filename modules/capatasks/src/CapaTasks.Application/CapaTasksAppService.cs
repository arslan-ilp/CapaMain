using CapaTasks.Localization;
using Volo.Abp.Application.Services;

namespace CapaTasks;

public abstract class CapaTasksAppService : ApplicationService
{
    protected CapaTasksAppService()
    {
        LocalizationResource = typeof(CapaTasksResource);
        ObjectMapperContext = typeof(CapaTasksApplicationModule);
    }
}
