using CapaMain.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace CapaMain.Web.Pages;

public abstract class CapaMainPageModel : AbpPageModel
{
    protected CapaMainPageModel()
    {
        LocalizationResourceType = typeof(CapaMainResource);
    }
}
