using HR_Project.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace HR_Project.Web.Pages;

public abstract class HR_ProjectPageModel : AbpPageModel
{
    protected HR_ProjectPageModel()
    {
        LocalizationResourceType = typeof(HR_ProjectResource);
    }
}
