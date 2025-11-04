using Volo.Abp.Settings;

namespace CapaMain.Settings;

public class CapaMainSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(CapaMainSettings.MySetting1));
    }
}
