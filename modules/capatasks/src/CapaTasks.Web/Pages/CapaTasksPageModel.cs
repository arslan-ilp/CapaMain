using CapaTasks.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace CapaTasks.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class CapaTasksPageModel : AbpPageModel
{
    protected CapaTasksPageModel()
    {
        LocalizationResourceType = typeof(CapaTasksResource);
        ObjectMapperContext = typeof(CapaTasksWebModule);
    }
}
