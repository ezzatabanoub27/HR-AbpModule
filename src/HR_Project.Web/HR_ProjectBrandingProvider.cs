using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using HR_Project.Localization;

namespace HR_Project.Web;

[Dependency(ReplaceServices = true)]
public class HR_ProjectBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<HR_ProjectResource> _localizer;

    public HR_ProjectBrandingProvider(IStringLocalizer<HR_ProjectResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
