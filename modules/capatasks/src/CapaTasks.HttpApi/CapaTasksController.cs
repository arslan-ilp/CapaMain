using CapaTasks.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace CapaTasks;

public abstract class CapaTasksController : AbpControllerBase
{
    protected CapaTasksController()
    {
        LocalizationResource = typeof(CapaTasksResource);
    }
}
