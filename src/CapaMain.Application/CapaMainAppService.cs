using CapaMain.Localization;
using Volo.Abp.Application.Services;

namespace CapaMain;

/* Inherit your application services from this class.
 */
public abstract class CapaMainAppService : ApplicationService
{
    protected CapaMainAppService()
    {
        LocalizationResource = typeof(CapaMainResource);
    }
}
