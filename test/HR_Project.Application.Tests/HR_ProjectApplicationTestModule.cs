using Volo.Abp.Modularity;

namespace HR_Project;

[DependsOn(
    typeof(HR_ProjectApplicationModule),
    typeof(HR_ProjectDomainTestModule)
)]
public class HR_ProjectApplicationTestModule : AbpModule
{

}
