using HR_Project.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace HR_Project.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(HR_ProjectEntityFrameworkCoreModule),
    typeof(HR_ProjectApplicationContractsModule)
)]
public class HR_ProjectDbMigratorModule : AbpModule
{
}
