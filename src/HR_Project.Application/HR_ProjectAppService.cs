using HR_Project.Localization;
using Volo.Abp.Application.Services;

namespace HR_Project;

/* Inherit your application services from this class.
 */
public abstract class HR_ProjectAppService : ApplicationService
{
    protected HR_ProjectAppService()
    {
        LocalizationResource = typeof(HR_ProjectResource);
    }
}
