using HR_Project.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace HR_Project.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class HR_ProjectController : AbpControllerBase
{
    protected HR_ProjectController()
    {
        LocalizationResource = typeof(HR_ProjectResource);
    }
}
