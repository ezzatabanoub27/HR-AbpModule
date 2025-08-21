using Volo.Abp.Modularity;

namespace HR_Project;

[DependsOn(
    typeof(HR_ProjectDomainModule),
    typeof(HR_ProjectTestBaseModule)
)]
public class HR_ProjectDomainTestModule : AbpModule
{

}
