using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using CapaMain.Localization;

namespace CapaMain.Web;

[Dependency(ReplaceServices = true)]
public class CapaMainBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<CapaMainResource> _localizer;

    public CapaMainBrandingProvider(IStringLocalizer<CapaMainResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
