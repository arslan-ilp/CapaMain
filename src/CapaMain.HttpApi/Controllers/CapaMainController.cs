using CapaMain.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace CapaMain.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class CapaMainController : AbpControllerBase
{
    protected CapaMainController()
    {
        LocalizationResource = typeof(CapaMainResource);
    }
}
