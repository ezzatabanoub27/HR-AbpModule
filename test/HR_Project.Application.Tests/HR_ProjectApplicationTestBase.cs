using Volo.Abp.Modularity;

namespace HR_Project;

public abstract class HR_ProjectApplicationTestBase<TStartupModule> : HR_ProjectTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
