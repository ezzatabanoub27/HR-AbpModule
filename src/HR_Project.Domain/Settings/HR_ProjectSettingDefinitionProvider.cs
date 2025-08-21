using Volo.Abp.Settings;

namespace HR_Project.Settings;

public class HR_ProjectSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(HR_ProjectSettings.MySetting1));
    }
}
